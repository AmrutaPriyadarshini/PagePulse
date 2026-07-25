namespace PagePulse.Models
{
    public class AuditReport
    {
        public int HttpStatus { get; set; }

        public long ResponseTime { get; set; }

        public string? PageTitle { get; set; }

        public string? MetaDescription { get; set; }

        public int H1Count { get; set; }

        public int ImagesWithoutAlt { get; set; }

        public int WordCount { get; set; }

        public string? Error { get; set; }
    }
}
