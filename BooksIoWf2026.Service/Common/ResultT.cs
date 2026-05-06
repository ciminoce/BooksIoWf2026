namespace BooksIoWf2026.Service.Common
{
    public class Result<T> where T : class
    {
        public bool IsSuccess { get;  }
        public bool IsFailure => !IsSuccess;
        public List<string> Errors { get; set; } = new();
        public T? Value { get;  }
        private Result(bool isSuccess, T? value, List<string> errors){
            IsSuccess = isSuccess;
            Errors = errors;
            Value= value;
        }
        public static Result<T> Success(T? value)
        {
            return new Result<T>(true, value, new List<string>());
        }
        public static Result<T> Failure(List<string> errors)
        {
            return new Result<T>(false, default, errors);
        }
        public static Result<T> Failure(string error)
        {
            return new Result<T>(false, default, new List<string> { error });
        }
    }
}
