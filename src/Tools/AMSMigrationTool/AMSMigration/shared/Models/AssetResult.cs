using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public abstract class AssetResult
    {
        [JsonProperty(PropertyName = "id")]
        public abstract string Id { get; }

        [JsonProperty(PropertyName = "pk")]
        public string Pk { get; set; }

        public DateTime? Timestamp { get; set; } = null;
    }
}
