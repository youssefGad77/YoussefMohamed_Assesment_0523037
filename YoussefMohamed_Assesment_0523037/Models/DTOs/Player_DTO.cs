using System.ComponentModel.DataAnnotations;

namespace YoussefMohamed_Assesment_0523037.Models.DTOs
{
    public class Player_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        public string? Position { get; set; }
        public int? Age { get; set; }

        public int TeamID { get; set; }
    }
    public class Player_DTO_GetY
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        public string? Position { get; set; }
        public int? Age { get; set; }
    }

    public class Player_DTO_Update
    {
        public string? Position { get; set; }

    }
}
