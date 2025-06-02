
namespace Mono.Data.Institute
{
    public class ProfessorModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid InstituteId { get; set; }
        public string? Name { get; set; }
        public string Family { get; set; } = null!;
        public string? NationalCodes { get; set; }
    }
}
