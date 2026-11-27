using System.Linq;
using System.Security.Claims;
using KooliProjekt.Application.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.WebAPI
{
    public class WebUserProvider : IUserProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WebUserProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? UserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
            {
                return null;
            }

            // JWT-s võib id claim olla kas tõlgitud (NameIdentifier) või algse lühinimega (nameid)
            var claim = user.Claims
                .Where(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "nameid")
                .FirstOrDefault();

            if (claim == null || !int.TryParse(claim.Value, out var id))
            {
                return null;
            }

            return id;
        }
    }
}
