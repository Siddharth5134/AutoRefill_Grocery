using System;

namespace AutoRefillSystem.BusinessLogicLayer
{
    public class Result<T>
    {
        private int _statusCode = 200;
        public bool IsSuccess { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; }
        public Exception Exception { get; set; }
        
        public int StatusCode 
        { 
            get { return _statusCode; } 
            set { _statusCode = value; } 
        }
        
        public static Result<T> Success(T data, int statusCode = 200)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Data = data,
                ErrorMessage = null,
                Exception = null,
                StatusCode = statusCode
            };
        }

        public static Result<T> Failure(string errorMessage, int statusCode = 400)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Data = default(T),
                ErrorMessage = errorMessage,
                Exception = null,
                StatusCode = statusCode
            };
        }

        public static Result<T> Error(Exception exception, string errorMessage = "An error occurred", int statusCode = 500)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Data = default(T),
                ErrorMessage = errorMessage,
                Exception = exception,
                StatusCode = statusCode
            };
        }
        
    }
}
