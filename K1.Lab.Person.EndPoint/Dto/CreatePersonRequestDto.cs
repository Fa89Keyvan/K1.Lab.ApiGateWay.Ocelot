using System.ComponentModel.DataAnnotations;

namespace K1.Lab.PersonApi.EndPoint.Dto;

public sealed class CreatePersonRequestDto
{
    [Required]
    [MaxLength(50)]
    [MinLength(2)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    [MinLength(2)]
    public string LastName { get; set; } = null!;
}
