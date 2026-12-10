using Microsoft.AspNetCore.Identity;

namespace SaresErp.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public Guid? CompanyId { get; set; }
    public bool IsCompanyOwner { get; set; }
}

