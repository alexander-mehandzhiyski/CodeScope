namespace CodeScope.Analyzer.Models
{
    public class ExtensionMethodInfo
    {
        public string Name { get; set; } = string.Empty;

        public string DeclaringType { get; set; } = string.Empty;

        public string ExtendedType { get; set; } = string.Empty;

        public string ReturnType { get; set; } = string.Empty;

        public string Accessibility { get; set; } = string.Empty;

        public IEnumerable<ParameterInfo> Parameters { get; set; }
            = new List<ParameterInfo>();
    }
}
