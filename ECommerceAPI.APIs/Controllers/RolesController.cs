using ECommerceAPI.BLL;
using ECommerceAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        /*------------------------------------------------------------------*/
        private readonly IAppRoleManager _roleManager;
        /*------------------------------------------------------------------*/
        public RolesController(IAppRoleManager roleManager)
        {
            _roleManager = roleManager;
        }
        /*------------------------------------------------------------------*/
        // No [Authorize] here intentionally so you can seed roles on first run.
        // Once roles are seeded, you can add [Authorize(Policy = "AdminOnly")].
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<GeneralResult>> CreateRole([FromBody] string roleName)
        {
            var result = await _roleManager.CreateRoleAsync(roleName);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        /*------------------------------------------------------------------*/
    }
}
