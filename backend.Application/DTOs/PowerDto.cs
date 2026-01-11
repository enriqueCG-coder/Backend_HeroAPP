
namespace backend.Application.DTOs
{
    public class PowerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int HeroId { get; set; }
        public string HeroName { get; set; } = null!;
    }
}
