using System.ComponentModel.DataAnnotations;

namespace backend.Domain.Entities
{
    public class Hero
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;

        public string? Alias { get; set; }

        public ICollection<Power> Powers { get; set; } = new List<Power>();
    }

}
