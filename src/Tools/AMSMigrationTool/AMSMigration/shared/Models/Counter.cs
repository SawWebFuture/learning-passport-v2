using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public abstract class Counter
    {
        [JsonProperty(PropertyName = "id")]
        public abstract string Id { get; }

        [JsonProperty(PropertyName = "pk")]
        public string Pk => "COUNTER";

        [JsonProperty(PropertyName = "count")]
        public int Count {  get; set; }
    }

    public class SuccessCounter : Counter
    {
        public override string Id => "SUCCESS";
    }

    public class ErrorCounter : Counter
    {
        public override string Id => "ERROR";
    }
}
