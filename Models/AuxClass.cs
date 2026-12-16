namespace decanet.Models;

public class LoginRequest{
    public string Email { get; set; } = "";
    public string Locate { get; set; } = "";
}


public class JWTRequest{
    public string Token { get; set; } = "";
    public string Email { get; set; } = "";
    public string UserId { get; set; } = "";
}


public class SaveCompanyRequest{
    public string CompanyName { get; set; } = "";
    public string Country { get; set; } = "";
    public string TaxId { get; set; } = "";
    public string Address { get; set; } = "";
    public string Email { get; set; } = "";
    public string Id {get; set; } = "";
}

public class TruckRequest {
    public int? Id { get; set; }
    public string? Truck { get; set; }
    public string? Trailer { get; set; }
}

