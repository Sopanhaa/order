using System.ComponentModel.DataAnnotations;

namespace order.service.DTOs;

public sealed class UpdateOrderRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, 1_000_000)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal UnitPrice { get; set; }

    [Required]
    [RegularExpression("^(Pending|Processing|Completed|Cancelled)$",
        ErrorMessage = "Status must be Pending, Processing, Completed, or Cancelled.")]
    public string Status { get; set; } = string.Empty;
}
