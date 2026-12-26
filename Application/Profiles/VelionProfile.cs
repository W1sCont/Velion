using AutoMapper;
using Domain;
using Application.DTO;

namespace Application.Profiles
{
    public class VelionProfile : Profile
    {
        public VelionProfile()
        {
            CreateMap<MediaContent, MediaContentDTO>().ReverseMap();

            CreateMap<Movie, MovieDTO>();
            CreateMap<Series, SeriesDTO>();

            CreateMap<MediaContent, MediaContentDTO>()
                .Include<Movie, MovieDTO>()
                .Include<Series, SeriesDTO>()
                .Include<Animation, AnimationDTO>()
                .Include<Anime, AnimeDTO>();

        // Похідні сутності -> похідні DTO
        CreateMap<Movie, MovieDTO>();
        CreateMap<Series, SeriesDTO>();
        CreateMap<Animation, AnimationDTO>();
        CreateMap<Anime, AnimeDTO>();
        }
    }
}