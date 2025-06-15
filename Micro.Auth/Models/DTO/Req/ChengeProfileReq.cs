using Common.Type.Db;

namespace Micro.Auth.Models.DTO.Req
{
    public class ChengeProfileReq
    {
        public Username? Username { get; set; }
        public Phone? Phone { get; set; }
        public Email? Email { get; set; }
    }
}
