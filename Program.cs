using CAPACLIENTE;

Console.WriteLine("Hello, World!");


//otro objeto derivado de la misma clase
Cliente cliente2 = new Cliente("Esteban", "Lopez", "Pje 2 de Abril", 45725467, "Masculino", new DateTime(2000, 05, 12), "381555555555");

//otro objeto derivado de la misma clase pero a partir de un DTO
 ClienteDTO clienteDTO = new ClienteDTO
 {
     Nombre = "Maria",
     Apellido = "Gomez",
     Direccion = "Av. San Martin 456",
     NumeroDocumento = 87654321,
     Sexo = "Femenino",
     FechaNacimiento = new DateTime(1995, 8, 15),
     Telefono = "3817777777"
 };

Cliente cliente3= new Cliente(clienteDTO);

ClienteTabla tablaClientes = new ClienteTabla();

tablaClientes.AgregarCliente(cliente2);

tablaClientes.AgregarCliente(cliente3);

