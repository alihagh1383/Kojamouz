using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Mono
{
    public static class Global
    {
        public static String Files = "Files";
        public static String AuthFiles = Path.Combine(Global.Files, "Auth");
        public static String InstituteFiles = Path.Combine(Global.Files, "Institute");
        public static EmailAddressAttribute EmailAddressAttribute = new EmailAddressAttribute();
        public static PhoneAttribute PhoneAttribute = new PhoneAttribute();
        public const string JWTIdClaimType = ClaimTypes.NameIdentifier;
        public const string InstituteRoule = "Institute";
        public static Guid AdminGuid = new Guid("01973b56-3996-7f61-b37e-4e8ca0ebd76f"); 
    }
}
