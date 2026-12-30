using Application.Interfaces;
using Application.DTO;
using Domain;
using Application.Repositories;
using AutoMapper;

namespace Infrastructure.Services
{
    public class MediaService(IUnitOfWork db, IMapper mapper)
    : IMediaContentService
{
    public async Task AddMediaContentAsync(MediaContentDTO mediaContentDTO)
    {
        var entity = mapper.Map<MediaContent>(mediaContentDTO);
        await db.Media.AddAsync(entity);
    }

    public async Task UpdateMediaContentAsync(MediaContentDTO mediaContentDTO)
    {
        var entity = mapper.Map<MediaContent>(mediaContentDTO);
        db.Media.Update(entity);
        await db.SaveChangesAsync();
        }

    public async Task DeleteMediaContentAsync(int mediaContentId)
    {
        var entity = await db.Media.GetByIdAsync(mediaContentId);
        if (entity is not null)
        {
            db.Media.Delete(entity);
            await db.SaveChangesAsync();    
        }
    }

    public async Task<IEnumerable<MediaContentDTO>> GetAllMediaContentsAsync()
    {
        var entities = await db.Media.GetAllAsync();
        return mapper.Map<IEnumerable<MediaContentDTO>>(entities);
    }

    public async Task<MediaContentDTO?> GetMediaContentByIdAsync(int mediaContentId)
    {
        var entity = await db.Media.GetByIdAsync(mediaContentId);
        return entity is not null ? mapper.Map<MediaContentDTO>(entity) : null;
    }
}
}