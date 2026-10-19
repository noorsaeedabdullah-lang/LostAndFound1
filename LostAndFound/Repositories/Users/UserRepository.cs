using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace LostAndFound.Repositories.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext db) : base(db)
        {
        }


    public User? GetUserWithRoles(int id)
        {
            return _dbContext.Users
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Id == id);
        }

        public IEnumerable<Role> GetAllRoles()
        {
            return _dbContext.Roles.ToList();
        }

        public void AssignRoles(int userId, List<int>? roleIds)
        {
            var user = _dbContext.Users
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return;
            }

            user.Roles ??= new List<Role>();

            user.Roles.Clear();

            if (roleIds != null && roleIds.Any())
            {
                var selectedRoles = _dbContext.Roles
                    .Where(r => roleIds.Contains(r.Id))
                    .ToList();

                foreach (var role in selectedRoles)
                {
                    user.Roles.Add(role);
                }
            }

            _dbContext.SaveChanges();
        }
    }


}
