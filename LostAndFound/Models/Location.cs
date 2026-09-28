using System.ComponentModel.DataAnnotations;

namespace LostAndFound.Models
{
    public class Location
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public ICollection<LostItem>? LostItems { get; set; }
    }
}
