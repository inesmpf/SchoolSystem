namespace SchoolSystem.Models
{
    public class AlertListViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string ReportedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public string Status { get; set; } = string.Empty;

        public string StatusCssClass { get; set; } = string.Empty;
    }
}