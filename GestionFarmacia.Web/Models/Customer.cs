namespace GestionFarmacia.Web.Models;

using System.Text.RegularExpressions;


public class Customer
{
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _identificationNumber = string.Empty;

    public int Id { get; set; }
    public required string Name
    {
        get => _name;
        set
        {
            var value_trimmed = value.Trim();
            if (string.IsNullOrWhiteSpace(value_trimmed))
                throw new ArgumentException("El nombre no puede estar vacío.");

            if (value_trimmed.Length > 100)
                throw new ArgumentException("El nombre no puede tener más de 100 caracteres.");
            
            if (value_trimmed.Length < 2)
                throw new ArgumentException("El nombre debe tener al menos 2 caracteres.");

            if (!Regex.IsMatch(value_trimmed, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ.,&\-'()/\s]+$"))
                throw new ArgumentException("El nombre contiene caracteres no permitidos.");
            
            _name = value_trimmed;
        }
    }
    public required string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El correo electrónico no puede estar vacío.");

            if(!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("El correo electrónico no tiene un formato válido.");
            
            _email = value.Trim();
        }
    }
    public required string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El número de teléfono no puede estar vacío.");

            if (!Regex.IsMatch(value.Trim(), @"^\d+$"))
                throw new ArgumentException("El número de teléfono solo debe contener dígitos.");

            _phoneNumber = value;
        }
    }
    public required string IdentificationNumber
    {
        get => _identificationNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El número de identificación es obligatorio");

            if (!Regex.IsMatch(value, @"^\d+$"))
                throw new ArgumentException("El número de identificación solo debe contener dígitos");

            if (value.Length != 10 && value.Length != 13)
                throw new ArgumentException("El número de identificación debe cumplir el formato indicado: cédula 10 dígitos, RUC 13 dígitos.");
           
            _identificationNumber = value;
        }
    }

    // Relación 1 a N: un cliente puede tener muchas ventas asociadas.
    public List<Sale> Sales { get; set; } = new List<Sale>();
}
