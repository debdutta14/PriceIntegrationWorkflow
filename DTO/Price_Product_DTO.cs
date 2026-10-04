namespace PriceMS.DTO;
public class Price_Product_DTO
{
    public required string id { get; init; }
    public string? rawPayload { get; init; }
    public required string recordType { get; init; }
    public required string status { get; set; }
    public int? retryCount { get; set; }
    public string? batchNo { get; set; }
    public long? timestamp { get; set; }
    public bool? markedForDelete { get; set; }
    public string? storeId { get; init; }
    public required string sku { get; init; }
}