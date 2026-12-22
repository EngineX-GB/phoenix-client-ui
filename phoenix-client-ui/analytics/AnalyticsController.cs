using phoenix_prototype.config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace phoenix_prototype.analytics
{
    public class AnalyticsController
    {

        private readonly HttpClient httpClient = new HttpClient();

        public async Task RefreshAllAnalytics()
        {
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/analytics/load/all";
            HttpResponseMessage responseMessage = await httpClient.PostAsync(url, null);
            responseMessage.EnsureSuccessStatusCode();
        }

        public async Task RefreshAnalyticsByUser(List<string> userIdList)
        {
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/analytics/load/users";
            var json = JsonSerializer.Serialize(userIdList);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage responseMessage = await httpClient.PostAsync(url, content);
            responseMessage.EnsureSuccessStatusCode();
        }

    }
}
