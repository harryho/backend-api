using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Backend.Api.Models;
using Backend.Api.Repositories;
using Backend.Api.Dtos;

namespace Backend.Api.Controllers
{
    [ApiController]
    [Route("customers")]
    public class CustomerController : ControllerBase
    {
        private readonly ILogger<CustomerController> logger;

        private readonly ICustomerRepository repository;

        public CustomerController(ICustomerRepository repository, ILogger<CustomerController> logger)
        {
            this.repository = repository;
            this.logger = logger;
        }

        // GET /customers?name=any_value
        [HttpGet]
        public async Task<IEnumerable<CustomerDto>> GetCustomersAsync(string name = null)
        {
            var customers = new List<CustomerDto>().AsEnumerable();
            if (!string.IsNullOrWhiteSpace(name))
            {
                customers = (await repository.QueryCustomersAsync(name))
                                    .Select(c => Mappings.Mapper.Map<Customer, CustomerDto>(c));
            }
            else
            {
                customers = (await repository.GetCustomersAsync())
                                    .Select(c => Mappings.Mapper.Map<Customer, CustomerDto>(c));
            }

            logger.LogInformation($"{DateTime.UtcNow.ToString("hh:mm:ss")}: Retrieved {customers.Count()} customers");

            return customers;
        }

        // GET /customers/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomerAsync(Guid id)
        {
            var customer = await repository.GetCustomerAsync(id);

            if (customer is null)
            {
                return NotFound();
            }

            return Mappings.Mapper.Map<Customer, CustomerDto>(customer);
        }

        // POST /customers
        [HttpPost]
        public async Task<ActionResult<CustomerDto>> CreateCustomerAsync(CreateCustomerDto customerDto)
        {
            var customer = await repository.CreateCustomerAsync(
               Mappings.Mapper.Map<CreateCustomerDto, Customer>(customerDto));

            return Mappings.Mapper.Map<Customer, CustomerDto>(customer);;
        }

        // PUT /customers/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCustomerAsync(Guid id, UpdateCustomerDto customerDto)
        {
            var cusomter = await repository.GetCustomerAsync(id);

            if (cusomter is null)
            {
                return NotFound();
            }

            var updatedCustomer = Mappings.Mapper.Map<UpdateCustomerDto, Customer>(customerDto);
            updatedCustomer.Id = id;

            await repository.UpdateCustomerAsync(updatedCustomer);

            return NoContent();
        }

        // DELETE /customers/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCustomerAsync(Guid id)
        {
            var existingCustomer = await repository.GetCustomerAsync(id);

            if (existingCustomer is null)
            {
                return NotFound();
            }

            await repository.DeleteCustomerAsync(id);
            return NoContent();
        }
    }
}
