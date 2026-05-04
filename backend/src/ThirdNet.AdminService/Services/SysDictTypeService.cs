using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 字典类型服务：提供字典类型的增删改查及分页查询功能
    /// </summary>
    public class SysDictTypeService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;

        /// <summary>
        /// 初始化字典类型服务
        /// </summary>
        /// <param name="dbFactory">数据库上下文工厂</param>
        public SysDictTypeService(IDbContextFactory<AdminDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>
        /// 分页查询字典类型列表
        /// </summary>
        /// <param name="query">查询条件（支持 dict_name 模糊、dict_type 模糊、status 筛选）</param>
        /// <returns>分页结果</returns>
        public async Task<object> GetList(DictTypeQueryDto query)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var q = db.SysDictTypes.AsNoTracking().AsQueryable();

            // dict_name 模糊查询
            if (!string.IsNullOrWhiteSpace(query.dict_name))
            {
                q = q.Where(x => x.dict_name.Contains(query.dict_name));
            }

            // dict_type 模糊查询
            if (!string.IsNullOrWhiteSpace(query.dict_type))
            {
                q = q.Where(x => x.dict_type.Contains(query.dict_type));
            }

            // status 筛选
            if (query.status.HasValue)
            {
                q = q.Where(x => x.status == query.status.Value);
            }

            var total = await q.CountAsync();
            var list = await q
                .OrderByDescending(x => x.created_time)
                .Skip((query.page_index - 1) * query.page_size)
                .Take(query.page_size)
                .ToListAsync();

            return new
            {
                total,
                list
            };
        }

        /// <summary>
        /// 根据ID获取字典类型详情
        /// </summary>
        /// <param name="id">字典类型ID</param>
        /// <returns>字典类型实体</returns>
        public async Task<SysDictType> GetById(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entity = await db.SysDictTypes.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);
            if (entity == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "字典类型不存在");
            }
            return entity;
        }

        /// <summary>
        /// 新增字典类型
        /// </summary>
        /// <param name="dto">字典类型创建信息</param>
        /// <param name="createdBy">创建人ID</param>
        /// <returns>新增的字典类型ID</returns>
        public async Task<object> Add(DictTypeCreateDto dto, long createdBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 检查 dict_type 是否已存在（唯一约束）
            var exists = await db.SysDictTypes.AsNoTracking().AnyAsync(x => x.dict_type == dto.dict_type);
            if (exists)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "字典类型标识已存在");
            }

            var entity = new SysDictType
            {
                dict_name = dto.dict_name,
                dict_type = dto.dict_type,
                status = dto.status,
                remark = dto.remark,
                created_by = createdBy,
                created_time = DateTime.Now
            };

            db.SysDictTypes.Add(entity);
            await db.SaveChangesAsync();
            return new { entity.id };
        }

        /// <summary>
        /// 修改字典类型
        /// </summary>
        /// <param name="dto">字典类型更新信息</param>
        /// <param name="updatedBy">更新人ID</param>
        public async Task Update(DictTypeUpdateDto dto, long updatedBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entity = await db.SysDictTypes.FirstOrDefaultAsync(x => x.id == dto.id);
            if (entity == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "字典类型不存在");
            }

            // 检查新的 dict_type 是否与其他记录冲突
            if (entity.dict_type != dto.dict_type)
            {
                var conflict = await db.SysDictTypes.AsNoTracking().AnyAsync(x => x.dict_type == dto.dict_type && x.id != dto.id);
                if (conflict)
                {
                    throw new WebApiException(HttpStatusCode.BadRequest, "字典类型标识已存在");
                }
            }

            entity.dict_name = dto.dict_name;
            entity.dict_type = dto.dict_type;
            entity.status = dto.status;
            entity.remark = dto.remark;
            entity.updated_by = updatedBy;
            entity.updated_time = DateTime.Now;

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// 删除字典类型（级联删除关联的字典数据）
        /// </summary>
        /// <param name="id">字典类型ID</param>
        public async Task Delete(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entity = await db.SysDictTypes.FirstOrDefaultAsync(x => x.id == id);
            if (entity == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "字典类型不存在");
            }

            // 级联删除关联的 SysDictData 记录
            var dictDatas = await db.SysDictDatas.Where(x => x.dict_type == entity.dict_type).ToListAsync();
            if (dictDatas.Count > 0)
            {
                db.SysDictDatas.RemoveRange(dictDatas);
            }

            // 删除 SysDictType
            db.SysDictTypes.Remove(entity);
            await db.SaveChangesAsync();
        }
    }
}
