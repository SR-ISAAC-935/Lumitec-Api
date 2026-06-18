namespace LumitecAPI.Clases
{
    public class ClsServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public static ClsServiceResult<T> Ok(string message, T data) => new ClsServiceResult<T>
        {
            Success = true,
            Message = message,
            Data = data

        };

        public static ClsServiceResult<T> Fail(string message) => new ClsServiceResult<T>
        {
            Success = false,
            Message = message,
            Data = default

        };
    }
}
