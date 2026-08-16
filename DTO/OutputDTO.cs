using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Scripts;
using PriceMs.DTO;

namespace PriceMS.DTO;

public class OutputDTO
{
    public required Price price;
}
public class Price
{
    public required Store store;
    public required string Item {get; set;}
    public required string SellingUom {get; set;}
    public required SellingPrice sellingPrice;
}

public class Store
{
    public required string Name {get; set;}
    public required string ID {get; set;}
    public required int VatRegion {get; set;}
}

public class SellingPrice
{
    public required Double BasePrice {get; set;}
    public required Reg_Price price;
    public required Promotion promotion;
}

public class Reg_Price
{
    public required Boolean CheangePrice {get; set;}
    public required Double Price {get; set;}
    public required ApplyTime applyTime;

}
public class Promotion
{
    public required Double PromotionalPrice {get; set;}
    public required ApplyTime applyTime;
}

public class ApplyTime
{
    public required DateData startDate;
    public required DateData endDate;
}

public class DateData
{
    public required string Date {get; set;}
    public required string Time {get; set;}
    public required string TimeFormat {get; set;}
    public required string TimeZone {get; set;}

}
