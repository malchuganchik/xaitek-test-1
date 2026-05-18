using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface IReservationRepository
    {
        Task<Reservation> CreateFromCartAsync(int userId, Cart cart);
    }
}
