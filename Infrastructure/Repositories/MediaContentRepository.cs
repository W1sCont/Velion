using Application.Repositories;
using Domain;
using Infrastructure.EF;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class MediaContentRepository : EFRepository<MediaContent>, IMediaContentRepository
    {
        private readonly ApplicationDbContext _context;

        public MediaContentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MediaContent>> GetAllWithDetailsAsync()
        {
            return await _context.MediaContents.AsNoTracking()
                .Include(mc => mc.Genre)
                .ToListAsync();
        }

        public async Task<MediaContent?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.MediaContents.AsNoTracking()
                .Include(mc => mc.Genre)
                .FirstOrDefaultAsync(mc => mc.Id == id);
        }
    }
}