namespace CodeScope.Analyzer.Models
{
    public class EnumMemberInfo
    {
        public string Name { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
    }
}
