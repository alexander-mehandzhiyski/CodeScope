namespace CodeScope.Analyzer.Models
{
    public class AsyncMethodInfo
    {
        public string Name { get; set; } = string.Empty;

        public string DeclaringType { get; set; } = string.Empty;

        public string ReturnType { get; set; } = string.Empty;

        public string Accessibility { get; set; } = string.Empty;

        public int AwaitCount { get; set; }

        public IEnumerable<string> AwaitedExpressions { get; set; }
            = new List<string>();
    }
}
