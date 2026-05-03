namespace ThirdNet.Admin.Cache.View
{
    public class MenuView
    {
        public long id { get; set; }
        public long parent_id { get; set; }
        public string menu_name { get; set; }
        public int menu_type { get; set; }
        public string path { get; set; }
        public string component { get; set; }
        public string permission { get; set; }
        public string icon { get; set; }
        public int order_num { get; set; }
        public int visible { get; set; }
        public int status { get; set; }
        public List<MenuView> children { get; set; }
    }
}
