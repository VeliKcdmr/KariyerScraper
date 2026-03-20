namespace KariyerScraper.API.Models
{
    public class JobListing
    {
        public string JobCode { get; set; } = string.Empty;       // RF-QP33700
        public string PositionId { get; set; } = string.Empty;    // 5997
        public string CompanyId { get; set; } = string.Empty;     // 10270
        public string Title { get; set; } = string.Empty;         // Genel Başvuru
        public string Company { get; set; } = string.Empty;       // Dalan Kimya...
        public string City { get; set; } = string.Empty;          // İzmir
        public string Sector { get; set; } = string.Empty;        // Kimya
        public string WorkType { get; set; } = string.Empty;      // Tam zamanlı
        public string WorkModel { get; set; } = string.Empty;     // İş Yerinde
        public string TimeAgo { get; set; } = string.Empty;       // 8 gün
        public string Url { get; set; } = string.Empty;           // /is-ilani/...
        public string CompanyLogoUrl { get; set; } = string.Empty;
        public DateTime ScrapedAt { get; set; } = DateTime.UtcNow;
    }

    public record SearchRequest(
        string Keyword,
        string Location = "",
        int Page = 1,
        int PageSize = 20
    );

    public class SearchResponse
    {
        public List<JobListing> Jobs { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
