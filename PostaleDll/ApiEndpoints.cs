using System.Text;

using Flurl.Http;

namespace PostaleDll;

public static partial class ApiEndpoints
{
    public static string ApiKey => "pak_94470abee12498baa401ef7bcde400f027";

    
    private static IFlurlRequest GetBaseUrl(string path)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(ApiKey));
        var api = new Flurl.Url($"https://postale.io/api/v1/{path.TrimStart('/')}").WithHeader("Authorization", $"Basic {token}");
        return api;
    }


}
