using phoenix_prototype.config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Net.WebRequestMethods;

namespace phoenix_prototype
{
    public class MarketLoadController
    {

        public Dictionary<string, string> regionMap;
        
        public MarketLoadController() {
            regionMap = new Dictionary<string, string>();
            loadRegionMap(regionMap);
        }

        private void loadRegionMap(Dictionary<string, string> regionMap)
        {
            if (regionMap != null)
            {
                // TODO: 2026-11-28 - this is a temporary solution. Remove later and replace with
                // something more efficient
                regionMap.Clear();
                regionMap.Add("all", "0");
                regionMap.Add("london", "1");
                regionMap.Add("south east", "2");
                regionMap.Add("south west", "3");
                regionMap.Add("west midlands", "4");
                regionMap.Add("north west", "5");
                regionMap.Add("north east", "6");
                regionMap.Add("yorkshire and the humber", "7");
                regionMap.Add("east midlands", "8");
                regionMap.Add("east of england (anglia)", "9");
                regionMap.Add("scotland", "10");
                regionMap.Add("wales", "11");
                regionMap.Add("northern ireland", "12");
                regionMap.Add("channel islands", "14");



            }
        }

        

        public bool LoadMarketDataByRegion(string region)
        {
            if (region.Equals("all"))
            {
                submitDataLoad("all");
                return true;

            }
            string regionId = this.regionMap[region];
            if (regionId != null)
            {
                submitDataLoad(regionId);
            }
            return true;
        }


        private async Task submitDataLoad(string regionId)
        {
            // make the call to the client service to load the region
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/market/load/region?id=" + regionId;
            using var client = new HttpClient();
            var response = await client.PostAsync(url, null);
            if (response.StatusCode != System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("An error occurred when requesting the data load: \n" + response.Content, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

    }
}
