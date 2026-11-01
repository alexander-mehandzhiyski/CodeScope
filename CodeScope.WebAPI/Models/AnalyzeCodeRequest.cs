using System.ComponentModel.DataAnnotations;

namespace CodeScope.WebAPI.Models
{
    public class AnalyzeCodeRequest
    {
        [Required]
        [MinLength(1)]
        public string SourceCode { get; set; } = null!;
    }
}
