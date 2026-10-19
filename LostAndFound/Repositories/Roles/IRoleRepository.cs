
using LostAndFound.Models;
using LostAndFound.Repositories.Base;

namespace LostAndFound.Repositories.Roles
{
    public interface IRoleRepository : IRepository<Role>
    {
        Role? GetRoleWithPermissions(int id);

        IEnumerable<Permission> GetAllPermissions();

        void AssignPermissions(int roleId, List<int>? permissionIds);
    }
}

