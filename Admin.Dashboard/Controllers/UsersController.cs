using Admin.Dashboard.Models.Roles;
using Admin.Dashboard.Models.Users;
using E_Commerce.Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Dashboard.Controllers
{
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManger;

        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManger = roleManager;
        }
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.Select( user => new UserViewModel
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Username = user.UserName,
                Roles = _userManager.GetRolesAsync(user).Result
            }).ToListAsync();

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var roles = await _roleManger.Roles.ToListAsync();

            var userModel = new UserRoleViewModel
            {
                UserId = id,
                Username = user!.UserName!,
                Roles = roles.Select(role => new UpdateRoleViewModel
                {
                    Id = role.Id,
                    Name = role!.Name!,
                    IsSelected = _userManager.IsInRoleAsync(user, role!.Name!).Result
                }).ToList()
            };

            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            var rolesForUser = await _userManager.GetRolesAsync(user);

            foreach(var role in model.Roles)
            {
                if (rolesForUser.Any(r => r == role.Name) && !role.IsSelected)
                    await _userManager.RemoveFromRoleAsync(user, role.Name);

                if (!rolesForUser.Any(r => r == role.Name) && role.IsSelected)
                    await _userManager.AddToRoleAsync(user, role.Name);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
