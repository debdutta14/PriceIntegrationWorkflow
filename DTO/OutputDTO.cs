// using Microsoft.Azure.Cosmos;
// using Microsoft.Azure.Cosmos.Scripts;

// namespace PriceMS.DTO;

// public class OutputDTO
// {
//     public required Price Price;
// }
// public class Price
// {
//     public required Store Store;
//     public required string Item {get; set;}
//     public required string SellingUom {get; set;}
//     public required SellingPrice SellingPrice;
// }

// public class Store
// {
//     public required string Name {get; set;}
//     public required string ID {get; set;}
//     public required int VatRegion {get; set;}
// }

// public class SellingPrice
// {
//     public required decimal BasePrice {get; set;}
//     public required RegPrice RegPrice;
//     public required Promotion Promotion;
// }

// public class RegPrice
// {
//     public required Boolean CheangePrice {get; set;}
//     public required decimal Price {get; set;}
//     public required ApplyTime ApplyTime;

// }
// public class Promotion
// {
//     public required decimal PromotionalPrice {get; set;}
//     public required ApplyTime ApplyTime;
// }

// public class ApplyTime
// {
//     public required DateData StartDate;
//     public required DateData EndDate;
// }

// public class DateData
// {
//     public required string Date {get; set;}
//     public required string Time {get; set;}
//     public required string TimeFormat {get; set;}
//     public required string TimeZone {get; set;}

// }
