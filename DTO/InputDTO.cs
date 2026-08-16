
namespace PriceMs.DTO;

public class InputDTO
{
    public required string LocationID {get; set;}
    public required string LocationName {get; set;}
    public required string Sku {get; set;}
    public required string Currency {get; set;}
    public required Double InitialPrice {get; set;}
    public required RegularPrice? RegularPrice {get; set;}
    public required PromotionalPrice? PromotionalPrice {get; set;}
    public required string PublishTime {get; set;}

}

public class RegularPrice
{
    public required Double RegPrice;
    public required string StartingFrom;
    public required string EndingAt;
    public required Boolean IsTerminated;    
}

public class PromotionalPrice
{
    public required Double promotionalPrice;
    public required string StartingFrom;
    public required string EndingAt;
}