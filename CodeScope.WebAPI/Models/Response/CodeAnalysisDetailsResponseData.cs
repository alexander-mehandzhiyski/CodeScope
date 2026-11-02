using System.Text.Json;

namespace CodeScope.WebAPI.Models.Response
{
    public class CodeAnalysisDetailsResponseData
    {
        public Guid Id { get; set; }

        public string SourceCode { get; set; } = null!;

        public JsonElement JsonResult { get; set; }

        public DateTime CreatedAt { get; set; }
    }       
}
