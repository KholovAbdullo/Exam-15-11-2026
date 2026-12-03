using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Models;

public class Users:IdentityUser
{
    
    public string FullName { get; set; }=string.Empty;
}
