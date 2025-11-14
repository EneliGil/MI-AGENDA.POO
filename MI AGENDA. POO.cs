using System;
using System.Collections.Generic;
using System.Linq;

namespace MI_AGENDA._POO
{
    
    //  Clase contacto
    
    public class Contact
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Email { get; set; } = "";
        public string Direccion { get; set; } = "";
    }
    //  Clase agenda
    public class Agenda
    {
        private List<Contact> contactos = new();

        public void AgregarContacto()
        {
            Console.WriteLine("\nVamos a guardar a ese contacte especial >_<");

            var contacto = new Contact
            {
                Id = contactos.Count + 1
            };

            Console.Write("Digite el Nombre: ");
            contacto.Nombre = Console.ReadLine() ?? "";

            Console.Write("Digite el Teléfono: ");
            contacto.Telefono = Console.ReadLine() ?? "";

            Console.Write("Digite el Email: ");
            contacto.Email = Console.ReadLine() ?? "";

            Console.Write("Digite la Dirección: ");
            contacto.Direccion = Console.ReadLine() ?? "";

            contactos.Add(contacto);
            Console.WriteLine("Contacto agregado con éxito \n");
        }

        public void VerContactos()
        {
            if (contactos.Count == 0)
            {
                Console.WriteLine("\nNo hay contactos todavía\n");
                return;
            }

            Console.WriteLine("\nID | Nombre | Teléfono | Email | Dirección");
            Console.WriteLine("------------------------------------------------------------");

            foreach (var c in contactos)
            {
                Console.WriteLine($"{c.Id} | {c.Nombre} | {c.Telefono} | {c.Email} | {c.Direccion}");
            }

            Console.WriteLine();
        }

        public void BuscarContacto()
        {
            Console.Write("\nDigite el nombre del contacto a buscar: ");
            string nombre = Console.ReadLine()?.ToLower() ?? "";

            var encontrados = contactos
                .Where(c => c.Nombre.ToLower().Contains(nombre))
                .ToList();

            if (encontrados.Count == 0)
            {
                Console.WriteLine("No se encontró ningún contacto con ese nombre.\n");
                return;
            }

            Console.WriteLine("\nResultados:");
            foreach (var c in encontrados)
            {
                Console.WriteLine($"{c.Id} | {c.Nombre} | {c.Telefono} | {c.Email} | {c.Direccion}");
            }
            Console.WriteLine();
        }

        public void EditarContacto()
        {
            VerContactos();
            Console.Write("Digite el ID del contacto a editar: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.\n");
                return;
            }

            var contacto = contactos.FirstOrDefault(c => c.Id == id);
            if (contacto == null)
            {
                Console.WriteLine("Ese contacto no existe.\n");
                return;
            }

            Console.Write($"Nuevo nombre ({contacto.Nombre}): ");
            contacto.Nombre = Console.ReadLine() ?? contacto.Nombre;

            Console.Write($"Nuevo teléfono ({contacto.Telefono}): ");
            contacto.Telefono = Console.ReadLine() ?? contacto.Telefono;

            Console.Write($"Nuevo email ({contacto.Email}): ");
            contacto.Email = Console.ReadLine() ?? contacto.Email;

            Console.Write($"Nueva dirección ({contacto.Direccion}): ");
            contacto.Direccion = Console.ReadLine() ?? contacto.Direccion;

            Console.WriteLine("Contacto actualizado correctamente \n");
        }

        public void EliminarContacto()
        {
            VerContactos();
            Console.Write("Digite el ID del contacto a eliminar: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.\n");
                return;
            }

            var contacto = contactos.FirstOrDefault(c => c.Id == id);
            if (contacto == null)
            {
                Console.WriteLine("No existe un contacto con ese ID.\n");
                return;
            }

            Console.Write("¿Seguro que desea eliminarlo? (1. Sí / 2. No): ");
            if (Console.ReadLine() == "1")
            {
                contactos.Remove(contacto);
                Console.WriteLine("Contacto eliminado correctamente \n");
            }
            else
            {
                Console.WriteLine("Operación cancelada.\n");
            }
        }
    }

    //  Programa principal
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Mi Agenda Personalsh");
            Console.WriteLine("Bienvenido a tu lista de contactos (~_~)");

            Agenda agenda = new();

            bool corriendo = true;
            while (corriendo)
            {
                Console.WriteLine(@"
1. Agregar Contacto
2. Ver Contactos
3. Buscar Contacto
4. Modificar Contacto
5. Eliminar Contacto
6. Salir
");

                Console.Write("Elige una opción: ");
                if (!int.TryParse(Console.ReadLine(), out int opcion))
                {
                    Console.WriteLine("Opción inválida.\n");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        agenda.AgregarContacto();
                        break;
                    case 2:
                        agenda.VerContactos();
                        break;
                    case 3:
                        agenda.BuscarContacto();
                        break;
                    case 4:
                        agenda.EditarContacto();
                        break;
                    case 5:
                        agenda.EliminarContacto();
                        break;
                    case 6:
                        corriendo = false;
                        break;
                    default:
                        Console.WriteLine("Opción no válida\n");
                        break;
                }
            }
        }
    }
}
