using System;
using System.Net;

namespace Application;

public class VelionException : Exception
{
    public HttpStatusCode HttpStatusCode { get; set; } = HttpStatusCode.InternalServerError;
    public string? Details { get; set; } 

    public VelionException(Exception ex)
    {
        HttpStatusCode = HttpStatusCode.InternalServerError;
        Details = ex.Message;
    }

    public VelionException(HttpStatusCode code, string details)
    {
        HttpStatusCode = code;
        Details = details;
    }

    public VelionException(HttpStatusCode code)
    {
        HttpStatusCode = code;
        Details = code.ToString();
    }
    public VelionException(string details)
    {
        HttpStatusCode = HttpStatusCode.InternalServerError;
        Details = details;
    }

    public VelionException(HttpStatusCode code, Exception ex)
    {
        HttpStatusCode = code;
        Details = ex.Message;
    }
}
