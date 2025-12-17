using Admin.Dashboard.Models.Roles;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Dashboard.Controllers
{
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RolesController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        public async Task<IActionResult> Create(CreateRoleViewModel model)
        {
            if (ModelState.IsValid) 
            {
                var roleExists = await _roleManager.RoleExistsAsync(model.Name);

                if (!roleExists) 
                { 
                    await _roleManager.CreateAsync(new IdentityRole(model.Name));
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("Name", "Role Already Exists!");
            }
            return View(nameof(Index), await _roleManager.Roles.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            if (role is null)
            {
                ModelState.AddModelError("Id", "No Role With This Id Exists!");
                return RedirectToAction(nameof(Index));
            }
            UpdateRoleViewModel model = new UpdateRoleViewModel
            {
                Id = id,
                Name = role.Name!
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var roleNameExists = await _roleManager.RoleExistsAsync(model.Name);


                if (!roleNameExists)
                {
                    var role = await _roleManager.FindByIdAsync(model.Id);

                    if (role is not null)
                    {
                        role.Name = model.Name;
                        await _roleManager.UpdateAsync(role);
                    }
                }
                else
                {
                    ModelState.AddModelError("Name", "Role Already Exists!");
                    return View(model);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            var roleExists = await _roleManager.FindByIdAsync(id);

            if(roleExists is not null)
                await _roleManager.DeleteAsync(roleExists);

            return RedirectToAction(nameof(Index));
        }
    }
}
