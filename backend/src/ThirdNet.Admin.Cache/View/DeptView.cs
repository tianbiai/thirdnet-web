namespace ThirdNet.Admin.Cache.View
{
    public class DeptView
    {
        public long id { get; set; }
        public long parent_id { get; set; }
        public string dept_name { get; set; }
        public int order_num { get; set; }
        public string leader { get; set; }
        public int status { get; set; }
        public List<DeptView> children { get; set; }
    }
}
