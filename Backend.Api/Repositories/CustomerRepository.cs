using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend.Api.DataContext;
using Backend.Api.Models;
using System.Linq;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.Repositories
{

    public class CustomerRepository : ICustomerRepository
    {
        private InMemoryDBContext context;

        public CustomerRepository(InMemoryDBContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Customer>> GetCustomersAsync()
        {
            return await Task.FromResult(context.Customers.ToList());
        }

        public async Task<Customer> GetCustomerAsync(Guid id)
        {
            var customer = context.Customers
                .Where(customer => customer.Id == id).AsNoTracking().SingleOrDefault();
            return await Task.FromResult(customer);
        }

        public async Task<IEnumerable<Customer>> QueryCustomersAsync(string name)
        {
            var customer = context.Customers.Where(customer =>
                    customer.Firstname.Contains(name, StringComparison.OrdinalIgnoreCase)
                    || customer.Lastname.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .AsNoTracking().ToList();

            return await Task.FromResult(customer);
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            customer.Id = new Guid();
            customer.CreatedDate = DateTimeOffset.UtcNow;
            customer.ModifiedDate = DateTimeOffset.UtcNow;
            var newCustomer = context.Customers.Add(customer);
            context.SaveChanges();
            return await Task.FromResult(newCustomer.Entity);
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            var lCustomer = context.Set<Customer>().Local.FirstOrDefault(e => e.Id.Equals(customer.Id));
            context.Entry(lCustomer).State = EntityState.Detached;

            customer.CreatedDate = lCustomer.CreatedDate;
            customer.ModifiedDate = DateTimeOffset.UtcNow;

            context.Entry(customer).State = EntityState.Modified;
            context.SaveChanges();
            await Task.CompletedTask;
        }

        public async Task DeleteCustomerAsync(Guid id)
        {
            var customer = context.Customers.Find(id);
            context.Customers.Remove(customer);
            context.SaveChanges();
            await Task.CompletedTask;
        }
    }
}