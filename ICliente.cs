using System;
using System.Collections.Generic;
using System.Text;

namespace CAPACLIENTE
{
    public interface ICliente
    {
        //Firma del método para agregar un cliente a la tabla
        void AgregarCliente(Cliente cliente);

        Cliente BuscarClientePorDocumento(int numeroDocumento);

        List<Cliente> ObtenerTodosLosClientes();

        bool EliminarClientePorDocumento(int numeroDocumento);

        bool ActualizarClientePorDocumento(int numeroDocumento, Cliente clienteActualizado);

    }
    }
}
