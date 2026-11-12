using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LostAndFound.Models
{
    public class LostItem
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Item name cannot be longer than 100 characters")]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        [StringLength(200, ErrorMessage = "Location cannot be longer than 200 characters")]
        public string Location { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "City cannot be longer than 100 characters")]
        public string City { get; set; } = string.Empty;

        [Required]
        public DateTime DateReported { get; set; }

        public string? Description { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Status cannot be longer than 50 characters")]
        public string Status { get; set; } = string.Empty;
        // Foreign Key
        public int? CategoryId { get; set; }
        //Navigation Property
        public Category? Category { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }


        public ICollection<Tag>? Tags { get; set; }

        //هنا اضافة لصورة الغرض المفقود 

    
        public string? ImageUrl { get; set; }

      





    }

}
