using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace YoussefMohamed_Assesment_0523037.Models
{
    [Index(nameof(Name),IsUnique =true)]
    public class Team
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string ?City {  get; set; }

        public int CoachID { get; set; }
        [ForeignKey("CoachID")]
        public Coach ? Coach {  get; set; }

        public IEnumerable<Player> ?Players { get; set; }

        public IEnumerable<Competition> ?Competitions { get; set; }
    }
}
