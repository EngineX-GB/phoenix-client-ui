using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace phoenix_prototype.model
{
    public class OverrideDataRequest
    {
        public OverrideDataRequest() { }

        [JsonPropertyName("userId")]
        public string userId { get; set; }

        [JsonPropertyName("data")]
        public OverrideData data { get; set; }
    }

    public class OverrideData
    {
        public OverrideData() { }

        [JsonPropertyName("name")]
        public string name { get; set; }

        [JsonPropertyName("value")]
        public string value { get; set; }
    }
}
