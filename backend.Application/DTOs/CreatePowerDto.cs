
namespace backend.Application.DTOs
{
    public class CreatePowerDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int HeroId { get; set; }
    }
}
