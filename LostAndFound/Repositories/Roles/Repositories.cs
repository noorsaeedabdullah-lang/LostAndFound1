
using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace LostAndFound.Repositories.Roles
{
    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        public RoleRepository(AppDbContext db) : base(db)
        {
        }

        public Role? GetRoleWithPermissions(int id)
        {
            return _dbContext.Roles
                .Include(r => r.Permissions)
                .FirstOrDefault(r => r.Id == id);
        }

        public IEnumerable<Permission> GetAllPermissions()
        {
            return _dbContext.Permissions.ToList();
        }

        public void AssignPermissions(int roleId, List<int>? permissionIds)
        {
            var role = _dbContext.Roles
                .Include(r => r.Permissions)
                .FirstOrDefault(r => r.Id == roleId);

            if (role == null)
            {
                return;
            }

            role.Permissions ??= new List<Permission>();
            role.Permissions.Clear();

            if (permissionIds != null && permissionIds.Any())
            {
                var selectedPermissions = _dbContext.Permissions
                    .Where(p => permissionIds.Contains(p.Id))
                    .ToList();

                foreach (var permission in selectedPermissions)
                {
                    role.Permissions.Add(permission);
                }
            }

            _dbContext.SaveChanges();
        }
    }
}

