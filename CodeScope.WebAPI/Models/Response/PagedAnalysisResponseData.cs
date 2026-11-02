namespace CodeScope.WebAPI.Models.Response
{
    public class PagedAnalysisResponseData
    {
        public IEnumerable<CodeAnalysisResponseData> Items { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}
