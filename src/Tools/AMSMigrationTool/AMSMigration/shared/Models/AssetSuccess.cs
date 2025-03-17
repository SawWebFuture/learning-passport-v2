using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public class AssetSuccess : AssetResult
    {
        public override string Id => "SUCCESS";

        [JsonProperty(PropertyName = "url")]
        public string Url { get; set; }
    }
}
