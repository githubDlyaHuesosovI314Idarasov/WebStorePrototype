using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens.Experimental;
using Refit;
using System.Net;

namespace WebStorePrototype.Server.Services.Handlers
{
    public class ExceptionHandler : DelegatingHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;
        public ExceptionHandler(ILogger<ExceptionHandler> logger) 
        {
            _logger = logger;
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            catch (ApiException ex)
            {
                _logger.LogError($"Message: {ex.Message} \n LiqPay API request failed with status {ex.StatusCode}");
                return new HttpResponseMessage(ex.StatusCode);
            }
        }
       
    } 
}
