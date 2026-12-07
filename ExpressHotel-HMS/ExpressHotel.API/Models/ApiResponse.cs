namespace ExpressHotel.API.Models
{
    public class ApiResponse
    {
        public ApiResponse() { }
        public ApiResponse(string message, object response, bool success, int httpStatus, List<Exception>? errors = null)
        {
            Message = message;
            Response = response;
            Success = success;
            Errors = errors;
        }

        public string Message { get; set; } = null!;
        public object Response { get; set; }
        public bool Success { get; set; } = true;
        public int HttpStatusCode { get; set; }
        public List<Exception>? Errors { get; set; } = new();
    }
}
