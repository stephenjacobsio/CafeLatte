using System.ComponentModel.DataAnnotations;
using System.Net;
using CafeLatte.Domain.Exceptions;

namespace CafeLatte.API.Middleware.Helpers
{
    public class ExceptionToStatusCodeMapper : IExceptionToStatusCodeMapper
    {
        public int GetStatusCode(Exception exception) =>
            exception switch
            {
                ValidationException => (int)HttpStatusCode.BadRequest,
                KeyNotFoundException => (int)HttpStatusCode.NotFound,
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                InvalidCoffeeShopException => (int)HttpStatusCode.UnprocessableEntity,
                _ => (int)HttpStatusCode.InternalServerError
            };
    }
}