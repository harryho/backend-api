using System;
using System.ComponentModel.DataAnnotations;

namespace Backend.Api.Dtos
{
    public record CustomerDto(
        Guid Id, string Firstname,
        string Lastname,
        DateTimeOffset CreatedDate,
        DateTimeOffset ModifiedDate);
    public record CreateCustomerDto(
        [Required] string Firstname,
        [Required] string Lastname);
    public record UpdateCustomerDto(
        [Required] Guid Id,
        [Required] string Firstname,
        [Required] string Lastname);
}