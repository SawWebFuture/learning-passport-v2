using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public abstract class BatchResult
    {
        public abstract string Id { get; set; }

        [JsonProperty(PropertyName = "pk")]
        public abstract string Pk { get; set; }

        public DateTime Timestamp { get; }
        
    }

    public class BatchError : BatchResult
    {
        [JsonProperty(PropertyName = "id")]
        public override string Id { get; set; } //ERROR#storageName#containerName

        [JsonProperty(PropertyName = "pk")]
        public override string Pk { get; set; }

        [JsonProperty(PropertyName = "error")]
        public string Error { get; set; }
    }

    public class BatchSuccess : BatchResult
    {
        [JsonProperty(PropertyName = "id")]
        public override string Id { get; set; } //ERROR#storageName#containerName

        [JsonProperty(PropertyName = "pk")]
        public override string Pk { get; set; }

        [JsonProperty(PropertyName = "url")]
        public string Url { get; set; }
    }
}
