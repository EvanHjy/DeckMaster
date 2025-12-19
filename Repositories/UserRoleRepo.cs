using DeckMaster.Data;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Repositories
{
    public class UserRoleRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly UserRepo _userRepo;
        private readonly RoleRepo _roleRepo;
        private readonly UserManager<IdentityUser> _userManager;
        public UserRoleRepo(ApplicationDbContext context,UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<bool> CreateUserRole(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }
            var addRoleToUser = await _userManager.AddToRoleAsync(user, roleName);
            return addRoleToUser.Succeeded;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<bool> DeleteUserRole(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }
            var deleteUserRole = await _userManager.RemoveFromRoleAsync(user,roleName);
            return deleteUserRole.Succeeded;
        }

        public async Task<IEnumerable<UserRoleVM>> UserRoles(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Enumerable.Empty<UserRoleVM>();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) 
            {
                return Enumerable.Empty<UserRoleVM>();
            }
            var role = await _userManager.GetRolesAsync(user);

            return role.Select(roleName => new UserRoleVM
            {
                RoleName = roleName,
            }).ToList();
            
        }

        public async Task<bool> IsAnyUserAssigned(string roleName)
        {
            var allUsers = _userManager.Users.ToList();
            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains(roleName))
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> CurrentUserRoles(string email,string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Contains(roleName))
            {
                return true;
            }
            return false;
        }

    }
}
