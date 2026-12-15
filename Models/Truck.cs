namespace decanet.Models;

public class Truck{
    public int Id { get; set; }
    public string? TruckCode { get; set; }
    public string? TrailerCode { get; set; }
    public int UserId { get; set; }

    /* User reference */
    public User User { get; set; } = null!;
}