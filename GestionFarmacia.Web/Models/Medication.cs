namespace GestionFarmacia.Web.Models
{
    public class Medication
    {
        
        private string _name = string.Empty;
        private string _description = string.Empty;

        private decimal _price = 0.0m;
        private int _stock = 0;

        
        public int Id { get; set; }
        public required string Name {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");

                _name = value;
            }
        }
        public required string Description {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La descripción no puede estar vacía.");
                    
                _description = value;
            }
        }
        public decimal Price { 
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El precio no puede ser negativo.");
                    
                _price = value;
            }
        }
        public int Stock {
            get => _stock;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El stock no puede ser negativo.");

                _stock = value;
            }
        }

        // Relación 1 a N: un medicamento puede aparecer en muchos ítems de venta.
        public List<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}