namespace Admin_Dash.Models
{
    public class ApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public T? Value { get; set; }
        public List<ApiError> Errors { get; set; } = new();

        public ApiResult()
        {
        }

        public ApiResult(T value)
        {
            IsSuccess = true;
            Value = value;
            Errors = new List<ApiError>();
        }

        public ApiResult(string errorCode, string errorDescription)
        {
            IsSuccess = false;
            Value = default;
            Errors = new List<ApiError>
            {
                new ApiError { Code = errorCode, Description = errorDescription }
            };
        }

        public ApiResult(List<ApiError> errors)
        {
            IsSuccess = false;
            Value = default;
            Errors = errors;
        }

        public static ApiResult<T> Success(T value) => new ApiResult<T>(value);
        public static ApiResult<T> Failure(string code, string description) => new ApiResult<T>(code, description);
        public static ApiResult<T> Failure(List<ApiError> errors) => new ApiResult<T>(errors);
    }

    public class ApiError
    {
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
