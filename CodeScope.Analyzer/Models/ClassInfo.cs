namespace CodeScope.Analyzer.Models
{
    public class ClassInfo
    {
        public string Name { get; set; } = null!;

        public string Namespace { get; set; } = string.Empty;

        public IEnumerable<MethodInfo> Methods { get; set; }
            = new List<MethodInfo>();
    }
}
