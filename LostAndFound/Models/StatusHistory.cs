using System.ComponentModel.DataAnnotations;

namespace LostAndFound.Models
{
    public class StatusHistory
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(150)]
        public string StatusName { get; set; } = string.Empty;
        [Required]
        public DateTime StatusDate { get; set; }

        public ICollection<LostItem>? LostItems { get; set; }
    }
}
