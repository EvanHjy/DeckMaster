using DeckMaster.Data;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Repositories
{
    public class RoleRepo
    {
        private readonly ApplicationDbContext _context;
        public RoleRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<RoleVM> GetRoles()
        {
            return _context.Roles.Select(r => new RoleVM
            {
                roleName = r.Name,
            }).ToList();
        }

        public RoleVM? GetRoleByName(string roleName)
        {
            return _context.Roles.Where(r => r.Name == roleName)
                                 .Select(r => new RoleVM
                                 {
                                     roleName = r.Name,
                                 })
                                 .FirstOrDefault();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public RoleVM? DeleteRole(string roleName)
        {
            var role = _context.Roles.Where(r => r.Name == roleName).FirstOrDefault();
            if (role == null)
            {
                return new RoleVM();
            }
            _context.Roles.Remove(role);
            _context.SaveChanges();

            return new RoleVM
            {
                roleName = role.Name
            };
        }

        public RoleVM? CreateRole(string roleName)
        {
            if(roleName == null)
            {
                Console.WriteLine("Role name colund not be empty.");
                //Prevent crash.
                return new RoleVM();
            }

            //Check the role name is exists or not
            var isExists = GetRoleByName(roleName);
            if (isExists != null) 
            {
                return isExists;
            }

            //Map input role name to database directly
            var newRole = new IdentityRole
            {
                Name = roleName,
            };

            //Add and Save to database.
            _context.Roles.Add(newRole);
            _context.SaveChanges();

            //Map the new role name and Id to User Interface
            return new RoleVM
            {
                roleName = newRole.Name
            };
        }
    }
}
