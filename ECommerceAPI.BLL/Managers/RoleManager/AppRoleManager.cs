using ECommerceAPI.Common;
using ECommerceAPI.DAL;
using Microsoft.AspNetCore.Identity;

namespace ECommerceAPI.BLL
{
    public interface IAppRoleManager
    {
        Task<GeneralResult> CreateRoleAsync(string roleName);
    }

    public class AppRoleManager : IAppRoleManager
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public AppRoleManager(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<GeneralResult> CreateRoleAsync(string roleName)
        {
            if (await _roleManager.RoleExistsAsync(roleName))
                return GeneralResult.Fail($"Role '{roleName}' already exists.");

            var result = await _roleManager.CreateAsync(new ApplicationRole { Name = roleName });
            if (!result.Succeeded)
                return GeneralResult.Fail(string.Join(", ", result.Errors.Select(e => e.Description)));

            return GeneralResult.SuccessResult($"Role '{roleName}' created.");
        }
    }
}
