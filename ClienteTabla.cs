using System;
using System.Collections.Generic;
using System.Text;

namespace CAPACLIENTE
{
    public class ClienteTabla: ICliente
    {
        private List<Cliente> Clientes { get; set; }

        //constructor
        public ClienteTabla()
        {
            Clientes = new List<Cliente>();
        }
        //metodo para agregar cliente a la tabla
        public void AgregarCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException(nameof(cliente), "El cliente no puede ser nulo.");
            Clientes.Add(cliente);
        }

        //metodo para buscar un cliente de la tabla por el numero de documento  
        public Cliente BuscarClientePorDocumento(int numeroDocumento)
        {
            return Clientes.Find(c => c.NumeroDocumento == numeroDocumento);
        }

        //metodo que devuelve todo los elementos que tiene la lista de clientes
        public List<Cliente> ObtenerTodosLosClientes()
        {
            var resultado = Clientes;
            return resultado;

        }

        //metodo para eliminar un cliente de la tabla por el numero de documento
        public bool EliminarClientePorDocumento(int numeroDocumento)
        {
            var cliente = BuscarClientePorDocumento(numeroDocumento);
            if (cliente != null)
            {
                Clientes.Remove(cliente);
                return true;
            }
            return false;
        }

        //metodo para actualizar un cliente de la tabla por el numero de documento
        public bool ActualizarClientePorDocumento(int numeroDocumento, Cliente clienteActualizado)
        {
            var cliente = BuscarClientePorDocumento(numeroDocumento);
            if (cliente != null)
            {
                cliente.Nombre = clienteActualizado.Nombre;
                cliente.Apellido = clienteActualizado.Apellido;
                cliente.Direccion = clienteActualizado.Direccion;
                cliente.Sexo = clienteActualizado.Sexo;
                cliente.FechaNacimiento = clienteActualizado.FechaNacimiento;
                cliente.Telefono = clienteActualizado.Telefono;
                return true;
            }
            return false;
        }
    }
}
