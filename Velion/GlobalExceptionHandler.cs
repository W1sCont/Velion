using System;
using Application;
using Microsoft.AspNetCore.Diagnostics;

namespace Velion;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var velionEx = exception as VelionException;
        if(velionEx != null)
        {
            await Results.Problem(
                statusCode: (int)velionEx.HttpStatusCode,
                title: velionEx.Details,
                extensions: new Dictionary<string, object?>
                {
                    ["traceId"] = context.TraceIdentifier
                })
                .ExecuteAsync(context);
            return true;
        }


        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: exception?.Message,
            extensions: new Dictionary<string, object?>
            {
                ["traceId"] = context.TraceIdentifier
            })
            .ExecuteAsync(context);
        return true;
    }
}
