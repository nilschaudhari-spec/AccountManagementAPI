using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.Business.Features.Users.Models
{
    public class User
    {
        public int Id { get; set; }
        [Sensitive] public string Name { get; set; } = string.Empty;
        [Sensitive] public string Email { get; set; } = string.Empty;
        [Sensitive] public int Age { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
