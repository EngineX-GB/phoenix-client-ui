using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace phoenix_prototype.tools
{
    class ToolsController
    {

        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<List<TelephoneNumberSearchResult>> QueryTelephoneNumberSearch(string telephoneNumberString)
        {
            if (string.IsNullOrWhiteSpace(telephoneNumberString))
                return null;
            string url = "http://localhost:9081/tools/search/telephone?searchQuery="
                         + Uri.EscapeDataString(telephoneNumberString);
            HttpResponseMessage response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string result = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<TelephoneNumberSearchResult>>(result, options)
           ?? new List<TelephoneNumberSearchResult>();
        }

        public async Task<List<UsernameSearchResult>> QueryUsernameSearch(string usernameString)
        {
            if (string.IsNullOrWhiteSpace(usernameString))
                return null;
            string url = "http://localhost:9081/tools/search/username?searchQuery="
                         + Uri.EscapeDataString(usernameString) + "&includeHistory=true";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string result = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<UsernameSearchResult>>(result, options)
           ?? new List<UsernameSearchResult>();
        }

        public async Task <List<OverrideEntry>> OverridesQuery()
        {
            string url = "http://localhost:9081/override/all";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string result = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<OverrideEntry>>(result, options) ?? new List<OverrideEntry>();
        }

    }
}
