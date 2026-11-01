namespace CodeScope.Analyzer.Models
{
    public class MethodInfo
    {
        public string Name { get; set; } = null!;

        public string ReturnType { get; set; } = null!;

        public string Accessibility { get; set; } = null!;

        public IEnumerable<ParameterInfo> Parameters { get; set; }
            = new List<ParameterInfo>();
        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
        public IEnumerable<GenericParameterInfo> GenericParameters { get; set; }
            = new List<GenericParameterInfo>();
    }
}
