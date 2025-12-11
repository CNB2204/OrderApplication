using System;
using System.Collections.Generic;

namespace OrderApplication.DTOs
{
    public class CreateCartonDto
    {
        public string CartonId { get; set; }
        public string SourceSite { get; set; }
        public List<CreateCartonProduct> Products { get; set; }
        public DateTime CreatedTime { get; set; }

        public CreateCartonDto(string cartonId, List<CreateCartonProduct> products)
        {
            CartonId = cartonId;
            SourceSite = "1";
            Products = products ?? new List<CreateCartonProduct>();
            CreatedTime = DateTime.Now;
        }
    }
}
