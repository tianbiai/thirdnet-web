import type { RoleItem, OptionItem } from '@/api/modules/manager/role'
import { StatusEnum, DataScopeEnum } from '@/api/types/enums'

export const mockRoleList: RoleItem[] = [
  {
    id: 1,
    role_name: '超级管理员',
    role_key: 'admin',
    role_sort: 1,
    data_scope: DataScopeEnum.All,
    status: StatusEnum.Normal,
    created_time: '2025-01-01 00:00:00',
    remark: '超级管理员，拥有全部权限',
  },
  {
    id: 2,
    role_name: '操作员',
    role_key: 'operator',
    role_sort: 2,
    data_scope: DataScopeEnum.Department,
    status: StatusEnum.Normal,
    created_time: '2025-02-15 08:00:00',
    remark: '本部门普通操作员',
  },
  {
    id: 3,
    role_name: '查看者',
    role_key: 'viewer',
    role_sort: 3,
    data_scope: DataScopeEnum.Self,
    status: StatusEnum.Normal,
    created_time: '2025-04-01 10:00:00',
    remark: '仅查看本人数据',
  },
]

export const mockRoleOptions: OptionItem[] = mockRoleList.map((r) => ({
  id: r.id,
  label: r.role_name,
}))
