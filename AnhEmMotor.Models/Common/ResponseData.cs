namespace Application.Models.Common;

public class ResponseData<T>
{
    public ResponseData()
    {
        result = 0;
        time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        dataDescription = string.Empty;
        data = default;
        data2nd = null;
        error = new error();
    }

    public ResponseData(int result, int code, string message)
    {
        this.result = result;
        time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        dataDescription = string.Empty;
        data = default;
        data2nd = null;
        error = new error(code, message);
    }

    public int result { get; set; }
    public long time { get; set; }
    public string dataDescription { get; set; }
    public T? data { get; set; }
    public dynamic? data2nd { get; set; }
    public error error { get; set; }
}

#pragma warning disable CS8981
public class error
{
    public error()
    {
        code = 200;
        message = string.Empty;
    }

    public error(int code, string message)
    {
        this.code = code;
        this.message = message;
    }

    public int code { get; set; }
    public string message { get; set; }
}
#pragma warning restore CS8981
