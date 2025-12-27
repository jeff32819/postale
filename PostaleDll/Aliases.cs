using Flurl.Http;

using PostaleDll.Models;

namespace PostaleDll
{
    public static partial class ApiEndpoints
    {
        public static class Aliases
        {
            public static async Task<AliasGetList?> GetList()
            {
                var result = await GetBaseUrl("aliases?page=1&paging=25").GetStringAsync();
                var parsed = Newtonsoft.Json.JsonConvert.DeserializeObject<Models.AliasGetList>(result);
                return parsed;
            }
        }
    }
}
