using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace LostAndFound.Repositories.LostItems
{
    public class LostItemRepository : Repository<LostItem>, ILostItemRepository
    {
        public LostItemRepository(AppDbContext context) : base(context)
        {
        }


public IEnumerable<LostItem> GetAllLostItemsWithCategoryAndUser()
        {
            return _dbContext.LostItems
                .Include(l => l.Category)
                .Include(l => l.User)
                .ToList();
        }

        // DETAILS: جلب جميع البيانات اللازمة للتفاصيل
        public LostItem? GetDetailsById(int id)
        {
            return _dbContext.LostItems
                .Include(l => l.Category)
                .Include(l => l.User)
                .Include(l => l.Tags)
                .FirstOrDefault(l => l.Id == id);
        }


        // EDIT و ASSIGN TAGS: جلب البلاغ مع وسومه
        public LostItem? GetWithTagsById(int id)
        {
            return _dbContext.LostItems
                .Include(l => l.Tags)
                .Include(l => l.User)
                .FirstOrDefault(l => l.Id == id);
        }


        // DELETE: جلب البلاغ مع صاحبه
        public LostItem? GetWithUserById(int id)
        {
            return _dbContext.LostItems
                .Include(l => l.User)
                .FirstOrDefault(l => l.Id == id);
        }

        // SEARCH: البحث عن بلاغ في مدينة معينة
        public LostItem? GetByCity(string city)
        {
            return _dbContext.LostItems
                .FirstOrDefault(l => l.City == city);
        }

        // CREATE: إنشاء البلاغ وربطه بالمستخدم والوسوم
        public void CreateWithTags(
            LostItem item,
            List<int>? tagsIds,
            int userId)
        {
            item.UserId = userId;
            item.Tags = new List<Tag>();

            if (tagsIds != null && tagsIds.Count > 0)
            {
                var selectedTags = _dbContext.Tags
                    .Where(t => tagsIds.Contains(t.Id))
                    .ToList();

                foreach (var tag in selectedTags)
                {
                    item.Tags.Add(tag);
                }
            }

            _dbContext.LostItems.Add(item);
            _dbContext.SaveChanges();
        }

        // EDIT: تحديث بيانات البلاغ ووسومه
        public bool UpdateWithTags(
            int id,
            LostItem item,
            List<int>? tagsIds)
        {
            var existingItem = GetWithTagsById(id);

            if (existingItem == null)
            {
                return false;
            }

            existingItem.ItemName = item.ItemName;
            existingItem.Location = item.Location;
            existingItem.City = item.City;
            existingItem.DateReported = item.DateReported;
            existingItem.Description = item.Description;
            existingItem.Status = item.Status;
            existingItem.CategoryId = item.CategoryId;

            // تحديث مسار الصورة عند رفع صورة جديدة، والإبقاء على القديمة إذا لم تُرفع صورة
            if (item.ImageUrl != null)
            {
                existingItem.ImageUrl = item.ImageUrl;
            }

            if (existingItem.Tags == null)
            {
                existingItem.Tags = new List<Tag>();
            }

            existingItem.Tags.Clear();

            if (tagsIds != null && tagsIds.Count > 0)
            {
                var selectedTags = _dbContext.Tags
                    .Where(t => tagsIds.Contains(t.Id))
                    .ToList();

                foreach (var tag in selectedTags)
                {
                    existingItem.Tags.Add(tag);
                }
            }

            _dbContext.SaveChanges();

            return true;
        }

        // DELETE: حذف البلاغ
        public bool DeleteById(int id)
        {
            var item = _dbContext.LostItems
                .FirstOrDefault(l => l.Id == id);

            if (item == null)
            {
                return false;
            }

            _dbContext.LostItems.Remove(item);
            _dbContext.SaveChanges();

            return true;
        }


        // ASSIGN TAGS: استبدال الوسوم المرتبطة بالبلاغ
        public bool AssignTags(int id, List<int>? tagsIds)
        {
            var item = GetWithTagsById(id);

            if (item == null)
            {
                return false;
            }

            if (item.Tags == null)
            {
                item.Tags = new List<Tag>();
            }

            item.Tags.Clear();

            if (tagsIds != null && tagsIds.Count > 0)
            {
                var selectedTags = _dbContext.Tags
                    .Where(t => tagsIds.Contains(t.Id))
                    .ToList();

                foreach (var tag in selectedTags)
                {
                    item.Tags.Add(tag);
                }
            }

            _dbContext.SaveChanges();

            return true;
        }

    }


}
