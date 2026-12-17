namespace WEB1.Module.DTOs
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Value { get; set; }
        public List<string>? Errors { get; set; }
    }

    public class ResponseListDTO<T>
    {
        public int page { get; set; }
        public int total { get; set; }
        public int quanty { get; set; }
        public List<T>? value { get; set; }
    }
}
