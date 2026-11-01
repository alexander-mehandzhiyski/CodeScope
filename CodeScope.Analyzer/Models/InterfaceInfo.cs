namespace CodeScope.Analyzer.Models
{
    public class InterfaceInfo
    {
        public string Name { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Namespace { get; set; } = string.Empty;

        public IEnumerable<MethodInfo> Methods { get; set; }
            = new List<MethodInfo>();

        public IEnumerable<PropertyInfo> Properties { get; set; }
            = new List<PropertyInfo>();
        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
        public IEnumerable<GenericParameterInfo> GenericParameters { get; set; }
            = new List<GenericParameterInfo>();
        public IEnumerable<IndexerInfo> Indexers { get; set; }
            = new List<IndexerInfo>();
    }
}
