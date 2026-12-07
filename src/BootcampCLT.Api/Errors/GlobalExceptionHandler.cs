using BootcampCLT.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace BootcampCLT.Api.Errors;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        IResult? result = exception switch
        {
            ValidationException validation => TypedResults.ValidationProblem(
                validation.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray())),
            DomainException domain => TypedResults.Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                detail: domain.Message),
            _ => null
        };

        if (result is null)
            return false;

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
