using NikaTechShop.DTO.Users;

namespace NikaTechShop.Services.Users
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserResponse>> GetAllAsync();

        Task<UserResponse> GetByIdAsync(int id);

        Task<UserResponse> UpdateRoleAsync(int id, string role, int currentUserId);
    }
}
