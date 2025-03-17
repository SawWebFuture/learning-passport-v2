using Newtonsoft.Json;

namespace shared.Models
{
    public abstract class BatchCounter
    {
        [JsonProperty(PropertyName = "id")]
        public abstract string Id { get; }

        [JsonProperty(PropertyName = "pk")]
        public string Pk { get; set; }

        [JsonProperty(PropertyName = "count")]
        public int Count { get; set; } = 0;
    }

    public class BatchCounterSuccess : BatchCounter
    {
        public override string Id => "SUCCESS";
    }

    public class BatchCounterError : BatchCounter
    {
        public override string Id => "ERROR";
    }
}
