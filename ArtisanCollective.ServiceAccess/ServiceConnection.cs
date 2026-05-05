//using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public abstract class ServiceConnection
    {
        private readonly HttpClient _httpEnabler;

        public ServiceConnection(string? inBaseUrl)
        {
            _httpEnabler = new HttpClient();
            BaseUrl = inBaseUrl;
            UseUrl = inBaseUrl;
        }

        public string? BaseUrl { get; init; }
        public string? UseUrl { get; set; } // Rettet fra init

        //Performs HTTP Get request
        public async Task<HttpResponseMessage?>CallServiceGetAsync()
        {
            HttpResponseMessage? hrm = null;
            if(UseUrl != null)
            {
                hrm = await _httpEnabler.GetAsync(UseUrl);
            }
            return hrm;
        }

        //Performs HTTP Post request
        public async Task<HttpResponseMessage?>CallServicePostAsync(StringContent postJson)
        {
            HttpResponseMessage? hrm = null;
            if(UseUrl != null)
            {
                hrm = await _httpEnabler.PostAsync(UseUrl, postJson);
            }
            return hrm;
        }

        public Task<HttpResponseMessage?>CallServiceDeleteAsync(StringContent postJson)
        {
            throw new NotImplementedException();
        }

        public Task<HttpResponseMessage?> CallServicePutAsync()
        {
            throw new NotImplementedException();
        }

    }
}
