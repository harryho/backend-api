using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend.Api.Controllers;
using Backend.Api.Dtos;
using Backend.Api.Models;
using Backend.Api.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Backend.Api;

namespace Backend.UnitTests
{
    public class CustomerControllerTest
    {
        private readonly Mock<ICustomerRepository> repositoryStub = new();
        private readonly Mock<ILogger<CustomerController>> loggerStub = new();

        [Fact]
        public async Task Test_GetCustomerAsync_GetEmptyResult()
        {
            // Arrange
            repositoryStub.Setup(repo => repo.GetCustomerAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Customer)null);

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.GetCustomerAsync(Guid.NewGuid());

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Test_GetCustomerAsync_GetExpectedCustomer()
        {
            // Arrange
            Customer expectedCustomer = DummyCustomer();

            repositoryStub.Setup(repo => repo.GetCustomerAsync(It.IsAny<Guid>()))
                .ReturnsAsync(expectedCustomer);

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.GetCustomerAsync(Guid.NewGuid());

            // Assert
            var foundCustomer = result.Value as CustomerDto;

            expectedCustomer.Should().BeEquivalentTo(
                   foundCustomer,
                   options => options.ComparingByMembers<CustomerDto>().ExcludingMissingMembers()
               );
        }

        [Fact]
        public async Task Test_GetCustomersAsync_GetAllCustomers()
        {
            // Arrange
            var expectedCustomers = new[] { DummyCustomer(), DummyCustomer(), DummyCustomer() };

            repositoryStub.Setup(repo => repo.GetCustomersAsync())
                .ReturnsAsync(expectedCustomers);

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);


            // Act
            var actualCustomers = await controller.GetCustomersAsync();

            // Assert
            // actualCustomers.Should().AllBeOfType<Customer>();
            actualCustomers.Select(c => Mappings.Mapper.Map<CustomerDto, Customer>(c))
                .Should().BeEquivalentTo(expectedCustomers);
        }

        [Fact]
        public async Task Test_GetCustomersAsync_GetMatchingCustomers()
        {
            // Arrange
            var nameToMatch = Faker.Name.First();
            var allCustomers = new[]
            {
                new Customer(){ Firstname =  "NOT_A_REAL_NAME", Lastname = Faker.Name.Last() },
                new Customer(){ Firstname =  nameToMatch , Lastname = Faker.Name.Last()},
                new Customer(){ Firstname = Faker.Name.First() , Lastname =  nameToMatch }
            };

            var filteredCustomers = allCustomers.Where(
                    c => c.Firstname.Contains(nameToMatch, StringComparison.OrdinalIgnoreCase)
                    || c.Lastname.Contains(nameToMatch, StringComparison.OrdinalIgnoreCase));

            repositoryStub.Setup(repo => repo.QueryCustomersAsync(It.IsAny<String>()))
                .ReturnsAsync(filteredCustomers);



            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            IEnumerable<CustomerDto> foundCustomers = await controller.GetCustomersAsync(nameToMatch);

            // Assert
            foundCustomers.Select(c => Mappings.Mapper.Map<CustomerDto, Customer>(c))
                .Should().BeEquivalentTo(filteredCustomers);

        }

        [Fact]
        public async Task Test_CreateCustomerAsync_GetCreatedCustomer()
        {
            // Arrange
            var newCustomer = new CreateCustomerDto(
               Faker.Name.First(),
               Faker.Name.Last(),
               new DateTimeOffset(new DateTime(1999, 9, 9, 0, 0, 0), new TimeSpan(10, 0, 0))
            );

            var customerWithId = new Customer()
            {
                Id = Guid.NewGuid(),
                Firstname = newCustomer.Firstname,
                Lastname = newCustomer.Lastname,
                Dob = newCustomer.Dob
            };

            repositoryStub.Setup(repo => repo.CreateCustomerAsync(It.IsAny<Customer>()))
                .ReturnsAsync(customerWithId);

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.CreateCustomerAsync(newCustomer);

            // Assert
            var createdCustomer = result.Value as CustomerDto;
            newCustomer.Should().BeEquivalentTo(
                createdCustomer,
                options => options.ComparingByMembers<CustomerDto>().ExcludingMissingMembers()
            );
            createdCustomer.Id.Should().NotBeEmpty();

        }

        [Fact]
        public async Task Test_UpdateCustomerAsync_GetNoFoundMessage()
        {
            // Arrange
            repositoryStub.Setup(repo => repo.GetCustomerAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Customer)null);

            var itemToUpdate = new UpdateCustomerDto(
                Guid.NewGuid(),
                Faker.Name.First(),
                Faker.Name.Last(),
                new DateTimeOffset(new DateTime(1999, 9, 9, 0, 0, 0), new TimeSpan(10, 0, 0))
            );

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.UpdateCustomerAsync(It.IsAny<Guid>(), itemToUpdate);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Test_UpdateCustomerAsync_GeSuccessfulMessage()
        {
            // Arrange
            Customer existingCustomer = DummyCustomer();
            repositoryStub.Setup(repo => repo.GetCustomerAsync(It.IsAny<Guid>()))
                .ReturnsAsync(existingCustomer);

            var itemId = existingCustomer.Id;
            var itemToUpdate = new UpdateCustomerDto(
                itemId,
                Faker.Name.First(),
                Faker.Name.Last(),
                new DateTimeOffset(new DateTime(1999, 9, 9, 0, 0, 0), new TimeSpan(10, 0, 0))
            );

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.UpdateCustomerAsync(itemId, itemToUpdate);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task Test_DeleteCustomerAsync_GeNotFoundMessage()
        {
            // Arrange
            Customer existingCustomer = DummyCustomer();
            repositoryStub.Setup(repo => repo.GetCustomerAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Customer)null);

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.DeleteCustomerAsync(existingCustomer.Id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Test_DeleteCustomerAsync_GeSuccessfulMessage()
        {
            // Arrange
            Customer existingCustomer = DummyCustomer();
            repositoryStub.Setup(repo => repo.GetCustomerAsync(It.IsAny<Guid>()))
                .ReturnsAsync(existingCustomer);

            var controller = new CustomerController(repositoryStub.Object, loggerStub.Object);

            // Act
            var result = await controller.DeleteCustomerAsync(existingCustomer.Id);

            // Assert
            result.Should().BeOfType<NoContentResult>();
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
    }
}
