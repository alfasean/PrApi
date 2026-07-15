namespace TaskApi.Application.Common;

public class Response(string message = "", string status = "success")
{
    public string Status { get; set; } = status;
    public string Message { get; set; } = message;
}

public class Response<T>(T data, string message = "")
{
    public string Message { get; set; } = message;
    public T Data { get; set; } = data;
}