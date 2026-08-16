using System.Xml.Linq;
using PriceMS.DTO;

namespace PriceMS.Transformer;

public interface IPriceTransFormerService
{
    public List<XElement> TransformPricePayload(List<InputDTO> inputDTOs);
    
}