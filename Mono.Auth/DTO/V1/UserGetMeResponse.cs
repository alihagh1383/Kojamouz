namespace Mono.Auth.DTO.V1
{
    public class UserGetMeResponse
    {
        public string Username { get; set; } = null!;
        public string? Phone { get; set; }
        public bool PhoneIsConfirmed { get; set; } = false;
        public List<string> Roles { get; set; } = [];
        public string? ProfilePicture { get; set; }
    }
}
