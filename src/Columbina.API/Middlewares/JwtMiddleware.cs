using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

namespace Columbina.Api.Middlewares;

public class JwtMiddleware : JwtBearerEvents
{
    public override async Task Challenge(JwtBearerChallengeContext ctx)
    {
        ctx.HandleResponse();
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        ctx.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Title = "Unauthorized",
            Type = "https://datatracker.ietf.org/doc/html/rfc7235#section-3.1",
            Status = StatusCodes.Status401Unauthorized,
            Detail = "Authentication failed. Token is missing or invalid.",
            Instance = ctx.Request.Path
        };

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase
        };

        await ctx.Response.WriteAsJsonAsync(problemDetails, jsonOptions);
    }
}