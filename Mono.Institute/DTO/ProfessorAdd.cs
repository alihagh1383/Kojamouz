namespace Mono.Institute.DTO
{
    public class ProfessorAdd
    {
        public Guid UserId { get; set; }
        public string? Name { get; set; }
        public string Family { get; set; } = null!;
        public string? NationalCodes { get; set; }
    }
}
