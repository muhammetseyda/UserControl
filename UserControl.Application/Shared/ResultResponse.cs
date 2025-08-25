using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserControl.Application.Shared
{
    public class ResultResponse<T>
    {
        public bool Success { get; set; }
        public ErrorCodes? ErrorCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static ResultResponse<T> SuccessResult(T data, string? message = null) =>
            new() { Success = true, Data = data, Message = message };

        public static ResultResponse<T> Failure(ErrorCodes errorCode, string? message = null) =>
            new() { Success = false, ErrorCode = errorCode, Message = message };
    }
}
