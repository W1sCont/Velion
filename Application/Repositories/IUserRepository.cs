using Application.DTO;
using Domain;
using Domain.Enum;

namespace Application.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByPhoneAsync(string phone);
        Task<IEnumerable<User>> GetUsersByRoleAsync(RoleType role);
        Task<User?> Login(string mail, string password);
    }
}
