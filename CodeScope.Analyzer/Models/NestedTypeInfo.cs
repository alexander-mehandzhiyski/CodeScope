namespace CodeScope.Analyzer.Models
{
    public class NestedTypeInfo
    {
        public string Name { get; set; } = string.Empty;

        public string DeclaringType { get; set; } = string.Empty;

        public string TypeKind { get; set; } = string.Empty;

        public string Accessibility { get; set; } = string.Empty;
    }
}
