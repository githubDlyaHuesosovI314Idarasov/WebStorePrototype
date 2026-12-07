namespace WebStorePrototype.Server.Models.API.Common
{
    public record Result(Boolean IsSuccess, Error? Error = null) 
    {
        public static Result Success() => new Result(true);
        public static Result Failure(Error error) => new Result(false, error);
    };
}
