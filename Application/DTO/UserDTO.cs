using Domain;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public RoleType Role { get; set; } = RoleType.Viewer;
        public DateTime RegisteredAt { get; set; }
    }
}
