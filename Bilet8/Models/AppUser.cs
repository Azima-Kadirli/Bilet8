using Microsoft.AspNetCore.Identity;

namespace Bilet8.Models;

public class AppUser:IdentityUser
{
    public string FullName { get; set; }
}