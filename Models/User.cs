using System.ComponentModel.DataAnnotations;
namespace decanet.Models;

public class User
{
    public int Id { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    public string? Token { get; set; }
    public DateTime? TokenExpiresAt { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public int LoginNumber { get; set; } = 0;

    /* Company data */
    public string? CompanyName { get; set; }
    public string? Country { get; set; }
    public string? TaxId { get; set; }
    public string? Address { get; set; }

     /* Trucks relation */
    public ICollection<Truck> Trucks { get; set; } = new List<Truck>();
}

/*
dotnet ef migrations add CreateUsers
dotnet ef database update
*/

