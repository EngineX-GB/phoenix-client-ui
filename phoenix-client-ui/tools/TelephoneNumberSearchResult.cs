using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace phoenix_prototype.tools
{
    public class TelephoneNumberSearchResult
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }
        [JsonPropertyName("userId")]
        public string UserId { get; set; }
        [JsonPropertyName("ethnicity")]
        public string Ethnicity { get; set; }
        [JsonPropertyName("nationality")]
        public string Nationality { get; set; }
        [JsonPropertyName("telephone")]
        public string Telephone { get; set; }

    }
}
