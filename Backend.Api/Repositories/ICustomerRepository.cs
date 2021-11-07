using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend.Api.Models;

namespace Backend.Api.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer> GetCustomerAsync(Guid id);
        Task<IEnumerable<Customer>> GetCustomersAsync();
        Task<Customer> CreateCustomerAsync(Customer Customer);
        Task UpdateCustomerAsync(Customer Customer);
        Task DeleteCustomerAsync(Guid id);
        Task<IEnumerable<Customer>> QueryCustomersAsync(string name);
    }
}