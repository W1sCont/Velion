using Application.DTO;
using Application.Interfaces;
using Application.Repositories;
using AutoMapper;
using Domain;

namespace Infrastructure.Services
{
    public class UserService(IUnitOfWork bd, IMapper mapper)
    : IUserService
    {
        public async Task AddUserAsync(RegistrationDTO userDTO)
        {
            var existingUser = await bd.User.GetUserByEmailAsync(userDTO.Email.Trim().ToLowerInvariant());
            if (existingUser is not null)
                throw new InvalidOperationException("User with this email already exists.");

            var entity = mapper.Map<User>(userDTO);
            // захешувати пароль через IPasswordHasher
            await bd.User.AddAsync(entity);
            await bd.SaveChangesAsync();
        }
        public async Task<UserDTO?> UpdateUserAsync(UpdateUserDTO userDTO)
        {
            var user = await bd.User.GetByIdAsync(userDTO.Id);
            if (user is null)
            {
                return null;
            }

            var normalizedEmail = userDTO.Email.Trim().ToLowerInvariant();
            if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
            {
                var existing = await bd.User.GetUserByEmailAsync(normalizedEmail);
                if (existing is not null && existing.Id != user.Id)
                    throw new InvalidOperationException("Email already in use.");
            }

            user.Nickname = userDTO.Nickname.Trim();
            user.Email = normalizedEmail;
            user.Phone = userDTO.Phone.Trim();
            user.Avatar = userDTO.Avatar;

            bd.User.Update(user);
            await bd.SaveChangesAsync();

            return mapper.Map<UserDTO>(user);
        }
        public async Task DeleteUserAsync(int userId)
        {
            var entity = await bd.User.GetByIdAsync(userId);
            if (entity is not null)
            {
                bd.User.Delete(entity);
                await bd.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var entities = await bd.User.GetAllAsync();
            return mapper.Map<IEnumerable<UserDTO>>(entities);
        }
        public async Task<UserDTO?> GetUserByIdAsync(int userId)
        {
            var entity = await bd.User.GetByIdAsync(userId);
            return entity is not null ? mapper.Map<UserDTO>(entity) : null;
        }
        public async Task<UserDTO?> LoginAsync(LoginDTO login)
        {
            var normalizedEmail = login.Email.Trim().ToLowerInvariant();
            var user = await bd.User.GetUserByEmailAsync(normalizedEmail);

            // VerifyHashedPassword

            if (user is null || (user.Email != normalizedEmail || user.HashPassword != login.Password))
            {
                return null;
            }
            return mapper.Map<UserDTO>(user);
        }
    }
}
