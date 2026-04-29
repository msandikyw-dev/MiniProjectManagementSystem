namespace MiniProjectManagementSystem.Shared;

public class BaseResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    public static BaseResponse SuccessResponse(string message = "Success") => new BaseResponse { Success = true, Message = message };
    public static BaseResponse ErrorResponse(string message = "Error") => new BaseResponse { Success = false, Message = message };
}

public class BaseResponse<T> : BaseResponse
{
    public T? Data { get; set; }

    public static BaseResponse<T> SuccessResponse(T data, string message = "Success") => new BaseResponse<T> { Success = true, Message = message, Data = data };
    public new static BaseResponse<T> ErrorResponse(string message = "Error") => new BaseResponse<T> { Success = false, Message = message };
}
