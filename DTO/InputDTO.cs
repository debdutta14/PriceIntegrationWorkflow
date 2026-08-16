
namespace PriceMS.DTO;

public class InputDTO
{
    public required string LocationID { get; set; }
    public required string LocationName { get; set; }
    public required string Sku { get; set; }
    public required string Currency { get; set; }
    public required decimal InitialPrice { get; set; }

    public RegularPrice? RegularPrice { get; set; }
    public PromotionalPrice? PromotionalPrice { get; set; }

    public required string PublishTime { get; set; }
}

public class RegularPrice
{
    public required decimal RegPrice { get; set; }
    public required string StartingFrom { get; set; }
    public required string EndingAt { get; set; }
    public required bool IsTerminated { get; set; }
}

public class PromotionalPrice
{
    public required decimal PromotionPrice { get; set; }
    public required string StartingFrom { get; set; }
    public required string EndingAt { get; set; }
}