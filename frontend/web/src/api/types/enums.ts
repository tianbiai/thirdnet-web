/** 菜单类型枚举 */
export enum MenuTypeEnum {
  /** 目录 */
  Directory = 'M',
  /** 菜单 */
  Menu = 'C',
  /** 按钮 */
  Button = 'F',
}

/** 状态枚举 */
export enum StatusEnum {
  /** 正常 */
  Normal = 0,
  /** 停用 */
  Disabled = 1,
}

/** 数据范围枚举 */
export enum DataScopeEnum {
  /** 全部数据 */
  All = 1,
  /** 自定义 */
  Custom = 2,
  /** 本部门 */
  Department = 3,
  /** 本部门及以下 */
  DepartmentAndBelow = 4,
  /** 仅本人 */
  Self = 5,
}

/** 业务类型枚举 */
export enum BusinessTypeEnum {
  /** 其它 */
  Other = 0,
  /** 新增 */
  Insert = 1,
  /** 修改 */
  Update = 2,
  /** 删除 */
  Delete = 3,
  /** 导出 */
  Export = 4,
}
