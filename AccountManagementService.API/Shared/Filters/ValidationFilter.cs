using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AccountManagementService.API.Shared.Filters
{
    /// <summary>
    /// Runs the registered FluentValidation validator for every action argument (server-side input validation).
    /// Previously validators existed but were never executed.
    /// </summary>
    [NoLog]
    public sealed class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg is null) continue;

                var validatorType = typeof(IValidator<>).MakeGenericType(arg.GetType());
                if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator) continue;

                var result = await validator.ValidateAsync(
                    new ValidationContext<object>(arg), context.HttpContext.RequestAborted);

                if (!result.IsValid)
                {
                    var errors = result.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                    context.Result = new BadRequestObjectResult(new ValidationProblemDetails(errors));
                    return;
                }
            }

            await next();
        }
    }
}
