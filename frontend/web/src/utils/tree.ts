interface TreeNode {
  id: number
  parent_id: number
  children?: TreeNode[]
  [key: string]: unknown
}

export function buildTree<T extends TreeNode>(list: T[], parentId = 0): T[] {
  const map = new Map<number, T>()
  const roots: T[] = []

  list.forEach((item) => {
    map.set(item.id, { ...item, children: [] })
  })

  map.forEach((item) => {
    if (item.parent_id === parentId) {
      roots.push(item)
    } else {
      const parent = map.get(item.parent_id)
      if (parent) {
        parent.children!.push(item)
      } else {
        roots.push(item)
      }
    }
  })

  return roots
}
