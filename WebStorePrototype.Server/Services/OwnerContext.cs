namespace WebStorePrototype.Server.Services
{
    public record OwnerRef(Boolean IsAuthenticated, String? UserId, Guid? AnonymousId);
    public interface IOwnerContext
    {
        public OwnerRef Current { get; }
    }

    public sealed class OwnerContext : IOwnerContext
    {
        private readonly IHttpContextAccessor _http;
        public OwnerContext(IHttpContextAccessor http)
        {
            _http = http;
        }

        public OwnerRef Current
        {
            get
            {
                var context = _http.HttpContext!;

                if (context.User.Identity?.IsAuthenticated == true)
                {
                    return new(true, context.User.FindFirst("sub")?.Value, null);
                }

                var raw = context.Items["anon_id"]?.ToString() ?? context.Request.Cookies["AnonymousId"];

                return new(false, null, Guid.TryParse(raw, out var anonymousId) ? anonymousId : null);
            }
        }
    }
}
