namespace MyWeatherApi.Results.Generics
{
    public class RequestResult<TData> where TData : class
    {
        public bool Successful { get; set; }
        public string? Message { get; set; }
        public TData? Data { get; set; }

        private RequestResult(bool successful, string? message, TData? data)
        {
            Successful = successful;
            Message = message;
            Data = data;
        }

        public static RequestResult<TData> Create(bool successful, string? message = null, TData? data = null)
        {
            return new(successful, message, data);
        }
    }
}
