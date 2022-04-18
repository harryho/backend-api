using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend.Api.Dtos;
using Backend.Api.Models;
using Backend.Api.Repositories;
using FluentAssertions;
using Xunit;
using Microsoft.EntityFrameworkCore;
using Backend.Api.DataContext;

namespace Backend.UnitTests
{
    public class CustomerRepositoryTest
    {

        [Fact]
        public async Task Test_GetCustomerAsync_GetEmptyResult()
        {
            // Arrange
            var dbContext = CreateDbContext();
            var repository = new CustomerRepository(dbContext);

            // Act
            var result = await repository.GetCustomerAsync(Guid.NewGuid());

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Test_GetCustomerAsync_GetExpectedCustomer()
        {
            // Arrange
            var dbContext = CreateDbContext();
            Customer expectedCustomer = DummyCustomer();
            dbContext.Customers.Add(expectedCustomer);
            dbContext.SaveChanges();
            var repository = new CustomerRepository(dbContext);

            // Act
            var result = await repository.GetCustomerAsync(expectedCustomer.Id);

            // Assert
            result.Should().BeEquivalentTo(expectedCustomer);
        }

        [Fact]
        public async Task Test_GetCustomersAsync_GetAllCustomers()
        {
            // Arrange
            var dbContext = CreateDbContext();
            var expectedCustomers = new[] { DummyCustomer(), DummyCustomer(), DummyCustomer() };

            dbContext.Customers.AddRange(expectedCustomers);
            dbContext.SaveChanges();
            var repository = new CustomerRepository(dbContext);
            // Act
            var actualCustomers = await repository.GetCustomersAsync();

            // Assert
            actualCustomers.Should().BeEquivalentTo(expectedCustomers);
        }

        [Fact]
        public async Task Test_GetCustomersAsync_GetMatchingCustomers()
        {
            // Arrange
            var dbContext = CreateDbContext();
            var nameToMatch = Faker.Name.First();
            var allCustomers = new[]
            {
                new Customer(){ Firstname =  "NOT_A_REAL_NAME", Lastname = Faker.Name.Last() },
                new Customer(){ Firstname =  nameToMatch , Lastname = Faker.Name.Last()},
                new Customer(){ Firstname = Faker.Name.First() , Lastname =  nameToMatch }
            };

            dbContext.Customers.AddRange(allCustomers);
            dbContext.SaveChanges();
            var repository = new CustomerRepository(dbContext);

            // Act
            IEnumerable<Customer> foundCustomers = await repository.QueryCustomersAsync(nameToMatch);

            // Assert
            foundCustomers.Should().OnlyContain(
                c => c.Firstname == allCustomers[1].Firstname
                || c.Lastname == allCustomers[2].Lastname
            );

        }

        [Fact]
        public async Task Test_CreateCustomerAsync_GetCreatedCustomer()
        {
            // Arrange
            var dbContext = CreateDbContext();
            var newCustomer = new CreateCustomerDto(
               Faker.Name.First(),
               Faker.Name.Last(),
               new DateTimeOffset(new DateTime(1999, 9, 9, 0, 0, 0), new TimeSpan(10, 0, 0))
            );

            var customerWithoutId = new Customer()
            {
                Firstname = newCustomer.Firstname,
                Lastname = newCustomer.Lastname,
                Dob = newCustomer.Dob
            };

            var repository = new CustomerRepository(dbContext);

            // Act
            var createdCustomer = await repository.CreateCustomerAsync(customerWithoutId);

            // Assert
            newCustomer.Should().BeEquivalentTo(
                createdCustomer,
                options => options.ComparingByMembers<CustomerDto>().ExcludingMissingMembers()
            );
            createdCustomer.Id.Should().NotBeEmpty();

        }

        [Fact]
        public async Task Test_UpdateCustomerAsync_UpdateExistingCustomerName()
        {
            // Arrange
            var dbContext = CreateDbContext();
            Customer existingCustomer = DummyCustomer();
            dbContext.Customers.Add(existingCustomer);
            dbContext.SaveChanges();
            var customerId = dbContext.Customers.FirstOrDefault().Id;
            var customerToUpdate = new Customer()
            {
                Id = customerId,
                Firstname = Faker.Name.First(),
                Lastname = Faker.Name.Last()
            };

            var repository = new CustomerRepository(dbContext);

            // Act
            await repository.UpdateCustomerAsync(customerToUpdate);

            // Assert
            dbContext.Customers.FirstOrDefault().Should().BeEquivalentTo(
                customerToUpdate,
                options => options.ComparingByMembers<CustomerDto>().ExcludingMissingMembers()
            );

        }

        [Fact]
        public async Task Test_DeleteCustomerAsync_RemoveExistingCustomer()
        {
            // Arrange
            var dbContext = CreateDbContext();
            Customer existingCustomer = DummyCustomer();
            dbContext.Customers.Add(existingCustomer);
            dbContext.SaveChanges();
            var customerId = dbContext.Customers.FirstOrDefault().Id;


            var repository = new CustomerRepository(dbContext);
            // Act
            await repository.DeleteCustomerAsync(customerId);

            // Assert
            dbContext.Customers.Count().Should().Be(0);
        }

        private Customer DummyCustomer()
        {
            return new()
            {
                Id = Guid.NewGuid(),
                Firstname = Faker.Name.First(),
                Lastname = Faker.Name.Last(),
                Dob = new DateTimeOffset(new DateTime(1999, 9, 9, 0, 0, 0), new TimeSpan(10, 0, 0)),
                CreatedDate = DateTimeOffset.UtcNow,
                ModifiedDate = DateTimeOffset.UtcNow
            };
        }

        private InMemoryDBContext CreateDbContext()
        {
            return new InMemoryDBContext(
                 new DbContextOptionsBuilder<InMemoryDBContext>().
                     UseInMemoryDatabase(
                         databaseName: Guid.NewGuid().ToString()).Options);
        }
    }

}
