namespace Civir.Application.Features.Users;

public class LoginVm
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;

    public string? Provider { get; set; }
    public string? ProviderUserId { get; set; }

}