using System.ComponentModel.DataAnnotations;

namespace backend.Domain.Entities
{
    public class Power
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int HeroId { get; set; }
        public Hero Hero { get; set; } = null!;
    }

}
