namespace GestionFarmacia.Web.Models.Dtos;

// DTO de entrada para crear una venta: el cliente y la lista de medicamentos con su cantidad.
public class CreateSaleDto
{
    public int CustomerId { get; set; }
    public List<SaleItemRequestDto> Items { get; set; } = new List<SaleItemRequestDto>();
}

// DTO de entrada para actualizar una venta: solo se permite reasignar el cliente y la fecha.
// Los ítems de una venta no se editan porque representan un registro histórico.
public class UpdateSaleDto
{
    public int CustomerId { get; set; }
    public DateTime SaleDate { get; set; }
}

public class SaleItemRequestDto
{
    public int MedicationId { get; set; }
    public int Quantity { get; set; }
}
