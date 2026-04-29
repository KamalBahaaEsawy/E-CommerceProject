using E_Commerce.Shared.ComminResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/controller")]
    public class BaseController : Controller
    {
        protected IActionResult HandlResult(Result result)
        {
            
            if (result.IsSuccess)
            {
                return NoContent();
            }
            else
            {
                return HandleProblem(result.Errors);
            }
        }

        protected ActionResult<T> HandlResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            else
            {
                return HandleProblem(result.Errors);
            }
        }
        protected ActionResult HandleProblem (IReadOnlyList <Error> error)
        {
           if (error.Count==0)
            {
                return Problem(statusCode: StatusCodes.Status500InternalServerError);
            }
            if (error.All(a => a.errorType==ErrorType.Validation))
            {
                return HandleValidationErorr(error);
            }
            else
            {
                return HandleSingleProblem(error[0]);
            }
        }

        private ActionResult HandleSingleProblem(Error error)
        {
            return Problem( error.Code,error.Description,type : error.errorType.ToString(),statusCode:MapErrorTypeToStatuscode(error.errorType));
        }

        private int MapErrorTypeToStatuscode(ErrorType errorType)
        {
            switch (errorType)
            {
                case ErrorType.NotFound:
                    return StatusCodes.Status404NotFound;
                case ErrorType.Failure:
                    return StatusCodes.Status401Unauthorized;
                case ErrorType.Forbidden:
                    return StatusCodes.Status403Forbidden;
                case ErrorType.InvalidCredentials:
                    return StatusCodes.Status401Unauthorized;
                case ErrorType.Validation:
                    return StatusCodes.Status400BadRequest;
                default :
                    return StatusCodes.Status500InternalServerError;
  
                
            }
        }

        private ActionResult HandleValidationErorr( IReadOnlyList<Error> errors)
        {
            var modlestatut = new ModelStateDictionary();
            foreach (var error in errors)
            {
                modlestatut.AddModelError(error.Code,error.Description);
            }
            return ValidationProblem(modlestatut);
        }
    }
}
