using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class EpisodeDTO
    {
        public int Id { get; set; }
        public int EpisodeNumber { get; set; }
        public string? Name { get; set; }
        public string EpisodeVideoUrl { get; set; } = string.Empty;
        public string Season { get; set; } = null!;
    }
}
