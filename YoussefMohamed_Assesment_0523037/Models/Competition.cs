using System.ComponentModel.DataAnnotations;

namespace YoussefMohamed_Assesment_0523037.Models
{
    public class Competition
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string ?Location { get; set; }
        public DateTime ?Date { get; set; }

        public IEnumerable<Team> ?Teams { get; set; }
    }
}
