using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.API.Features.Users
{
    public class CreateUserRequest
    {
        [Sensitive] public string Name { get; set; } = string.Empty;
        [Sensitive] public string Email { get; set; } = string.Empty;
        [Sensitive] public int Age { get; set; }
    }
}
