using Application.DTO;
namespace Application.Interfaces
{
    public interface IMediaContentService
    {
        Task AddMediaContentAsync(MediaContentDTO mediaContentDTO);
        Task UpdateMediaContentAsync(MediaContentDTO mediaContentDTO);
        Task DeleteMediaContentAsync(int mediaContentId);
        Task<IEnumerable<MediaContentDTO>> GetAllMediaContentsAsync();
        Task<MediaContentDTO?> GetMediaContentByIdAsync(int mediaContentId);
    }
}