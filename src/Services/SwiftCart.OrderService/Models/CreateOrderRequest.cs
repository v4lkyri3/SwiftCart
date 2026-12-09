using System.ComponentModel.DataAnnotations;

namespace SwiftCart.OrderService.Models;

public class CreateOrderRequest
{
    [Required,MinLength(1)]
    public List<CreateOrderItemRequest> Items {get; set;} = new();
    [MaxLength(3),MinLength(1)]
    public string Currency {get;set;} = "INR";
}

public class CreateOrderItemRequest
{
    [Required]
    public Guid ProductId {get; set;}
    [Required,MaxLength(64)]
    public string Sku {get; set;} = string.Empty;
    [Range(1,1000)]
    public int Quantity {get; set;}
    [Range(0.01,1000000)]
    public decimal UnitPrice {get; set;}
}