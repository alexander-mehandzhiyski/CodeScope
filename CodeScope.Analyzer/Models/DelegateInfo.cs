namespace CodeScope.Analyzer.Models
{
    public class DelegateInfo
    {
        public string Name { get; set; } = string.Empty;

        public string ReturnType { get; set; } = string.Empty;

        public string Accessibility { get; set; } = string.Empty;

        public IEnumerable<ParameterInfo> Parameters { get; set; }
            = new List<ParameterInfo>();

        public IEnumerable<string> GenericParameters { get; set; }
            = new List<string>();
    }
}
