using System.ComponentModel.DataAnnotations;

namespace K1.Lab.PersonApi.EndPoint.Dto;

public sealed class UpdatePersonRequestDto
{
    [MaxLength(50)]
    [MinLength(2)]
    public string? FirstName { get; set; }

    [MaxLength(50)]
    [MinLength(2)]
    public string? LastName { get; set; }
}
