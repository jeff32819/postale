namespace PostaleDll.Models
{
    public class AliasGetList
    {
        public int page { get; set; }
        public int paging { get; set; }
        public int lastPage { get; set; }
        public int totalCount { get; set; }
        public List<Result> results { get; set; } = new();
        
        public class Result
        {
            public string address { get; set; } = string.Empty;
            public string name { get; set; } = string.Empty;
            public DateTime created { get; set; }
            public DateTime updated { get; set; }
            public List<string> redirectTo { get; set; } = new();
        }
    }
}
