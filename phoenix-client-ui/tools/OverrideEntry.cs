using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace phoenix_prototype.tools
{
    public class OverrideEntry
    {
        [JsonPropertyName("oid")]
        public int Oid{ get; set; }
        [JsonPropertyName("username")]
        public string Username { get; set; }
        [JsonPropertyName("userId")]
        public string UserId { get; set; }
        [JsonPropertyName("propertyName")]
        public string PropertyName { get; set; }
        [JsonPropertyName("propertyValue")]
        public string PropertyValue { get; set; }
    }
}
