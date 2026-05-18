using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
