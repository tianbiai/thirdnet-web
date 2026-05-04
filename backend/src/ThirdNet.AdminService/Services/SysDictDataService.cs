using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.Admin.Cache.View;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 字典数据服务：提供字典数据的增删改查及缓存读取功能
    /// </summary>
    public class SysDictDataService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;
        private readonly ICacheReader _cacheReader;
        private readonly ICacheRefresh _cacheRefresh;

        /// <summary>
        /// 初始化字典数据服务
        /// </summary>
        /// <param name="dbFactory">数据库上下文工厂</param>
        /// <param name="cacheReader">缓存读取接口</param>
        /// <param name="cacheRefresh">缓存刷新接口</param>
        public SysDictDataService(
            IDbContextFactory<AdminDbContext> dbFactory,
            ICacheReader cacheReader,
            ICacheRefresh cacheRefresh)
        {
            _dbFactory = dbFactory;
            _cacheReader = cacheReader;
            _cacheRefresh = cacheRefresh;
        }

        /// <summary>
        /// 根据字典类型查询字典数据列表（不分页，返回全部）
        /// </summary>
        /// <param name="dict_type">字典类型标识</param>
        /// <returns>字典数据列表</returns>
        public async Task<object> GetList(DictDataQueryDto query)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var q = db.SysDictDatas.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.dict_type))
            {
                q = q.Where(x => x.dict_type == query.dict_type);
            }

            if (!string.IsNullOrWhiteSpace(query.dict_label))
            {
                q = q.Where(x => x.dict_label.Contains(query.dict_label));
            }

            if (query.status.HasValue)
            {
                q = q.Where(x => x.status == query.status.Value);
            }

            var total = await q.CountAsync();
            var list = await q
                .OrderBy(x => x.dict_sort)
                .Skip((query.page_index - 1) * query.page_size)
                .Take(query.page_size)
                .ToListAsync();

            return new { total, list };
        }

        /// <summary>
        /// 根据ID获取字典数据详情
        /// </summary>
        /// <param name="id">字典数据ID</param>
        /// <returns>字典数据实体</returns>
        public async Task<SysDictData> GetById(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entity = await db.SysDictDatas.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);
            if (entity == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "字典数据不存在");
            }
            return entity;
        }

        /// <summary>
        /// 新增字典数据
        /// </summary>
        /// <param name="dto">字典数据创建信息</param>
        /// <param name="createdBy">创建人ID</param>
        /// <returns>新增的字典数据ID</returns>
        public async Task<object> Add(DictDataCreateDto dto, long createdBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entity = new SysDictData
            {
                dict_type = dto.dict_type,
                dict_label = dto.dict_label,
                dict_value = dto.dict_value,
                dict_sort = dto.dict_sort,
                css_class = dto.css_class,
                status = dto.status,
                remark = dto.remark,
                created_by = createdBy,
                created_time = DateTime.Now
            };

            db.SysDictDatas.Add(entity);
            await db.SaveChangesAsync();
            return new { entity.id };
        }

        /// <summary>
        /// 修改字典数据
        /// </summary>
        /// <param name="dto">字典数据更新信息</param>
        /// <param name="updatedBy">更新人ID</param>
        public async Task Update(DictDataUpdateDto dto, long updatedBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entity = await db.SysDictDatas.FirstOrDefaultAsync(x => x.id == dto.id);
            if (entity == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "字典数据不存在");
            }

            entity.dict_type = dto.dict_type;
            entity.dict_label = dto.dict_label;
            entity.dict_value = dto.dict_value;
            entity.dict_sort = dto.dict_sort;
            entity.css_class = dto.css_class;
            entity.status = dto.status;
            entity.remark = dto.remark;
            entity.updated_by = updatedBy;
            entity.updated_time = DateTime.Now;

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// 删除字典数据并刷新对应字典类型缓存
        /// </summary>
        /// <param name="id">字典数据ID</param>
        public async Task Delete(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entity = await db.SysDictDatas.FirstOrDefaultAsync(x => x.id == id);
            if (entity == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "字典数据不存在");
            }

            var dictType = entity.dict_type;

            db.SysDictDatas.Remove(entity);
            await db.SaveChangesAsync();

            // 刷新对应 dict_type 的字典缓存
            await _cacheRefresh.RefreshDictData(dictType);
        }

        /// <summary>
        /// 从缓存获取字典数据列表，缓存未命中则从数据库查询
        /// </summary>
        /// <param name="dict_type">字典类型标识</param>
        /// <returns>字典数据视图列表</returns>
        public async Task<List<DictDataView>> GetByType(string dict_type)
        {
            // 先尝试从缓存读取
            var cached = await _cacheReader.GetDictData(dict_type);
            if (cached != null && cached.Count > 0)
            {
                return cached;
            }

            // 缓存没有，从数据库查询并返回
            await using var db = await _dbFactory.CreateDbContextAsync();
            var list = await db.SysDictDatas
                .AsNoTracking()
                .Where(x => x.dict_type == dict_type)
                .OrderBy(x => x.dict_sort)
                .Select(x => new DictDataView
                {
                    id = x.id,
                    dict_type = x.dict_type,
                    dict_label = x.dict_label,
                    dict_value = x.dict_value,
                    dict_sort = x.dict_sort,
                    css_class = x.css_class,
                    status = x.status
                })
                .ToListAsync();

            return list;
        }
    }
}
