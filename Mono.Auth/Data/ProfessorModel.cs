namespace Mono.Auth.Data
{
    public class ProfessorModel
    {
        public Guid Id { get; set; }
        virtual public UserModel User { get; set; } = null!;
        public Guid UserId { get; set; }
        public Guid InstituteId { get; set; }
        public string? Name { get; set; }
        public string Family { get; set; } = null!;
        public string? NationalCodes { get; set; }
    }
}
