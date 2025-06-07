using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace Micro.Share
{
    public static class Global
    {
        public static String Files = "Files";
        public static String AuthFiles = Path.Combine(Global.Files, "Auth");
        public static String InstituteFiles = Path.Combine(Global.Files, "Institute");

        public static EmailAddressAttribute EmailAddressAttribute = new();
        public static PhoneAttribute PhoneAttribute = new();

        public const String JWTIdClaimType = ClaimTypes.NameIdentifier;

        public const String InstituteRoule = "Institute";

        public static Guid AdminGuid = new Guid("01973b56-3996-7f61-b37e-4e8ca0ebd76f");

        public const short OtpLen = 6;

        public static DateTime NowTime => DateTime.UtcNow;
    }

}
