namespace CodeScope.Analyzer.Models
{
    public class EnumInfo
    {
        public string Name { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Namespace { get; set; } = string.Empty;
        public IEnumerable<EnumMemberInfo> Members { get; set; }
            = new List<EnumMemberInfo>();
        public IEnumerable<AttributeInfo> Attributes { get; set; }
            = new List<AttributeInfo>();
    }
}
