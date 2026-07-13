using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Email_validation
{
    public class DisifyResponse
    {
        [JsonPropertyName("format")]
        public bool Format { get; set; }

        [JsonPropertyName("domain")]
        public string Domain { get; set; }

        [JsonPropertyName("disposable")]
        public bool Disposable { get; set; }

        [JsonPropertyName("dns")]
        public bool Dns { get; set; }

        [JsonPropertyName("whitelist")]
        public bool Whitelist { get; set; }
    }
}
