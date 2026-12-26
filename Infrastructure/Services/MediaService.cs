using Application.Interfaces;
using Application.DTO;
using Domain;
using Application.Repositories;
using AutoMapper;

namespace Infrastructure.Services
{
    public class MediaService(IRepository<MediaContent> mediaContentRepository, IMapper mapper)
    : IMediaContentService
{
    public async Task AddMediaContentAsync(MediaContentDTO mediaContentDTO)
    {
        var entity = mapper.Map<MediaContent>(mediaContentDTO);
        await mediaContentRepository.AddAsync(entity);
    }

    public async Task UpdateMediaContentAsync(MediaContentDTO mediaContentDTO)
    {
        var entity = mapper.Map<MediaContent>(mediaContentDTO);
        await mediaContentRepository.UpdateAsync(entity);
    }

    public async Task DeleteMediaContentAsync(int mediaContentId)
    {
        var entity = await mediaContentRepository.GetByIdAsync(mediaContentId);
        if (entity is not null)
        {
            await mediaContentRepository.DeleteAsync(entity);
        }
    }

    public async Task<IEnumerable<MediaContentDTO>> GetAllMediaContentsAsync()
    {
        var entities = await mediaContentRepository.GetAllAsync();
        return mapper.Map<IEnumerable<MediaContentDTO>>(entities);
    }

    public async Task<MediaContentDTO?> GetMediaContentByIdAsync(int mediaContentId)
    {
        var entity = await mediaContentRepository.GetByIdAsync(mediaContentId);
        return entity is not null ? mapper.Map<MediaContentDTO>(entity) : null;
    }
}
}