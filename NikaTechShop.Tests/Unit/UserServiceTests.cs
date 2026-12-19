using NikaTechShop.Exceptions;
using NikaTechShop.Models;
using NikaTechShop.Services.Users;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Unit;

public class UserServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose()
    {
        _db.Dispose();
    }

    private UserService CreateService()
    {
        return new UserService(_db.CreateContext());
    }

    [Fact]
    public async Task UpdateRole_OtherUser_ChangesRole()
    {
        var admin = await _db.AddUserAsync("admin@test.local", Roles.Admin);
        var customer = await _db.AddUserAsync("customer@test.local");

        var updated = await CreateService().UpdateRoleAsync(customer.Id, Roles.Admin, admin.Id);

        Assert.Equal(Roles.Admin, updated.Role);
    }

    [Fact]
    public async Task UpdateRole_OwnAccount_ThrowsBadRequestAndKeepsRole()
    {
        var admin = await _db.AddUserAsync("admin@test.local", Roles.Admin);

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().UpdateRoleAsync(admin.Id, Roles.Customer, admin.Id));

        var stored = await CreateService().GetByIdAsync(admin.Id);
        Assert.Equal(Roles.Admin, stored.Role);
    }

    [Fact]
    public async Task UpdateRole_NonExistingUser_ThrowsNotFound()
    {
        var admin = await _db.AddUserAsync("admin@test.local", Roles.Admin);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().UpdateRoleAsync(999, Roles.Admin, admin.Id));
    }
}
