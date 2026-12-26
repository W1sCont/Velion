using Domain;

namespace Application.Repositories;

public interface IMediaContentRepository : IRepository<MediaContent>
{
    Task<IEnumerable<MediaContent>> GetAllWithDetailsAsync();
    Task<MediaContent?> GetByIdWithDetailsAsync(int id);
}