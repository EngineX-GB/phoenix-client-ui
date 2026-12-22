using Microsoft.VisualBasic;
using phoenix_prototype.config;
using phoenix_prototype.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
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
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/tools/search/telephone?searchQuery="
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

        public async Task<List<UsernameSearchResult>> QueryUsernameSearch(string usernameString, bool includeHistory)
        {
            if (string.IsNullOrWhiteSpace(usernameString))
                return null;
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/tools/search/username?searchQuery="
                         + Uri.EscapeDataString(usernameString) + "&includeHistory=" + includeHistory.ToString();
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
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/override/all";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string result = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<OverrideEntry>>(result, options) ?? new List<OverrideEntry>();
        }

        public async Task AddOverride(string userId, string propertyName, string value)
        {
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/override/add";
            var overrideDataRequest = new OverrideDataRequest();
            overrideDataRequest.data = new OverrideData();
            overrideDataRequest.userId = userId;
            overrideDataRequest.data.name = propertyName;
            overrideDataRequest.data.value = value;
            HttpResponseMessage response = await httpClient.PostAsJsonAsync(url, overrideDataRequest);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteOverride(string userid, string propertyName)
        {
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/override/remove?userId=" + userid  + "&field=" + propertyName;
            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
        }

    }
}
