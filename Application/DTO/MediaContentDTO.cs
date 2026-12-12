using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public abstract class MediaContentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Poster { get; set; } = string.Empty;
        public string? Trailer { get; set; }
        public string Genre { get; set; } = null!;
        public bool IsAvailable { get; set; } = true;
    }
}
