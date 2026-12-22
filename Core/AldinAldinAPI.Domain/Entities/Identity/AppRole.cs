using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Domain.Entities.Identity;

public class AppRole : IdentityRole<Guid>
{
    public AppRole() => Id = Guid.NewGuid();
    public AppRole(string roleName) : this() => Name = roleName;
}
