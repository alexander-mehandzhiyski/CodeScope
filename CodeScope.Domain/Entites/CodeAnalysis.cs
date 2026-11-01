namespace CodeScope.Domain.Entites
{
    public class CodeAnalysis
    {
        public Guid Id { get; set; }

        public string SourceCode { get; set; } = null!;

        public string JsonResult { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
