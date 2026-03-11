using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using HospitalManagement.Application.DTOs.Common;

namespace HospitalManagement.API.Filters;

public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(err => err.ErrorMessage))
                .ToList();

            var response = ApiResponse<object>.Fail("Validation failed", 422, errors);
            context.Result = new UnprocessableEntityObjectResult(response);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}