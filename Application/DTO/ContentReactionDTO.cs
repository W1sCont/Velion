using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class ContentReactionDTO
    {
        public int UserId { get; set; }
        public string User { get; set; } = null!;
        public string MediaContent { get; set; } = null!;
        public bool IsLike { get; set; }
    }
}
