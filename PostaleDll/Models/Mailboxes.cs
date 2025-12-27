namespace PostaleDll.Models
{
    public class Mailboxes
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
            public bool disabled { get; set; }
            public bool fullAdmin { get; set; }
            public bool domainAdmin { get; set; }
            public int? passwordStrength { get; set; }
            public DateTime created { get; set; }
            public DateTime updated { get; set; }
        }
    }
}
