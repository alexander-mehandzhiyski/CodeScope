namespace CodeScope.Analyzer.Models
{
    public class MethodInfo
    {
        public string Name { get; set; } = null!;

        public string ReturnType { get; set; } = null!;

        public string Accessibility { get; set; } = null!;

        public IEnumerable<ParameterInfo> Parameters { get; set; }
            = new List<ParameterInfo>();
    }
}
