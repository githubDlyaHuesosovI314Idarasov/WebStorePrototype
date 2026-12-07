using FluentValidation;
using MediatR;
using WebStorePrototype.Server.Models.API.Common;

namespace WebStorePrototype.Server.Services
{
    public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : Result
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            if (!validators.Any())
            {
                return await next();
            }

            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));
            var failure = results.SelectMany(r => r.Errors).FirstOrDefault();

            if(failure is null)
            {
                return await next();
            }

            return (TResponse)Result.Failure(new Error(failure.ErrorCode, failure.ErrorMessage));
        }
    }
}