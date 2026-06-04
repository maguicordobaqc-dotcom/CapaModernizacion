using System;
using System.Collections.Generic;
using System.Text;

namespace CAPACLIENTE
{
    public class ClienteDTO
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int NumeroDocumento { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
    }
}
