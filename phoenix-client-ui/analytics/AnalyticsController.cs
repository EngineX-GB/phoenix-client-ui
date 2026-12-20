using phoenix_prototype.config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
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

    }
}
