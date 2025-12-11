using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OrderApplication
{
    public class AtmaIoClient
    {
        private const string BaseUrl = "https://open-sandbox.atma.io";
        private const string Organization = "UMemphis";
        private const string Tenant = "UMemphis";
        private const string SubscriptionKey = "4bb01f5144a04d9ebe033c1a77f47bc3";

        private readonly HttpClient _httpClient;

        public AtmaIoClient()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl) };
            _httpClient.DefaultRequestHeaders.Add("Subscription-Key", SubscriptionKey);
        }

        public async Task<string> CreatePurchaseOrderAsync(List<(string gtin, int qty)> items)
        {
            if (items == null || items.Count == 0)
                throw new Exception("No items to send.");

            string poNumber = "PO" + DateTime.Now.ToString("yyyyMMddHHmmss");

            var dto = new
            {
                siteId = "AtmaFactory",
                purchaseOrderNumber = poNumber,
                createdTime = DateTime.UtcNow.ToString("o"),
                products = items.ConvertAll(i => new {
                    productId = i.gtin,
                    target_quantity = i.qty,
                    minActivationsTotal = 1
                })
            };

            string json = JsonConvert.SerializeObject(dto);

            string path = $"/itemize/manufacturing/api/v1.0/{Organization}/{Tenant}/purchase-orders";

            using (var request = new HttpRequestMessage(HttpMethod.Post, path))
            {
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"ATMA.io Error {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
                }

                return poNumber;
            }
        }
    }
}
