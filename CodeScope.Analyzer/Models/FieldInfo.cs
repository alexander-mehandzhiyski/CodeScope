namespace CodeScope.Analyzer.Models
{
    public class FieldInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Accessibility { get; set; } = string.Empty;
        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
    }
}
