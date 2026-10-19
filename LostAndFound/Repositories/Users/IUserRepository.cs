using LostAndFound.Models;
using LostAndFound.Repositories.Base;

namespace LostAndFound.Repositories.Users
{
    public interface IUserRepository : IRepository<User>
    {
        User? GetUserWithRoles(int id);


    IEnumerable<Role> GetAllRoles();

        void AssignRoles(int userId, List<int>? roleIds);
    }


}
