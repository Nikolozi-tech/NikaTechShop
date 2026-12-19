using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Users;
using NikaTechShop.Exceptions;

namespace NikaTechShop.Services.Users
{
    public class UserService : IUserService
    {
        private readonly NikaTechShopDbContext _context;

        public UserService(NikaTechShopDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<UserResponse>> GetAllAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<UserResponse> GetByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync()
                ?? throw new NotFoundException($"User with ID {id} was not found.");
        }

        public async Task<UserResponse> UpdateRoleAsync(int id, string role, int currentUserId)
        {
            // Stops an Admin from demoting themselves and leaving the shop without any Admin.
            if (id == currentUserId)
            {
                throw new BadRequestException("You cannot change your own role.");
            }

            var user = await _context.Users.FindAsync(id)
                ?? throw new NotFoundException($"User with ID {id} was not found.");

            user.Role = role;
            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }
    }
}
