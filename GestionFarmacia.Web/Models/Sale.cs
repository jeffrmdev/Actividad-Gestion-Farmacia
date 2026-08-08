namespace GestionFarmacia.Web.Models;

// Representa una venta: registro histórico asociado a un cliente y a uno o varios medicamentos.
public class Sale
{
    public int Id { get; set; }

    // Clave foránea hacia el cliente que realiza la compra.
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    // Detalle de la venta: cada ítem asocia un medicamento con una cantidad y su precio al momento de la venta.
    public List<SaleItem> Items { get; set; } = new List<SaleItem>();

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    // Total calculado a partir de los subtotales de cada ítem, no se almacena en la base de datos.
    public decimal TotalPrice => Items.Sum(item => item.Subtotal);

    // Agrega un medicamento a la venta, valida stock disponible y descuenta el inventario del medicamento.
    public void AddItem(Medication medication, int quantity)
    {
        if (medication == null)
            throw new ArgumentNullException(nameof(medication));

        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.");

        if (medication.Stock < quantity)
            throw new ArgumentException($"Stock insuficiente para '{medication.Name}'. Disponible: {medication.Stock}.");

        var existing = Items.FirstOrDefault(i => i.MedicationId == medication.Id);
        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            Items.Add(new SaleItem
            {
                MedicationId = medication.Id,
                Medication = medication,
                Quantity = quantity,
                UnitPrice = medication.Price
            });
        }

        medication.Stock -= quantity;
    }
}
