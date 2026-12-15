namespace decanet.Models;

public class Truck{
    public int Id { get; set; }
    public string? TruckNumber { get; set; }
    public string? TrailerNumber { get; set; }
    public int UserId { get; set; }

    /* User reference */
    public User User { get; set; } = null!;
}