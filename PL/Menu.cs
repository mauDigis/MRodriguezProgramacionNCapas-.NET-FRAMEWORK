using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PL
{
    public class Menu
    {
        public static void OpcionesMenu()
        {
            int opcion = 0; // Inicializamos la variable

            do
            {
                // 1. El menú se imprime en CADA iteración del bucle
                Console.WriteLine("\n------ MENÚ DE USUARIOS ------");
                Console.WriteLine("1.- Insertar Usuario (Add)");
                Console.WriteLine("2.- Ver un Usuario (Select)");
                Console.WriteLine("3.- Actualizar Usuario (Update)");
                Console.WriteLine("4.- Eliminar Usuario (Delete)");
                Console.WriteLine("5.- Salir");
                Console.WriteLine("--------------------------------");
                Console.WriteLine("6.- Ver Todos los Usuarios (SP)");
                Console.WriteLine("7.- Ver Usuario por ID (SP)");
                Console.WriteLine("8.- Agregar Usuario (SP)");
                Console.WriteLine("9.- Actualizar Usuario por ID (SP)");
                Console.WriteLine("10.- Eliminar Usuario por ID (SP)");
                Console.WriteLine("--------------------------------");
                Console.WriteLine("11.- Ver Todos los Usuarios (SP y EF)");
                Console.WriteLine("12.- Ver Usuario por ID (SP y EF)");
                Console.WriteLine("13.- Agregar Usuario (SP Y EF)");
                Console.WriteLine("14.- Actualizar Usuario por ID (SP Y EF)");
                Console.WriteLine("15.- Eliminar Usuario por ID (SP Y EF)");
                Console.WriteLine("--------------------------------");
                Console.WriteLine("16.- Ver Todos los Usuarios (EF Y LINQ)");
                Console.WriteLine("17.- Ver Usuario por ID (EF Y LINQ)");
                Console.WriteLine("18.- Agregar Usuario (EF Y LINQ)");
                Console.WriteLine("19.- Actualizar Usuario por ID (EF Y LINQ)");
                Console.WriteLine("20.- Eliminar Usuario por ID (EF Y LINQ)");
                Console.WriteLine("--------------------------------");
                Console.Write("Selecciona una opción: ");

                try
                {
                    // 2. Leemos la opción del usuario DENTRO del bucle
                    opcion = Convert.ToInt32(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            PL.Usuario.Add();
                            break;
                        case 2:
                            PL.Usuario.Select();
                            break;
                        case 3:
                            PL.Usuario.Update();
                            break;
                        case 4:
                            PL.Usuario.Delete();
                            break;
                        case 5:
                            // 3. Esta opción nos sacará del bucle
                            Console.WriteLine("\nHas salido del programa. ¡Hasta luego!");
                            break;
                        case 6:
                            //PL.Usuario.GetAllSP();
                            break;
                        case 7:
                            //PL.Usuario.GetUserByIdSP();
                            break;
                        case 8:
                            PL.Usuario.AddUserSP();
                            break;
                        case 9:
                            PL.Usuario.UpdateUserSP();
                            break;
                        case 10:
                            PL.Usuario.DeleteUserSP();
                            break;
                        case 11:
                            PL.Usuario.GetAllSPEF();
                            break;
                        case 12:
                            PL.Usuario.GetUserByIdSPEF();
                            break;
                        case 13:
                            PL.Usuario.AddUserSPEF();
                            break;
                        case 14:
                            PL.Usuario.UpdateUserSPEF();
                            break;
                        case 15:
                            PL.Usuario.DeleteUserSPEF();
                            break;
                        case 16:
                            PL.Usuario.GetAllLinq();
                            break;
                        case 17:
                            PL.Usuario.GetUserByIdLinq();
                            break;
                        case 18:
                            PL.Usuario.AddUserEFLinq();
                            break;
                        case 19:
                            PL.Usuario.UpdateEFLinq();
                            break;
                        case 20:
                            PL.Usuario.DeleteEFLinq();
                            break;
                        default:
                            Console.WriteLine("\nOpción no válida. Por favor, elige una de las opciones del menú.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nError: Debes ingresar un número válido.");
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresiona Enter para continuar...");
                    Console.ReadLine(); // Pausa para que el usuario pueda ver el resultado
                }

            } while (opcion != 5); // 4. El bucle continúa mientras la opción NO sea 5
        }

        public static void OpcionesMenuService()
        {
            int opcion = 0; // Inicializamos la variable

            do
            {
                // 1. El menú se imprime en CADA iteración del bucle
                Console.WriteLine("\n------ MENÚ DE USUARIO SERVICE ------");
                Console.WriteLine("1.- Insertar Usuario (Add)");
                Console.WriteLine("2.- Ver un Usuario (GetById)");
                Console.WriteLine("3.- Actualizar Usuario (Update)");
                Console.WriteLine("4.- Eliminar Usuario (Delete)");
                Console.WriteLine("5.- Ver todos los Usuarios (GetAll)");
                Console.WriteLine("0.- Salir");

                try
                {
                    opcion = Convert.ToInt32(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            PL.UsuarioService.AddWithService();
                            break;
                        case 2:
                            PL.UsuarioService.GetByIdWithService();
                            break;
                        case 3:
                            PL.UsuarioService.UpdateWithService();
                            break;
                        case 4:
                            PL.UsuarioService.DeleteWithService();
                            break;
                        case 5:
                            PL.UsuarioService.GetAllWithService();
                            break;
                        case 0:
                            // 0. Esta opción nos sacará del bucle
                            Console.WriteLine("\nHas salido del programa. ¡Hasta luego!");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nError: Debes ingresar un número válido.");
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresiona Enter para continuar...");
                    Console.ReadLine(); // Pausa para que el usuario pueda ver el resultado
                }

            } while (opcion != 0);
        }
    }//class
}//namespace
