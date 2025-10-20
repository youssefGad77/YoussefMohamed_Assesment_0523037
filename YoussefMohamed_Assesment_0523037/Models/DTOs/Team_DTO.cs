using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace YoussefMohamed_Assesment_0523037.Models.DTOs
{
    [Index(nameof(Name), IsUnique = true)]

    public class Team_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? City { get; set; }

        public int CoachID { get; set; }
        public IEnumerable<Player_DTO_Get>? Players { get; set; }

        public IEnumerable<Comptetion_DTO_Get>? Competitions { get; set; }
    }
    [Index(nameof(Name), IsUnique = true)]
    public class Team_DTO_Post
    {
        
        [Required]
        public string Name { get; set; }
        public string? City { get; set; }

        public int CoachID { get; set; }
        
    }
}
