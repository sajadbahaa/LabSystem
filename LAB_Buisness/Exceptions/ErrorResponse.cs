namespace LAB_Buisness.Exceptions
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
        public string? Details { get; set; }    
        public string? Path { get; set; }       
    }

}
