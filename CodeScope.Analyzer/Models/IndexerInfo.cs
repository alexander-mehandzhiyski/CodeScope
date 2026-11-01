namespace CodeScope.Analyzer.Models
{
    public class IndexerInfo
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Accessibility { get; set; } = string.Empty;

        public bool HasGetter { get; set; }

        public bool HasSetter { get; set; }

        public IEnumerable<ParameterInfo> Parameters { get; set; }
            = new List<ParameterInfo>();

        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
    }
}
