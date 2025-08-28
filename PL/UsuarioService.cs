using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PL
{
    public class UsuarioService
    {
        //Instancia de mi Servicio Usuario
        UsuarioReference.UsuariooClient usuarioService = new UsuarioReference.UsuariooClient();

        public static void AddWithService()
        {
            //Instancia de mi Servicio Usuario
            UsuarioReference.UsuariooClient usuarioService = new UsuarioReference.UsuariooClient();

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.WriteLine("\n STORED PROCEDURE AddUserSP con UsuarioReference SOAP");

            Console.Write("Ingresa el UserName: ");
            usuario.UserName = Console.ReadLine();

            Console.Write("Ingresa el Nombre: ");
            usuario.Nombre = Console.ReadLine();

            Console.Write("Ingresa el Apellido Paterno: ");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.Write("Ingresa el Apellido Materno: ");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.Write("Ingresa el Email: ");
            usuario.Email = Console.ReadLine();

            Console.Write("Ingresa la Contraseña (Password): ");
            usuario.Passwrd = Console.ReadLine();

            Console.Write("Ingresa el Sexo (M/F): ");
            usuario.Sexo = Console.ReadLine();

            Console.Write("Ingresa el Teléfono: ");
            usuario.Telefono = Console.ReadLine();

            Console.Write("Ingresa el Celular: ");
            usuario.Celular = Console.ReadLine();

            Console.Write("Ingresa la Fecha de Nacimiento (AAAA-MM-DD): ");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.Write("Ingresa el CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            var resultAddService = usuarioService.Add(usuario);

            if (resultAddService.Correct)
            {
                Console.WriteLine("Se agrego exitosamente el usuario con el Servicio 👍");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine(resultAddService.ErrorMessage);
                Console.ReadKey();

            }
        }

        public static void UpdateWithService()
        {
            //Instancia de mi Servicio Usuario
            UsuarioReference.UsuariooClient usuarioService = new UsuarioReference.UsuariooClient();

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.WriteLine("\n STORED PROCEDURE UpdateUserSP con UsuarioReference SOAP");

            Console.Write("\n Ingresa el IdUsuario a Actualizar: ");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingresa el nuevo UserName: ");
            usuario.UserName = Console.ReadLine();

            Console.Write("Ingresa el nuevo Nombre: ");
            usuario.Nombre = Console.ReadLine();

            Console.Write("Ingresa el nuevo Apellido Paterno: ");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.Write("Ingresa el nuevo Apellido Materno: ");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.Write("Ingresa el nuevo Email: ");
            usuario.Email = Console.ReadLine();

            Console.Write("Ingresa la nueva Contraseña (Password): ");
            usuario.Passwrd = Console.ReadLine();

            Console.Write("Ingresa el nuevo Sexo (M/F): ");
            usuario.Sexo = Console.ReadLine();

            Console.Write("Ingresa el nuevo Teléfono: ");
            usuario.Telefono = Console.ReadLine();

            Console.Write("Ingresa el nuevo Celular: ");
            usuario.Celular = Console.ReadLine();

            Console.Write("Ingresa la nueva Fecha de Nacimiento (DD-MM-YYYY): ");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el nuevo CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el nuevo Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            var resultUpdateService = usuarioService.Update(usuario);

            if (resultUpdateService.Correct)
            {
                Console.WriteLine("Se actualizo exitosamente el usuario con el Servicio 👍");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine(resultUpdateService.ErrorMessage);
                Console.ReadKey();

            }

        }

        public static void DeleteWithService()
        {
            //Instancia de mi Servicio Usuario
            UsuarioReference.UsuariooClient usuarioService = new UsuarioReference.UsuariooClient();

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.WriteLine("\n STORED PROCEDURE DeleteUserSP con UsuarioReference SOAP");

            Console.Write("Ingresa el IdUsuario a Eliminar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            var resultDeleteService = usuarioService.Delete(IdUsuario);

            if (resultDeleteService.Correct)
            {
                Console.WriteLine("Se elimino exitosamente el usuario con el Servicio 👍");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine(resultDeleteService.ErrorMessage);
                Console.ReadKey();

            }
        }

        public static void GetByIdWithService()
        {
            //Instancia de mi Servicio Usuario
            UsuarioReference.UsuariooClient usuarioService = new UsuarioReference.UsuariooClient();

            ML.MLUsuario usuario2 = new ML.MLUsuario();

            Console.WriteLine("\n STORED PROCEDURE GetByIdSP con UsuarioReference SOAP");

            Console.WriteLine("Ingresa el Id del Usuario a buscar: ");
            usuario2.IdUsuario = Convert.ToInt32(Console.ReadLine());

            var resultGetByIdService = usuarioService.GetById(usuario2.IdUsuario);

            if (resultGetByIdService.Correct)
            {

                Console.WriteLine("La consulta por Id fue exitosa");

                Console.WriteLine("\n IdUsuario: " + ((ML.MLUsuario)resultGetByIdService.Object).IdUsuario);
                Console.WriteLine("\n UserName: " + ((ML.MLUsuario)resultGetByIdService.Object).UserName);
                Console.WriteLine("\n Nombre: " + ((ML.MLUsuario)resultGetByIdService.Object).Nombre);
                Console.WriteLine("\n Apellido Paterno: " + ((ML.MLUsuario)resultGetByIdService.Object).ApellidoPaterno);
                Console.WriteLine("\n Apellido Materno: " + ((ML.MLUsuario)resultGetByIdService.Object).ApellidoMaterno);
                Console.WriteLine("\n Email: " + ((ML.MLUsuario)resultGetByIdService.Object).Email);
                Console.WriteLine("\n Password: " + ((ML.MLUsuario)resultGetByIdService.Object).Passwrd);
                Console.WriteLine("\n Sexo: " + ((ML.MLUsuario)resultGetByIdService.Object).Sexo);
                Console.WriteLine("\n Telefono: " + ((ML.MLUsuario)resultGetByIdService.Object).Telefono);
                Console.WriteLine("\n Celular: " + ((ML.MLUsuario)resultGetByIdService.Object).Celular);
                Console.WriteLine("\n Fecha Nacimiento: " + ((ML.MLUsuario)resultGetByIdService.Object).FechaNacimiento);
                Console.WriteLine("\n CURP: " + ((ML.MLUsuario)resultGetByIdService.Object).CURP);
                Console.WriteLine("\n IdRol: " + ((ML.MLUsuario)resultGetByIdService.Object).Rol.IdRol);
                Console.WriteLine("--------------------------");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Hubo un error de tipo:" + resultGetByIdService.ErrorMessage);
                Console.ReadKey();

            }
        }
        public static void GetAllWithService()
        {
            //Instancia de mi Servicio Usuario
            UsuarioReference.UsuariooClient usuarioService = new UsuarioReference.UsuariooClient();

            Console.WriteLine("\n STORED PROCEDURE GetALLSP con UsuarioReference SOAP");

            var resultGetAllService = usuarioService.GetAll();

            if (resultGetAllService.Correct)
            {
                Console.WriteLine("La consulta getall fue exitosa");

                foreach (ML.MLUsuario user in resultGetAllService.Objects)
                {
                    Console.WriteLine("\n IdUsuario: " + user.IdUsuario);
                    Console.WriteLine("\n UserName: " + user.UserName);
                    Console.WriteLine("\n Nombre: " + user.Nombre);
                    Console.WriteLine("\n Apellido Paterno: " + user.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno: " + user.ApellidoMaterno);
                    Console.WriteLine("\n Email: " + user.Email);
                    Console.WriteLine("\n Password: " + user.Passwrd);
                    Console.WriteLine("\n Sexo: " + user.Sexo);
                    Console.WriteLine("\n Telefono: " + user.Telefono);
                    Console.WriteLine("\n Celular: " + user.Celular);
                    Console.WriteLine("\n Fecha Nacimiento: " + user.FechaNacimiento);
                    Console.WriteLine("\n CURP: " + user.CURP);
                    Console.WriteLine("\n IdRol: " + user.Rol.IdRol);
                    Console.WriteLine("--------------------------");
                }

                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Hubo un error de tipo:" + resultGetAllService.ErrorMessage);
                Console.ReadKey();

            }
        }
    }
}
