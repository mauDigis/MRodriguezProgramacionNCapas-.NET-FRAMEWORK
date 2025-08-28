using BL;
using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PL
{
    public class Usuario
    {

        /************************ MÉTODOS CON SQL CLIENT ************************/

        //Este método es la vista de Agregar Usuario.
        public static void Add()
        {
            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.WriteLine("\nFUNCIÓN ADD");

            Console.WriteLine("Ingresa tu Nombre: ");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu Apellido Paterno: ");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu Correo Electrónico: ");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa tu Número Telefónico: ");
            usuario.Telefono = Console.ReadLine();

            /*Console.WriteLine("Ingresa tu Número de Tarjeta: ");
            usuario.NumeroTarjeta = Convert.ToInt32(Console.ReadLine());*/

            ML.Resultado resultado = BL.BLUsuario.Add(usuario); //De la capa BL, guardo en modelo el resultado para ver si es correcto o erroeno

            if (resultado.Correct == true)
            {
                Console.WriteLine("Se realizo el registro exitosamente");
            }
            else
            {
                Console.WriteLine("Lo siento, Hubo un error al registrar el usuario: " + resultado.ErrorMessage);
            }
        }

        //Este método es la vista de Actualizar Usuario.
        public static void Update()
        {
            //Creo una instania de mi modelo MLUsuarios.

            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.WriteLine("\nFUNCIÓN UPDATE");

            Console.WriteLine("Ingresa el IdUsuario a actualizar: ");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingresa el nuevo Nombre: ");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa el nuevo Apellido Paterno: ");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa el nuevo Correo Electrónico: ");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa el nuevo Número Telefónico: ");
            usuario.Telefono = Console.ReadLine();

            /*Console.WriteLine("Ingresa el nuevo Número de Tarjeta: ");
            usuario.NumeroTarjeta = Convert.ToInt32(Console.ReadLine());*/

            ML.Resultado resultado = BL.BLUsuario.Update(usuario); //Creo mi instancia de mi modelo resultado para ver resultados.

            if (resultado.Correct == true)
            {
                Console.WriteLine("Se actualizo el registro exitosamente");
            }
            else
            {
                Console.ReadKey();
                Console.WriteLine("Lo siento, Hubo un error al actualizar el usuario: " + resultado.ErrorMessage);
            }
        }
        public static void Delete()
        {
            //Creo una instania de mi modelo MLUsuarios.

            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.WriteLine("\nFUNCIÓN DELETE");

            Console.WriteLine("Ingresa el IdUsuario a eliminar: ");
            usuario.IdUsuario = Convert.ToInt16(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.Delete(usuario); //Creo mi instancia de mi modelo resultado para ver resultados.

            if (resultado.Correct == true)
            {
                Console.WriteLine("Se elimino el registro exitosamente");
            }
            else
            {
                Console.ReadKey();
                Console.WriteLine("Lo siento, Hubo un error al eliminar el usuario: " + resultado.ErrorMessage);
            }
        }

        public static void Select()
        {
            ML.Resultado resultado = BL.BLUsuario.GetUsers();

            Console.WriteLine("\nFUNCIÓN SELECT\n");

            if (resultado.Correct == true)
            {
                // Accedo a los objetos de la lista.
                foreach (MLUsuario users in resultado.Objects)
                {
                    Console.WriteLine("IdUsuario: " + users.IdUsuario);
                    Console.WriteLine("\n Nombre: " + users.Nombre);
                    Console.WriteLine("\n Apellido Paterno: " + users.ApellidoPaterno);
                    Console.WriteLine("\n Email: " + users.Email);
                    Console.WriteLine("\n Telefono: " + users.Telefono);
                    //Console.WriteLine("\n Numero Tarjeta: " + users.NumeroTarjeta);
                    Console.WriteLine("--------------------------");
                }
            }
            else
            {
                Console.WriteLine("Lo siento, Hubo un error al consultar los usuarios: " + resultado.ErrorMessage);
            }
        }

        /************************ MÉTODOS DE STORED PROCEDURES ************************/

        /*
        public static void GetAllSP()
        {
            ML.Resultado resultado = BL.BLUsuario.GetAllSP();

            Console.WriteLine("\n STORED PROCEDURE UsuarioGetAll");

            if (resultado.Correct == true)
            {
                foreach (MLUsuario users in resultado.Objects)
                {
                    Console.WriteLine("\n IdUsuario: " + users.IdUsuario);
                    Console.WriteLine("\n UserName: " + users.UserName);
                    Console.WriteLine("\n Nombre: " + users.Nombre);
                    Console.WriteLine("\n Apellido Paterno: " + users.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno: " + users.ApellidoMaterno);
                    Console.WriteLine("\n Email: " + users.Email);
                    Console.WriteLine("\n Password: " + users.Passwrd);
                    Console.WriteLine("\n Sexo: " + users.Sexo);
                    Console.WriteLine("\n Telefono: " + users.Telefono);
                    Console.WriteLine("\n Celular: " + users.Celular);
                    Console.WriteLine("\n Fecha Nacimiento: " + users.FechaNacimiento);
                    Console.WriteLine("\n CURP: " + users.CURP);
                    Console.WriteLine("\n IdRol: " + users.Rol.IdRol);
                    Console.WriteLine("--------------------------");
                }
            }
        }

        */

        /*
        public static void GetUserByIdSP()
        {
            Console.WriteLine("\n STORED PROCEDURE UsuarioGetById");
            Console.Write("\n Ingresa el IdUsuario a consultar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.GetUserByIdSP(IdUsuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n IdUsuario: " + ((ML.MLUsuario)resultado.Object).IdUsuario);
                Console.WriteLine("\n UserName: " + ((ML.MLUsuario)resultado.Object).UserName);
                Console.WriteLine("\n Nombre: " + ((ML.MLUsuario)resultado.Object).Nombre);
                Console.WriteLine("\n Apellido Paterno: " + ((ML.MLUsuario)resultado.Object).ApellidoPaterno);
                Console.WriteLine("\n Apellido Materno: " + ((ML.MLUsuario)resultado.Object).ApellidoMaterno);
                Console.WriteLine("\n Email: " + ((ML.MLUsuario)resultado.Object).Email);
                Console.WriteLine("\n Password: " + ((ML.MLUsuario)resultado.Object).Passwrd);
                Console.WriteLine("\n Sexo: " + ((ML.MLUsuario)resultado.Object).Sexo);
                Console.WriteLine("\n Telefono: " + ((ML.MLUsuario)resultado.Object).Telefono);
                Console.WriteLine("\n Celular: " + ((ML.MLUsuario)resultado.Object).Celular);
                Console.WriteLine("\n Fecha Nacimiento: " + ((ML.MLUsuario)resultado.Object).FechaNacimiento);
                Console.WriteLine("\n CURP: " + ((ML.MLUsuario)resultado.Object).CURP);
                Console.WriteLine("\n IdRol: " + ((ML.MLUsuario)resultado.Object).Rol.IdRol);
                Console.WriteLine("--------------------------");
            }
        }

        */
        public static void AddUserSP()
        {
            Console.WriteLine("\n STORED PROCEDURE AddUserSP");

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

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
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.AddUserSP(usuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo el registro con AddUserSP exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al registrar el usuario con AddUserSP: " + resultado.ErrorMessage);
            }
        }

        public static void UpdateUserSP()
        {
            Console.WriteLine("\n STORED PROCEDURE UpdateUserSP");

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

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

            Console.Write("Ingresa la nueva Fecha de Nacimiento (AAAA-MM-DD): ");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el nuevo CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el nuevo Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.UpdateUserSP(usuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo la actualización con UpdateUserSP exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al actualizar el usuario con UpdateUserSP: " + resultado.ErrorMessage);
            }
        }
        public static void DeleteUserSP()
        {
            Console.WriteLine("\n STORED PROCEDURE DeleteUserSP");

            Console.Write("Ingresa el IdUsuario a Eliminar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.DeleteUserSP(IdUsuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo la actualización con DeleteUserSP exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al actualizar el usuario con DeleteUserSP: " + resultado.ErrorMessage);
            }
        }

        /************************ MÉTODOS DE STORED PROCEDURES Y ENTITY FRAMEWORK ************************/
        public static void GetAllSPEF()
        {
            //ML.Resultado resultado = BL.BLUsuario.GetAllSP();
            /*ML.Resultado resultado = BL.BLUsuario.GetAllSPEF();

            Console.WriteLine("\n STORED PROCEDURE UsuarioGetAll y EF");

            if (resultado.Correct == true)
            {
                foreach (MLUsuario users in resultado.Objects)
                {
                    Console.WriteLine("\n IdUsuario: " + users.IdUsuario);
                    Console.WriteLine("\n UserName: " + users.UserName);
                    Console.WriteLine("\n Nombre: " + users.Nombre);
                    Console.WriteLine("\n Apellido Paterno: " + users.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno: " + users.ApellidoMaterno);
                    Console.WriteLine("\n Email: " + users.Email);
                    Console.WriteLine("\n Password: " + users.Passwrd);
                    Console.WriteLine("\n Sexo: " + users.Sexo);
                    Console.WriteLine("\n Telefono: " + users.Telefono);
                    Console.WriteLine("\n Celular: " + users.Celular);
                    Console.WriteLine("\n Fecha Nacimiento: " + users.FechaNacimiento);
                    Console.WriteLine("\n CURP: " + users.CURP);
                    Console.WriteLine("\n IdRol: " + users.Rol.IdRol);
                    Console.WriteLine("--------------------------");
                }
            }*/
        }
        public static void GetUserByIdSPEF()
        {
            Console.WriteLine("\n STORED PROCEDURE UsuarioGetById y EF");
            Console.Write("\n Ingresa el IdUsuario a consultar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.GetByIdSPEF(IdUsuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n IdUsuario: " + ((ML.MLUsuario)resultado.Object).IdUsuario);
                Console.WriteLine("\n UserName: " + ((ML.MLUsuario)resultado.Object).UserName);
                Console.WriteLine("\n Nombre: " + ((ML.MLUsuario)resultado.Object).Nombre);
                Console.WriteLine("\n Apellido Paterno: " + ((ML.MLUsuario)resultado.Object).ApellidoPaterno);
                Console.WriteLine("\n Apellido Materno: " + ((ML.MLUsuario)resultado.Object).ApellidoMaterno);
                Console.WriteLine("\n Email: " + ((ML.MLUsuario)resultado.Object).Email);
                Console.WriteLine("\n Password: " + ((ML.MLUsuario)resultado.Object).Passwrd);
                Console.WriteLine("\n Sexo: " + ((ML.MLUsuario)resultado.Object).Sexo);
                Console.WriteLine("\n Telefono: " + ((ML.MLUsuario)resultado.Object).Telefono);
                Console.WriteLine("\n Celular: " + ((ML.MLUsuario)resultado.Object).Celular);
                Console.WriteLine("\n Fecha Nacimiento: " + ((ML.MLUsuario)resultado.Object).FechaNacimiento);
                Console.WriteLine("\n CURP: " + ((ML.MLUsuario)resultado.Object).CURP);
                Console.WriteLine("\n IdRol: " + ((ML.MLUsuario)resultado.Object).Rol.IdRol);
                Console.WriteLine("--------------------------");
            }
        }
        public static void AddUserSPEF()
        {
            Console.WriteLine("\n STORED PROCEDURE AddUserSP y EF");

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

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
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.AddSPEF(usuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo el registro con AddUserSPEF exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al registrar el usuario con AddUserSPEF: " + resultado.ErrorMessage);
            }
        }
        public static void UpdateUserSPEF()
        {
            Console.WriteLine("\n STORED PROCEDURE UpdateUserSP y EF");

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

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

            Console.Write("Ingresa la nueva Fecha de Nacimiento (AAAA-MM-DD): ");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el nuevo CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el nuevo Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.UpdateSPEF(usuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo la actualización con UpdateUserSPEF exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al actualizar el usuario con UpdateUserSP: " + resultado.ErrorMessage);
            }
        }
        public static void DeleteUserSPEF()
        {
            Console.WriteLine("\n STORED PROCEDURE DeleteUserSP Y EF");

            Console.WriteLine("Ingresa el IdUsuario a Eliminar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.DeleteSPEF(IdUsuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo la eliminación con DeleteUserSP exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al eliminar el usuario con DeleteUserSPEF: " + resultado.ErrorMessage);
            }
        }

        /************************ MÉTODOS DE STORED PROCEDURES | ENTITY FRAMEWORK | LINQ ************************/
        public static void GetAllLinq()
        {
            ML.Resultado resultado = BL.BLUsuario.GetAllLINQ();

            Console.WriteLine("\n Get All with LINQ");

            if (resultado.Correct == true)
            {
                foreach (MLUsuario users in resultado.Objects)
                {
                    Console.WriteLine("\n IdUsuario: " + users.IdUsuario);
                    Console.WriteLine("\n UserName: " + users.UserName);
                    Console.WriteLine("\n Nombre: " + users.Nombre);
                    Console.WriteLine("\n Apellido Paterno: " + users.ApellidoPaterno);
                    Console.WriteLine("\n Apellido Materno: " + users.ApellidoMaterno);
                    Console.WriteLine("\n Email: " + users.Email);
                    Console.WriteLine("\n Password: " + users.Passwrd);
                    Console.WriteLine("\n Sexo: " + users.Sexo);
                    Console.WriteLine("\n Telefono: " + users.Telefono);
                    Console.WriteLine("\n Celular: " + users.Celular);
                    Console.WriteLine("\n Fecha Nacimiento: " + users.FechaNacimiento);
                    Console.WriteLine("\n CURP: " + users.CURP);
                    Console.WriteLine("\n IdRol: " + users.Rol.IdRol);
                    Console.WriteLine("--------------------------");
                }
            }
        }

        public static void GetUserByIdLinq()
        {
            Console.WriteLine("\n Get by ID with LINQ");

            Console.Write("\n Ingresa el IdUsuario a consultar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.GetByIdLINQ(IdUsuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n IdUsuario: " + ((ML.MLUsuario)resultado.Object).IdUsuario);
                Console.WriteLine("\n UserName: " + ((ML.MLUsuario)resultado.Object).UserName);
                Console.WriteLine("\n Nombre: " + ((ML.MLUsuario)resultado.Object).Nombre);
                Console.WriteLine("\n Apellido Paterno: " + ((ML.MLUsuario)resultado.Object).ApellidoPaterno);
                Console.WriteLine("\n Apellido Materno: " + ((ML.MLUsuario)resultado.Object).ApellidoMaterno);
                Console.WriteLine("\n Email: " + ((ML.MLUsuario)resultado.Object).Email);
                Console.WriteLine("\n Password: " + ((ML.MLUsuario)resultado.Object).Passwrd);
                Console.WriteLine("\n Sexo: " + ((ML.MLUsuario)resultado.Object).Sexo);
                Console.WriteLine("\n Telefono: " + ((ML.MLUsuario)resultado.Object).Telefono);
                Console.WriteLine("\n Celular: " + ((ML.MLUsuario)resultado.Object).Celular);
                Console.WriteLine("\n Fecha Nacimiento: " + ((ML.MLUsuario)resultado.Object).FechaNacimiento);
                Console.WriteLine("\n CURP: " + ((ML.MLUsuario)resultado.Object).CURP);
                Console.WriteLine("\n IdRol: " + ((ML.MLUsuario)resultado.Object).Rol.IdRol);
                Console.WriteLine("--------------------------");
            }
            else
            {
                Console.WriteLine("No se pudo hacer la consulta del registro por ID LINQ " + resultado.ErrorMessage);
            }
        }
        public static void AddUserEFLinq()
        {
            Console.WriteLine("\n AGREGAR CON EF Y LINQ");

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

            Console.Write("\nIngresa el UserName: ");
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
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.AddUserEFLINQ(usuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo el registro con AddUserEFLINQ exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al registrar el usuario con AddUserEFLINQ: " + resultado.ErrorMessage);
            }
        }
        public static void UpdateEFLinq()
        {
            Console.WriteLine("\n UPDATE with LINQ");

            //Creo una instania de mi modelo MLUsuarios.
            ML.MLUsuario usuario = new ML.MLUsuario();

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

            Console.Write("Ingresa la nueva Fecha de Nacimiento (AAAA-MM-DD): ");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Ingresa el nuevo CURP: ");
            usuario.CURP = Console.ReadLine();

            usuario.Rol = new ML.MLRol(); //Instancia de mi modelo Rol | Con mi objeto usuario accedo a la propiedad Rol de mi modelo Usuario para acceder a las propiedades de MLRol.

            Console.Write("Ingresa el nuevo Id del Rol: ");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.UpdateUserEFLINQ(usuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo la actualización con UpdateUserEFLINQ exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al actualizar el usuario con UpdateUserEFLINQ: " + resultado.ErrorMessage);
            }
        }
        public static void DeleteEFLinq()
        {
            Console.WriteLine("\n DELETE with LINQ");

            Console.WriteLine("Ingresa el IdUsuario a Eliminar: ");
            int IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Resultado resultado = BL.BLUsuario.DeleteUserEFLINQ(IdUsuario);

            if (resultado.Correct == true)
            {
                Console.WriteLine("\n Se realizo la eliminación con DeleteUserEFLinq exitosamente");
            }
            else
            {
                Console.WriteLine("\n Lo siento, Hubo un error al eliminar el usuario con DeleteUserEFLinq: " + resultado.ErrorMessage);
            }
        }

    }//class
}//namespace
