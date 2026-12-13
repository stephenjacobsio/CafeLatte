namespace CafeLatte.API.Middleware.Helpers;
    
    public interface IExceptionToStatusCodeMapper
    {
        int GetStatusCode(Exception exception);
    }