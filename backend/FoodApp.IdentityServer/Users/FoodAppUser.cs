using System;
using Microsoft.AspNetCore.Identity;

namespace FoodApp.IdentityServer.Users;

public class FoodAppUser : IdentityUser
{
    public string? UserRoleType { get; set; }
}
