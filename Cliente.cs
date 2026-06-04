using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CAPACLIENTE
{
    public class Cliente
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int NumeroDocumento { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }

               
        // Constructor 
        public Cliente(string nombre, string apellido, string direccion, int nrodocumento, string sexo, DateTime fechanacimiento, string telefono )
        {
            string sexoNormalized = ValidarCliente(nombre, apellido, direccion, nrodocumento, sexo, fechanacimiento, telefono);

            // Asignaciones
            Nombre = nombre.Trim();
            Apellido = apellido.Trim();
            Direccion = direccion.Trim();
            NumeroDocumento = nrodocumento;
            Sexo = sexoNormalized;
            FechaNacimiento = fechanacimiento.Date;
            Telefono = telefono.Trim();
        }

       

        // Constructor con DTO
        public Cliente(ClienteDTO clienteDTO)
        {
            string sexoNormalized = ValidarCliente(clienteDTO.Nombre, clienteDTO.Apellido, clienteDTO.Direccion, clienteDTO.NumeroDocumento, clienteDTO.Sexo, clienteDTO.FechaNacimiento, clienteDTO.Telefono);

            Nombre = clienteDTO.Nombre;
            Apellido = clienteDTO.Apellido;
            Direccion = clienteDTO.Direccion;
            NumeroDocumento = clienteDTO.NumeroDocumento;
            Sexo= clienteDTO.Sexo;
            FechaNacimiento = clienteDTO.FechaNacimiento;
            Telefono = clienteDTO.Telefono;
        }
        private static string ValidarCliente(string nombre, string apellido, string direccion, int nrodocumento, string sexo, DateTime fechanacimiento, string telefono)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
            if (nombre.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.", nameof(nombre));

            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido no puede estar vacío.", nameof(apellido));
            if (apellido.Length > 100)
                throw new ArgumentException("El apellido no puede superar los 100 caracteres.", nameof(apellido));

            if (string.IsNullOrWhiteSpace(direccion))
                throw new ArgumentException("La dirección no puede estar vacía.", nameof(direccion));
            if (direccion.Length > 200)
                throw new ArgumentException("La dirección no puede superar los 200 caracteres.", nameof(direccion));

            if (nrodocumento <= 0)
                throw new ArgumentException("El número de documento debe ser mayor que cero.", nameof(nrodocumento));
            var nroDocDigits = nrodocumento.ToString().Length;
            if (nroDocDigits < 5 || nroDocDigits > 10)
                throw new ArgumentException("El número de documento debe tener entre 5 y 10 dígitos.", nameof(nrodocumento));

            if (string.IsNullOrWhiteSpace(sexo))
                throw new ArgumentException("El sexo no puede estar vacío.", nameof(sexo));
            var sexoNormalized = sexo.Trim().ToUpperInvariant();
            if (sexoNormalized == "MASCULINO") sexoNormalized = "M";
            else if (sexoNormalized == "FEMENINO") sexoNormalized = "F";
            else if (sexoNormalized == "OTRO") sexoNormalized = "O";

            if (sexoNormalized != "M" && sexoNormalized != "F" && sexoNormalized != "O")
                throw new ArgumentException("El sexo debe ser 'M', 'F' o 'O' (o sus equivalentes Masulino/Femenino/Otro).", nameof(sexo));

            if (fechanacimiento > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento no puede ser en el futuro.", nameof(fechanacimiento));
            var edad = DateTime.Today.Year - fechanacimiento.Year;
            if (fechanacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            if (edad < 0 || edad > 120)
                throw new ArgumentException("Fecha de nacimiento inválida (edad fuera de rango 0-120).", nameof(fechanacimiento));

            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono no puede estar vacío.", nameof(telefono));
            // Permitir dígitos, espacios, guiones, paréntesis y prefijo +, longitud 7-20
            var telefonoPattern = new Regex(@"^\+?[0-9\-\s\(\)]{7,20}$");
            if (!telefonoPattern.IsMatch(telefono))
                throw new ArgumentException("Formato de teléfono inválido.", nameof(telefono));
            return sexoNormalized;
        }
    }

}
