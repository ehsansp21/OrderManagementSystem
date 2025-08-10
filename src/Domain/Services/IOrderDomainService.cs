using System.Threading.Tasks;

namespace OrderManagement.Domain.Services
{
    public interface IOrderDomainService
    {
        Task<bool> ValidateOrderAsync(Entities.Order order);
    }
}
