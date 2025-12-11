namespace OrderApplication.DTOs
{
    public class CreateCartonProduct
    {
        // Must be lowercase EXACTLY: gtin
        [Newtonsoft.Json.JsonProperty("gtin")]
        public string Gtin { get; set; }

        public int TargetQuantity { get; set; }
    }
}
