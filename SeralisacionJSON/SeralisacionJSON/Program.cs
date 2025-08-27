using SeralisacionJSON;
using System.Text.Json;


// convertir un bojeto simple

var estudiante = new Estudiante { Id = 1, Nombre = "Alfredo" };

var opciones = new JsonSerializerOptions 
{ 
    WriteIndented = true //JSON legible 
};

string json = JsonSerializer.Serialize(estudiante, opciones);

Console.WriteLine(json);

//serializar una lista de objetos

var estudiantes = new List<Estudiante>
{
    new Estudiante { Id = 1, Nombre = "Josue" },
    new Estudiante { Id = 2, Nombre = "Ana" },
   
};

string jsonLista = JsonSerializer.Serialize(estudiantes, new JsonSerializerOptions {WriteIndented = true });

Console.WriteLine(jsonLista);

// guardar JSON en un archivo

File.WriteAllText("estudiantes.json", jsonLista);
Console.WriteLine("Archivo Generado.....");

//ignorar propiedades

var usuario = new Usuario { Nombre = "Alfredo", Clave = "12345" };

var jsonUsuario = JsonSerializer.Serialize(usuario);

Console.WriteLine(jsonUsuario);

//personalizar propiedades

var producto = new Producto { Id = 100, Nombre = "Manzana", Precio = 1 };

var jsonProducto = JsonSerializer.Serialize(producto, opciones);

Console.WriteLine(jsonProducto);

//serializar objetos anidados

var pedido = new Pedido
     {
        Id = 1,
       
        Cliente = new Cliente { Nombre = "Alfredo" },
        Productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Mouse", Precio = 15.5m },
            new Producto { Id = 2, Nombre = "Teclado", Precio = 25m }

        }
    };

string jsonPedido = JsonSerializer.Serialize(pedido, opciones);
Console.WriteLine("objetivo anidados");
Console.WriteLine(jsonPedido);