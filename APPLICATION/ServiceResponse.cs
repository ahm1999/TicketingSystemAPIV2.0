
namespace APPLICATION
{
    public class ServiceResponse<TResponse>
    {
        public int _StatusCode { get; }

        public IDictionary<string, string[]>? _ValidationErrors { get; }
        public string? _Message { get; }

        public bool _Success { get;  }

        public TResponse? _Payload { get;  }
        public ServiceResponse(int StatusCode, string Messege, bool Success)
        {
            _StatusCode = StatusCode;
            _Message = Messege;
            _Success = Success;
        }

        public ServiceResponse(int StatusCode,string Messege,bool Success,TResponse Payload):this(StatusCode, Messege, Success)
        {
            
            _Payload = Payload;

        }

        public ServiceResponse(int StatusCode, string Messege, bool Success, IDictionary<string, string[]>? validationErrors) : this(StatusCode, Messege, Success)
        {
            _ValidationErrors = validationErrors;
        }

        public static ServiceResponse<TResponse> Ok(TResponse payload, string? message = null, int statusCode = 200)
        => new ServiceResponse<TResponse>(statusCode, message ?? "Success", true, payload);

        public static ServiceResponse<TResponse> Fail(string message,int statusCode = 400)
            => new ServiceResponse<TResponse>(statusCode, message, false);

        public static ServiceResponse<TResponse> Fail(string message, IDictionary<string, string[]> validationErrors, int statusCode = 400)
            => new ServiceResponse<TResponse>(statusCode, message, false,validationErrors);

    }
}
