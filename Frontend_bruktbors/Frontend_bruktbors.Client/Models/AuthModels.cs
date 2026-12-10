using System.ComponentModel.DataAnnotations;

namespace Frontend_bruktbors.Client.Models;

public class LoginModel
{
    [Required(ErrorMessage = "Skriv inn e-post.")]
    [EmailAddress(ErrorMessage = "Ugyldig e-postadresse.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Skriv inn passord.")]
    public string Password { get; set; } = "";
}

public class RegisterModel : LoginModel
{
    [Compare(nameof(Password), ErrorMessage = "Passordene er ikke like.")]
    public string ConfirmPassword { get; set; } = "";
}


public class LoginResponse { public string AccessToken { get; set; } = ""; }

public class UserDto
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public List<string> Roles { get; set; } = new();
}

public class ApiProblem { public Dictionary<string, string[]> Errors { get; set; } = new(); }