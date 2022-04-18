using System;
using System.ComponentModel.DataAnnotations;

namespace Backend.Api.Dtos
{
    public record CustomerDto(
        Guid Id, string Firstname,
        string Lastname,
        DateTimeOffset Dob,
        DateTimeOffset CreatedDate,
        DateTimeOffset ModifiedDate);
    public record CreateCustomerDto(
        [Required] string Firstname,
        [Required] string Lastname,
        [Required] DateTimeOffset Dob
        );
    public record UpdateCustomerDto(
        [Required] Guid Id,
        [Required] string Firstname,
        [Required] string Lastname,
        [Required] DateTimeOffset Dob);
}