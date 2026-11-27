using Microsoft.AspNetCore.Authorization;

namespace KooliProjekt.WebAPI.Controllers
{
    // Kõik haldus-kontrollerid (Teams, Matches, Users jne) pärivad sellest: ainult adminile
    [Authorize(Roles = "Admin")]
    public abstract class AdminApiControllerBase : ApiControllerBase
    {
    }
}
