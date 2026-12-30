using Application.DTO;
using Domain;

namespace Application.Interfaces
{
    public interface IUserService
    {
        Task AddUserAsync(RegistrationDTO userDTO);
        Task<UserDTO?> UpdateUserAsync(UpdateUserDTO userDTO);
        Task DeleteUserAsync(int userId);
        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task<UserDTO> GetUserByIdAsync(int userId);
        Task<UserDTO?> LoginAsync(LoginDTO login);
    }
}