using LogApp.Api.Models.Base;

namespace LogApp.Api.Models.Identity
{
    public class User : AuditableEntity
    {
        public int Id { get; set; }


        public required string Username { get; set; }

        public required string PasswordHash { get; set; }

        public int RoleId { get; set; }
        public required Role Role { get; set; }

    }
}
