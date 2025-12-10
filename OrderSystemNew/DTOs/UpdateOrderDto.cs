using System.ComponentModel.DataAnnotations;

namespace OrderSystem.Api.DTOs
{
    public class UpdateOrderDto
    {
        [Required]
        [StringLength(50)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(100)]
        public string Product { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
