using AutoMapper;
using Domain;
using Application.DTO;

namespace Application.Profiles
{
    public class VelionProfile : Profile
    {
        public VelionProfile()
        {
            // MediaContent mappings
            CreateMap<MediaContent, MediaContentDTO>().ReverseMap();

            CreateMap<Movie, MovieDTO>();
            CreateMap<Series, SeriesDTO>();

            CreateMap<MediaContent, MediaContentDTO>()
                .Include<Movie, MovieDTO>()
                .Include<Series, SeriesDTO>()
                .Include<Animation, AnimationDTO>()
                .Include<Anime, AnimeDTO>();

            CreateMap<Movie, MovieDTO>();
        
            CreateMap<Series, SeriesDTO>();
        
            CreateMap<Animation, AnimationDTO>();
        
            CreateMap<Anime, AnimeDTO>();

            // User mappings
            CreateMap<User, UserDTO>().ReverseMap();

        }
    }
}