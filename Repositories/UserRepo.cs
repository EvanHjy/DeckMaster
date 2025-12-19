using DeckMaster.Data;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Repositories
{
    public class UserRepo
    {
        private readonly ApplicationDbContext _context;
        public UserRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<UserVM> GetUsers()
        {
            return _context.Users.Select(u => new UserVM
            {
                Email = u.Email,
            }).ToList();
        }

        public UserVM? GetUserByEmail(string email)
        {
            return _context.Users.Where(u => u.Email == email)
                .Select(u => new UserVM
                {
                    Email = u.Email,
                })
                .FirstOrDefault();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public void DeleteUser(string email)
        {
            //Map the data to the Database and then delete
            var user = _context.Users.FirstOrDefault(u=>u.Email == email);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
