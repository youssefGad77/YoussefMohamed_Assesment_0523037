using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YoussefMohamed_Assesment_0523037.Models
{
    public class Player
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        public string ?Position { get; set; }
        public int ?Age { get; set; }

        public int TeamID { get; set; }
        [ForeignKey("TeamID")]
        public Team? Team {  get; set; }
    }
}
