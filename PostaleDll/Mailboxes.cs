using Flurl.Http;

namespace PostaleDll
{

    public static partial class ApiEndpoints
    {
        public static class Mailboxes
        {
            public static async Task<Models.Mailboxes?> GetList()
            {
                var result = await GetBaseUrl("mailboxes?page=1&paging=25").GetStringAsync();
                var parsed = Newtonsoft.Json.JsonConvert.DeserializeObject<Models.Mailboxes>(result);
                return parsed;
            }
        }
    }

}
