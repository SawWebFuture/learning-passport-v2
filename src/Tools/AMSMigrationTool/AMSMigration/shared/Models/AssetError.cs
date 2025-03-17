using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public class AssetError : AssetResult
    {
        public override string Id => $"ERROR${Attempt}";

        [JsonProperty(PropertyName = "attempt")]
        public int Attempt { get; set; }

        [JsonProperty(PropertyName = "error")]
        public string Error { get; set; }
    }
}
