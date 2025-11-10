using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.Dtos;

public class LoginDto
{
    [Required, StringLength(100)]
    public string Username { get; set; } = "";

    [Required, StringLength(100)]
    public string Password { get; set; } = "";
}
