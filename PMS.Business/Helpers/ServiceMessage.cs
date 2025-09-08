using System;

namespace PMS.Business.Helpers;

public class ServiceMessage
{
    public bool IsSucceed { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ServiceMessage<T>
{
    public bool IsSucceed { get; set; }
    public string Message { get; set; } = string.Empty;
    public int Count { get; set; }
    public T? Data { get; set; }
}

