using PriceMS.DTO;
using System.Globalization;
using System.Xml.Linq;
using System.Xml.Serialization;
namespace PriceMS.Transformer;

public class PriceTransformerService : IPriceTransFormerService
{
    public List<XDocument> TransformPricePayload(List<InputDTO> inputDTOs)
    {
        List<XDocument> outputList = new List<XDocument>();
        foreach(InputDTO inputDTO in inputDTOs)
        {
            XElement output = Transform(inputDTO);
            XDocument document = new XDocument(
                output
            );
            //string xmlPayload = document.ToString();
            //Console.WriteLine(xmlPayload);
            outputList.Add(document);
        }
        return outputList;
    }

    private XElement Transform(InputDTO inputDTO)
    {
        int vatRegion=200;
        if(inputDTO.LocationID == "92" ||  inputDTO.LocationID == "99")
        {
            vatRegion = 100;
        }
        
        return new XElement("Price",
            new XElement("Store",
                new XElement("Name", inputDTO.LocationName),
                new XElement("ID", $"100{inputDTO.LocationID}"),
                new XElement("VatRegion", vatRegion)
        ),
            new XElement("Item", inputDTO.Sku),
            new XElement("SellingUom", inputDTO.Currency),
            new XElement("SellingPrice",
                new XElement("BasePrice", inputDTO.InitialPrice),
                CreateRegularPriceXML(inputDTO.RegularPrice),
                CreatePromotionalPriceXML(inputDTO.PromotionalPrice)
            )
        );
        
    }
    private XElement CreateRegularPriceXML(RegularPrice? regular)
    {
        if(regular == null) return new XElement("RegPrice");

        return new XElement("RegPrice",
                    new XElement("ChangePrice", regular.IsTerminated),
                    new XElement("Price", regular.RegPrice),
                    new XElement("ApplyTime",
                        new XElement("StartDate",
                            new XElement("Date", regular.StartingFrom.Substring(0, regular.StartingFrom.IndexOf('T'))),
                            new XElement("Time", regular.StartingFrom.Substring(regular.StartingFrom.IndexOf('T')+1)),
                            new XElement("TimeFormat", "hhmmss"),
                            new XElement("TimeZone", "UTC")),
                        new XElement("EndDate", 
                            new XElement("Date", regular.EndingAt.Substring(0, regular.EndingAt.IndexOf('T'))),
                            new XElement("Time", regular.EndingAt.Substring(regular.EndingAt.IndexOf('T')+1)),
                            new XElement("TimeFormat", "hhmmss"),
                            new XElement("TimeZone", "UTC"))
                        ));  
    }

    private XElement CreatePromotionalPriceXML(PromotionalPrice? promotional)
    {
        if(promotional == null) return new XElement("Promotion");

        return new XElement("Promotion",
                    new XElement("PromotionalPrice", promotional.PromotionPrice),
                    new XElement("ApplyTime",
                        new XElement("StartDate",
                            new XElement("Date", promotional.StartingFrom.Substring(0, promotional.StartingFrom.IndexOf('T'))),
                            new XElement("Time", promotional.StartingFrom.Substring(promotional.StartingFrom.IndexOf('T')+1)),
                            new XElement("TimeFormat", "hhmmss"),
                            new XElement("TimeZone", "UTC")),
                        new XElement("EndDate", 
                            new XElement("Date", promotional.EndingAt.Substring(0, promotional.EndingAt.IndexOf('T'))),
                            new XElement("Time", promotional.EndingAt.Substring(promotional.EndingAt.IndexOf('T')+1)),
                            new XElement("TimeFormat", "hhmmss"),
                            new XElement("TimeZone", "UTC"))
                        ));
    } 
}