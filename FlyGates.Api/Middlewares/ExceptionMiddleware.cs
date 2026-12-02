using System.Net;
using FlyGates.Application.Exceptions;
using FlyGates.Model;
using Newtonsoft.Json;

namespace FlyGates.Middlewares;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BaseException ex)
        {
            if (ex.StatusCode == (int)HttpStatusCode.InternalServerError)
            {
                logger.LogError(ex, "Application error while processing {Method} {Path}.",
                    context.Request.Method, context.Request.Path);
                await HandleExceptionAsync(
                    context,
                    new BaseException("An unexpected error occurred.", (int)HttpStatusCode.InternalServerError));
                return;
            }

            await HandleExceptionAsync(context, ex);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unhandled exception while processing {Method} {Path}.",
                context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, new BaseException("An unexpected error occurred.", (int)HttpStatusCode.InternalServerError));
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, BaseException exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = exception.StatusCode;

        ErrorResponse response = new()
        {
            Message = exception.Message,
            StatusCode = exception.StatusCode
        };

        string jsonResponse = JsonConvert.SerializeObject(response);
        return context.Response.WriteAsync(jsonResponse);
    }
}
