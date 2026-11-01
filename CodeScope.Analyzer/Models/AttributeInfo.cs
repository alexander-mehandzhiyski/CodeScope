namespace CodeScope.Analyzer.Models
{
    public class AttributeInfo
    {
        public string Name { get; set; } = string.Empty;

        public IEnumerable<string> Arguments { get; set; }
            = new List<string>();
    }
}
