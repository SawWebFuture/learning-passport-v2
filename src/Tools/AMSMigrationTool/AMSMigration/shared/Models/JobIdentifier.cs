namespace shared.Models
{
    public class JobIdentifier
    {
        public string? JobName { get; set; } = string.Empty;

        public string? TransformName { get; set; } = string.Empty;

        public string? OutputAssetName { get; set; } = string.Empty;

        public string[]? SecondaryOutputNames { get; set; }
    }
}
