using Application.Repositories;
using Infrastructure.EF;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IUserRepository? _userRepository;
        private IMediaContentRepository? _mediaContentRepository;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        public IUserRepository User => _userRepository ??= new UserRepository(_context);
        public IMediaContentRepository Media => _mediaContentRepository ??= new MediaContentRepository(_context);
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
