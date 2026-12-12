using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class RegistrationDTO
    {
        public string Nickname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PasswordConfirm { get; set; } = string.Empty;
        public string? Avatar { get; set; }
    }
}
