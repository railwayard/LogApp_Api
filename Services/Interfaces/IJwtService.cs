
using LogApp.Api.Models.Identity;

namespace LogApp.Api.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
