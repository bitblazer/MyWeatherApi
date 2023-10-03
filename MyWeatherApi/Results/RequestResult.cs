namespace MyWeatherApi.Results
{
    public class RequestResult
    {
        public bool Successful { get; set; }
        public string? Message { get; set; }

        private RequestResult(bool successful, string? message)
        {
            Successful = successful;
            Message = message;
        }

        public static RequestResult Create(bool successful, string? message = null)
        {
            return new(successful, message);
        }
    }
}
