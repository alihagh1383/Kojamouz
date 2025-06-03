namespace Mono.Institute.DTO
{
    public class ProfessorGet
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Name { get; set; }
        public string Family { get; set; } = null!;
        public string? NationalCodes { get; set; }
    }
}
