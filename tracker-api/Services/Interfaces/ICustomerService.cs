using TrackerApi.Dto;
using TrackerApi.Models;

namespace TrackerApi.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto> CreateCustomerAsync(CustomerDto customer);
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
        Task<CustomerDto?> GetCustomerByIdAsync(int Id);
        Task<int> UpdateCustomerAsync(CustomerDto customer);
        Task<int> DeleteCustomerAsync(int Id);
    }
}
