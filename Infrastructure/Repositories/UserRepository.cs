using Application.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;
using Infrastructure.EF;
using Domain.Enum;

namespace Infrastructure.Repositories
{
    public class UserRepository : EFRepository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _db;

        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _db = context;
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User?> GetUserByPhoneAsync(string phone)
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Phone == phone);
        }
        public async Task<IEnumerable<User>> GetUsersByRoleAsync(RoleType role)
        {
            return await _db.Users.AsNoTracking().Where(u => u.Role == role).ToListAsync();
        }
        public async Task<User?> Login(string email, string password)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email && u.HashPassword == password);
            return user;
        }
    }
}
