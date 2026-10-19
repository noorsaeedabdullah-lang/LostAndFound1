
using LostAndFound.Models;
using LostAndFound.Repositories.Base;

namespace LostAndFound.Repositories.LostItems
{
    public interface ILostItemRepository : IRepository<LostItem>
    {
        IEnumerable<LostItem> GetAllLostItemsWithCategoryAndUser();

        LostItem? GetDetailsById(int id);

        LostItem? GetWithTagsById(int id);

        LostItem? GetWithUserById(int id);

        LostItem? GetByCity(string city);

        void CreateWithTags(LostItem item, List<int>? tagsIds, int userId);

        bool UpdateWithTags(int id, LostItem item, List<int>? tagsIds);

        bool DeleteById(int id);

        bool AssignTags(int id, List<int>? tagsIds);

    }
}
