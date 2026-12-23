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





public class DecaRequest {
    public DateOnly CreatedAt { get; set; }                             // Fecha de creación
    public DateOnly TransportDate { get; set; }                         // Fecha del transporte *
    public DecaCompanyRequest Carrier { get; set; } = new();            // Transportista efectivo
    public DecaCompanyRequest Shipper { get; set; } = new();            // Cargador contractual
    public int? TruckId { get; set; }                                   // Id Camion
    public List<DecaOperationRequest> Deliveries { get; set; } = [];    // listado Reparto
    public List<DecaOperationRequest> Pickups { get; set; } = [];       // listado Recogidas
    public string? Observations { get; set; }           
}

public class DecaCompanyRequest
{
    public string Name { get; set; } = "";
    public string TaxId { get; set; } = "";
    public string? Country { get; set; }
    public string Address { get; set; } = "";
}

public class DecaOperationRequest
{
    public string Country { get; set; } = "";
    public string Address { get; set; } = "";
    public decimal? WeightKg { get; set; }
    public string Material { get; set; } = "";
}


public class DecaId {
    public int Id { get; set; }
}