namespace CodeScope.Analyzer.Models
{
    public class ConstructorInfo
    {
        public string Name { get; set; } = string.Empty;

        public string Accessability { get; set; } = string.Empty;

        public IEnumerable<ParameterInfo> Parameters { get; set; }
            = new List<ParameterInfo>();
        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
    }
}
