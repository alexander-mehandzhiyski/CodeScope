namespace CodeScope.Analyzer.Models
{
    public class CodeAnalysisResult
    {
        public IEnumerable<ClassInfo> Classes { get; set; }
            = new List<ClassInfo>();

        public int TotalClasses => Classes.Count();

        public int TotalMethods =>
            Classes.Sum(c => c.Methods.Count()) +
            Interfaces.Sum(i => i.Methods.Count()) +
            Structs.Sum(s => s.Methods.Count()) +
            Records.Sum(r => r.Methods.Count());

        public int TotalStructs => Structs.Count();

        public int TotalRecords => Records.Count();

        public int TotalEnums => Enums.Count();

        public int TotalDependencies => Dependancies.Count();

        public int TotalDelegates => Delegates.Count();

        public int TotalExtensionMethods => ExtensionMethods.Count();

        public int TotalNestedTypes => NestedTypes.Count();

        public int TotalAsyncMethods => AsyncMethods.Count();

        public IEnumerable<InterfaceInfo> Interfaces { get; set; } = new List<InterfaceInfo>();

        public int TotalInterfaces => Interfaces.Count();

        public IEnumerable<InheritanceInfo> Relationships { get; set; }
            = new List<InheritanceInfo>();

        public IEnumerable<EnumInfo> Enums { get; set; }
            = new List<EnumInfo>();

        public IEnumerable<StructInfo> Structs { get; set; }
            = new List<StructInfo>();

        public IEnumerable<RecordInfo> Records { get; set; }
            = new List<RecordInfo>();

        public IEnumerable<DependancyInfo> Dependancies { get; set; }
            = new List<DependancyInfo>();

        public IEnumerable<DelegateInfo> Delegates { get; set; }
            = new List<DelegateInfo>();

        public IEnumerable<ExtensionMethodInfo> ExtensionMethods { get; set; }
            = new List<ExtensionMethodInfo>();

        public IEnumerable<NestedTypeInfo> NestedTypes { get; set; }
            = new List<NestedTypeInfo>();

        public IEnumerable<AsyncMethodInfo> AsyncMethods { get; set; }
            = new List<AsyncMethodInfo>();
    }
}
