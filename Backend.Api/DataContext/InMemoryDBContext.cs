using Backend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.DataContext
{
    public class InMemoryDBContext : DbContext
    {
        public InMemoryDBContext(DbContextOptions<InMemoryDBContext> options)
            : base(options)
        {

        }

        public DbSet<Customer> Customers { get; set; }
    }
}