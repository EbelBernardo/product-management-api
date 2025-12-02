using System.Reflection.Metadata;

namespace ProductManagement.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<string>? Error { get; set; }
    }
}
