namespace CodeScope.Analyzer.Models
{
    public class CodeAnalysisResult
    {
        public IEnumerable<ClassInfo> Classes { get; set; }
            = new List<ClassInfo>();

        public int TotalClasses => Classes.Count();

        public int TotalMethods =>
            Classes.Sum(c => c.Methods.Count()) + Interfaces.Sum(i=>i.Methods.Count());

        public IEnumerable<InterfaceInfo> Interfaces { get; set; } = new List<InterfaceInfo>();

        public int TotalInterfaces => Interfaces.Count();

        public IEnumerable<InheritanceInfo> Relationships { get; set; }
            = new List<InheritanceInfo>();
    }
}
