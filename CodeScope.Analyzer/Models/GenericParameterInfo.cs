namespace CodeScope.Analyzer.Models
{
    public class GenericParameterInfo
    {
        public string Name { get; set; } = string.Empty;

        public IEnumerable<string> Constraints { get; set; }
            = new List<string>();
    }
}
