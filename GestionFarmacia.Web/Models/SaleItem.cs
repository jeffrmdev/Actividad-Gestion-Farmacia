namespace GestionFarmacia.Web.Models;

// Representa una línea de detalle dentro de una venta (un medicamento y su cantidad).
public class SaleItem
{
    private int _quantity;
    private decimal _unitPrice;

    public int Id { get; set; }

    // Clave foránea hacia la venta a la que pertenece este ítem.
    public int SaleId { get; set; }
    public Sale? Sale { get; set; }

    // Clave foránea hacia el medicamento vendido.
    public int MedicationId { get; set; }
    public Medication? Medication { get; set; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.");

            _quantity = value;
        }
    }

    // Precio unitario al momento de la venta: se copia del catálogo de medicamentos al crear el ítem.
    // Si el precio del catálogo cambia después, este valor se mantiene igual porque es un registro histórico.
    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            if (value < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo.");

            _unitPrice = value;
        }
    }

    public decimal Subtotal => Quantity * UnitPrice;
}
