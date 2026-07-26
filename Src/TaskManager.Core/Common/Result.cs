namespace TaskManager.Core.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public List<string> Errors { get; } = new();
        public int StatusCode { get; }

        // Constructor 
        protected Result(int statusCode)
        {
            IsSuccess = true;
            StatusCode = statusCode;
        }

        // Constructor 
        protected Result(List<string> errors, int statusCode)
        {
            IsSuccess = false;
            Errors = errors ?? new List<string>();
            StatusCode = statusCode;
        }

        public static Result Success(int statusCode = 200) => new(statusCode);

        public static Result Failure(string error, int statusCode = 400) =>
            new(new List<string> { error }, statusCode);

        public static Result Failure(List<string> errors, int statusCode = 400) =>
            new(errors, statusCode);
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        private Result(T value, int statusCode) : base(statusCode)
        {
            Value = value;
        }

        private Result(List<string> errors, int statusCode) : base(errors, statusCode)
        {
            Value = default;
        }

        public static Result<T> Success(T value, int statusCode = 200) =>
            new(value, statusCode);

        public static new Result<T> Failure(string error, int statusCode = 400) =>
            new(new List<string> { error }, statusCode);

        public static new Result<T> Failure(List<string> errors, int statusCode = 400) =>
            new(errors, statusCode);

        public static implicit operator Result<T>(T value) => Success(value);
    }
}
