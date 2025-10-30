namespace CentralizedExceptionHandling_CustomMiddleware.Models
{
    public class ErrorDTO
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public string? Details { get; set; } = "No details specified.";

    }
}
