using Microsoft.AspNetCore.Identity;
using Domain.Entities;

namespace Infrastructure.Identity
{
    public class AppUser : IdentityUser
    {
        public ICollection<Advertisement> Advertisements { get; set; } = new List<Advertisement>();
    }
}