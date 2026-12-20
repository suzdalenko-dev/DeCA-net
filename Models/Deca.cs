
namespace decanet.Models;
public class Deca {
    public int Id { get; set; }
    
    public int UserId { get; set; }

    public int? DecaNum { get; set; }                                       // numero deca
    
    public DateOnly? CreatedAt { get; set; }                                // Fecha de creación
    public DateOnly? TransportDate { get; set; }                            // Fecha de transporte

    public string? Carrier { get; set; }                                    // Transportista efectivo
    public string? Shipper { get; set; }                                    // Cargador contractual
    
    public int? TruckId { get; set; }                                       // Id del camion
    public string? TruckData { get; set; }                                  // datos de matriculas
    
    public string? Deliveries { get; set; }                                 // listado Reparto
    public string? Pickups { get; set; }                                    // listado Recogidas

    public string Observations { get; set; } = "";
    
    public string? DecaUrl { get; set; }
    public string? DecaQr { get; set; }
}