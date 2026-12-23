using phoenix_prototype.config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace phoenix_prototype
{
    public class RatingsLoadController
    {
        public RatingsLoadController() { }

        private enum RatingType { Feedback, ServiceReport };

        public bool LoadFeedbackData(List<string> userIdList, bool fetchAllRatings)
        {
            submitDataLoad(userIdList, fetchAllRatings, RatingType.Feedback);
            return true;
        }


        public bool LoadServiceReportData(List<string> userIdList, bool fetchAllRatings)
        {
            submitDataLoad(userIdList, fetchAllRatings, RatingType.ServiceReport);
            return true;
        }

        private async Task submitDataLoad(List<string> userIdList, bool fetchAllRatings, RatingType ratingType)
        {
            // make the call to the client service to load the region
            string ratingsEndpoint = fetchAllRatings ? "all" : "recent";
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + ResolveUriPath(ratingType) + ratingsEndpoint;
            using var client = new HttpClient();

            var json = JsonSerializer.Serialize(userIdList);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            if (response.StatusCode != System.Net.HttpStatusCode.Accepted)
            {
                MessageBox.Show("An error occurred when requesting the data load: \n" + response.Content, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        public async Task submitTodaysServiceReportsLoad()
        {
           await submitDataLoad(RatingType.ServiceReport);
        }

        public async Task submitTodaysRatingsReportsLoad()
        {
            await submitDataLoad(RatingType.Feedback);
        }



        /* This is for submitting daily loads for ratings and service reports.*/
        private async Task submitDataLoad(RatingType ratingType)
        {
            string relativeUri;

            if (ratingType == RatingType.ServiceReport)
            {
                relativeUri = "servicereportsv2";
            } else
            {
                relativeUri = "feedbackv2";
            }
            
            string url = ConfigurationManager.Settings.ClientServiceEndpoint + "/market/load/ratings?ratingType=" + relativeUri;
            using var client = new HttpClient();
            var response = await client.PostAsync(url, null);
            if (response.StatusCode != System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("An error occurred when requesting the data load: \n" + response.Content, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private string ResolveUriPath(RatingType ratingType)
        {
            if (ratingType == RatingType.Feedback)
            {
                return "/feedback/load/";
            }
            return "/servicereport/load/";
        }

    }
}
