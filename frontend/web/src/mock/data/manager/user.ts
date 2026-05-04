import type { UserItem } from '@/api/modules/manager/user'
import { StatusEnum } from '@/api/types/enums'

export const mockUserList: UserItem[] = [
  {
    id: 1,
    user_name: 'admin',
    nick_name: '管理员',
    email: 'admin@thirdnet.com',
    phone: '13800138001',
    avatar: '',
    dept_id: 100,
    status: StatusEnum.Normal,
    created_time: '2025-01-01 00:00:00',
    remark: '超级管理员',
    roles: [
      { id: 1, role_name: '超级管理员', role_key: 'admin' },
    ],
  },
  {
    id: 2,
    user_name: 'zhangsan',
    nick_name: '张三',
    email: 'zhangsan@thirdnet.com',
    phone: '13800138002',
    avatar: '',
    dept_id: 101,
    status: StatusEnum.Normal,
    created_time: '2025-03-15 10:30:00',
    remark: '',
    roles: [
      { id: 2, role_name: '操作员', role_key: 'operator' },
    ],
  },
  {
    id: 3,
    user_name: 'lisi',
    nick_name: '李四',
    email: 'lisi@thirdnet.com',
    phone: '13800138003',
    avatar: '',
    dept_id: 102,
    status: StatusEnum.Disabled,
    created_time: '2025-06-20 14:00:00',
    remark: '因长期未登录已停用',
    roles: [],
  },
  {
    id: 4,
    user_name: 'wangwu',
    nick_name: '王五',
    email: 'wangwu@thirdnet.com',
    phone: '13800138004',
    avatar: '',
    dept_id: 101,
    status: StatusEnum.Normal,
    created_time: '2025-09-10 09:00:00',
    remark: '',
    roles: [
      { id: 2, role_name: '操作员', role_key: 'operator' },
      { id: 3, role_name: '查看者', role_key: 'viewer' },
    ],
  },
]
