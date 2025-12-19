using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Versioning;

namespace DeckMaster.Controllers
{
    //[Authorize(Roles = "Admin,Manager")]
    public class UserRoleController : Controller
    {
        private readonly RoleRepo _roleRepo;
        private readonly UserRepo _userRepo;
        private readonly UserRoleRepo _userRole;

        public UserRoleController(RoleRepo roleRepo, UserRepo userRepo, UserRoleRepo userRole)
        {
            _roleRepo = roleRepo;
            _userRepo = userRepo;
            _userRole = userRole;
        }

        public async Task<IActionResult> Details(string email)
        {
            ViewBag.Email = email;
            if (email == null) 
            {
                return View();
            }

            var details = await _userRole.UserRoles(email);

            return View(details);
        }

        public IActionResult CreateRole(string roleName)
        {
            if(roleName == null)
            {
                return View();
            }
            var isExist = _roleRepo.GetRoleByName(roleName);
            if (isExist == null)
            {
                var createRole = _roleRepo.CreateRole(roleName);
                return View(createRole);
            }
            return View();
        }

        public IActionResult DeleteRole()
        {
            var roles = _roleRepo.GetRoles().ToList();
            ViewBag.Roles = new SelectList(roles, "roleName", "roleName");
            return View(roles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(RoleVM roleVM)
        {
            bool isExist = await _userRole.IsAnyUserAssigned(roleVM.roleName);
            if (isExist)
            {
                ViewBag.Message = "Can not delete role, because it assigned to user";
                ViewBag.Roles = new SelectList(_roleRepo.GetRoles());
                return View();
            }
            
            var getAllRoles = _roleRepo.GetRoles();
            ViewBag.Roles = new SelectList(getAllRoles);

            _roleRepo.DeleteRole(roleVM.roleName); 
            roleVM.roleName = null;

            return RedirectToAction("DeleteRole");
        }

        public IActionResult CreateUserRole()
        {
            var getAllRoles = _roleRepo.GetRoles().ToList();
            var getAllUsers = _userRepo.GetUsers().ToList();

            ViewBag.Emails = new SelectList(getAllUsers,"Email","Email");
            ViewBag.Roles = new SelectList(getAllRoles,"roleName","roleName");

            var vm = new UserRoleVM();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserRole(UserRoleVM userRoleVM)
        {
            var getAllRoles = _roleRepo.GetRoles().ToList();
            var getAllUsers = _userRepo.GetUsers().ToList();

            bool isExis = await _userRole.CurrentUserRoles(userRoleVM.Email, userRoleVM.RoleName);
            if (isExis)
            {
                ViewBag.Message = "Role already signed to user";
                ViewBag.Emails = new SelectList(getAllUsers, "Email", "Email");
                ViewBag.Roles = new SelectList(getAllRoles, "roleName", "roleName");
                return View(userRoleVM);
            }

            var createUserRole = await _userRole.CreateUserRole(userRoleVM.Email, userRoleVM.RoleName);

            ViewBag.Emails = new SelectList(getAllUsers, "Email", "Email");
            ViewBag.Roles = new SelectList(getAllRoles, "roleName", "roleName");
            return RedirectToAction("CreateUserRole");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUserRole(string email,string roleName)
        {
            var deleteUserRole = await _userRole.DeleteUserRole(email,roleName);

            return RedirectToAction("Details", new {email = email});
        }
    }
}
