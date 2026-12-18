using System.ComponentModel.DataAnnotations;

namespace Application.DTO;

public sealed record RegisterRequest(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(50, MinimumLength = 3)] string Nickname,
    [Required, RegularExpression(@"^\+?[0-9]{7,19}$")] string Phone,
    [Required, StringLength(128, MinimumLength = 6)] string Password);

public sealed record LoginRequest(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(128)] string Password);

public sealed record AuthUser(int Id, string Email, string Nickname, string Role);

public sealed record LoginResponse(string Token, AuthUser User);