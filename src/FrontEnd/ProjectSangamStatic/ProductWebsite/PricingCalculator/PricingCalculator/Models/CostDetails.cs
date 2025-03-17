namespace PricingCalculator.Models
{
    public class CostDetails
    {
        public int PlatformHostingCost { get; set; }
        public int VideoStreamingCost { get; set; }
        public int TotalAzureConsumption { get; set; }
        public int LicenseFee { get; set; }
        public string AppServiceTierUsed { get; set; }
        public string SQLTierUsed { get; set; }
        public string RedisTierUsed { get; set; }
    }
}
