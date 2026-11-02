namespace CodeScope.Application.Models.Filters
{
    public class AnalysisFilter
    {
        public string? SearchTerm { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string SortBy { get; set; } = "createdAt";

        public bool SortDescending { get; set; } = true;
    }
}
