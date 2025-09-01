using DLEF;
using ML;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

//CAPA DE NEGOCIO - BUSINESS LAYER (Procesa la información, valida datos, y ejecuta (CRUD) las operaciones de la aplicación.

namespace BL
{
    public class BLUsuario
    {
        #region MÉTODOS CON SQL CLIENT
        /************************ MÉTODOS CON SQL CLIENT ************************/

        public static ML.Resultado Add(ML.MLUsuario usuario) //Accedo a mi modelo de usuario y guardo los campos en la variable usuario (Similar a una Collection)
        {
            ML.Resultado result = new ML.Resultado(); //Hago una instancia de mi modelo Resultado

            try
            {
                //using Sirve para liberar recursos, importartar namespaces
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {

                    string query = "INSERT INTO Usuario (Nombre,ApellidoPaterno,Email,Telefono,NumeroTarjeta) VALUES (@Nombre,@ApellidoPaterno,@Email,@Telefono,@NumeroTarjeta);";

                    //Tambien se puede realizar de esta forma
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", usuario.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@NumeroTarjeta", usuario.NumeroTarjeta);

                    context.Open();

                    int FilasAfectadas = cmd.ExecuteNonQuery();

                    if (FilasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ReadKey();
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static ML.Resultado Update(ML.MLUsuario usuario) //Accedo a mi modelo de usuario y guardo los campos en la variable usuario (Similar a una Collection)
        {
            ML.Resultado result = new ML.Resultado(); //Hago una instancia de mi modelo Resultado

            try
            {
                //using Sirve para liberar recursos, importartar namespaces
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {

                    string query = "UPDATE Usuario SET Nombre=@Nombre,ApellidoPaterno=@ApellidoPaterno,Email=@Email,Telefono=@Telefono,NumeroTarjeta=@NumeroTarjeta WHERE IdUsuario=@IdUsuario;";

                    //Tambien se puede realizar de esta forma
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", usuario.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@NumeroTarjeta", usuario.NumeroTarjeta);

                    context.Open();

                    int FilasAfectadas = cmd.ExecuteNonQuery();

                    if (FilasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ReadKey();
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
        public static ML.Resultado Delete(ML.MLUsuario usuario) //Accedo a mi modelo de usuario y guardo los campos en la variable usuario (Similar a una Collection)
        {
            ML.Resultado result = new ML.Resultado(); //Hago una instancia de mi modelo Resultado

            try
            {
                //using Sirve para liberar recursos, importartar namespaces
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {

                    string query = "DELETE FROM Usuario WHERE IdUsuario=@IdUsuario;";

                    //Tambien se puede realizar de esta forma
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);

                    context.Open();

                    int FilasAfectadas = cmd.ExecuteNonQuery();

                    if (FilasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ReadKey();
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
        //DATA GetAll
        //GetBy_____Id,Nombre
        public static ML.Resultado GetUsers()
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    string query = "SELECT IdUsuario,Nombre,ApellidoPaterno,Email,Telefono,NumeroTarjeta FROM Usuario;";

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    DataTable tableusers = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd); // Usamos SqlDataAdapter
                    context.Open();
                    adapter.Fill(tableusers);

                    if (tableusers.Rows.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (DataRow row in tableusers.Rows)
                        {
                            ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis datos

                            usuario.IdUsuario = Convert.ToInt32(row[0].ToString());
                            usuario.Nombre = row[1].ToString();
                            usuario.ApellidoPaterno = row[2].ToString();
                            usuario.Email = row[3].ToString();
                            usuario.Telefono = row[4].ToString();
                            usuario.NumeroTarjeta = Convert.ToInt32(row[5].ToString());

                            result.Objects.Add(usuario);

                        }//foreach
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo

        #endregion

        #region MÉTODOS DE STORED PROCEDURES

        /************************ MÉTODOS DE STORED PROCEDURES ************************/
        /*
        public static ML.Resultado GetAllSP()
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    string query = "UsuarioGetAll";

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;

                    DataTable tableusers = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd); // Usamos SqlDataAdapter
                    context.Open();
                    adapter.Fill(tableusers);

                    if (tableusers.Rows.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (DataRow row in tableusers.Rows)
                        {
                            ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis datos

                            usuario.IdUsuario = Convert.ToInt32(row[0].ToString());
                            usuario.UserName = row[1].ToString();
                            usuario.Nombre = row[2].ToString();
                            usuario.ApellidoPaterno = row[3].ToString();
                            usuario.ApellidoMaterno = row[4].ToString();
                            usuario.Email = row[5].ToString();
                            usuario.Passwrd = row[6].ToString();
                            usuario.Sexo = row[7].ToString();
                            usuario.Telefono = row[8].ToString();
                            usuario.Celular = row[9].ToString();
                            usuario.FechaNacimiento = Convert.ToDateTime(row[10].ToString());
                            usuario.CURP = row[11].ToString();

                            usuario.Rol = new MLRol();
                            usuario.Rol.IdRol = Convert.ToInt32(row[12].ToString());

                            result.Objects.Add(usuario);

                        }//foreach
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo

        public static ML.Resultado GetUserByIdSP(int IdUsuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    string query = "UsuarioGetById";

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;
                    cmd.CommandType = CommandType.StoredProcedure; // *** Indica que es un procedimiento almacenado ***

                    /*** Agregamos el parámetro al comando ***
                    SqlParameter parameter = new SqlParameter("@IdUsuario", SqlDbType.Int);
                    parameter.Value = IdUsuario;
                    cmd.Parameters.Add(parameter);

                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    DataTable tableusers = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd); // Usamos SqlDataAdapter
                    context.Open();
                    adapter.Fill(tableusers);

                    if (tableusers.Rows.Count > 0)
                    {
                        result.Objects = new List<object>();

                        ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis propiedades de la tabla

                        DataRow row = tableusers.Rows[0]; //obten el primer registro de la tabla

                        usuario.IdUsuario = Convert.ToInt32(row[0].ToString());
                        usuario.UserName = row[1].ToString();
                        usuario.Nombre = row[2].ToString();
                        usuario.ApellidoPaterno = row[3].ToString();
                        usuario.ApellidoMaterno = row[4].ToString();
                        usuario.Email = row[5].ToString();
                        usuario.Passwrd = row[6].ToString();
                        usuario.Sexo = row[7].ToString();
                        usuario.Telefono = row[8].ToString();
                        usuario.Celular = row[9].ToString();
                        usuario.FechaNacimiento = Convert.ToDateTime(row[10].ToString());
                        usuario.CURP = row[11].ToString();

                        usuario.Rol = new ML.MLRol(); //Instancia de mi modelo ROL
                        usuario.Rol.IdRol = Convert.ToInt32(row[12].ToString()); //Invoco mi propiedad de IdRol.

                        result.Object = usuario; //boxing

                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo

        */
        public static ML.Resultado AddUserSP(ML.MLUsuario usuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    string query = "UsuarioAdd";

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserName", usuario.UserName);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", usuario.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@ApellidoMaterno", usuario.ApellidoMaterno);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@Passwrd", usuario.Passwrd);
                    cmd.Parameters.AddWithValue("@Sexo", usuario.Sexo);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@Celular", usuario.Celular);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@CURP", usuario.CURP);
                    cmd.Parameters.AddWithValue("@IdRol", usuario.Rol.IdRol);

                    context.Open();

                    int FilasAfectadas = cmd.ExecuteNonQuery();

                    if (FilasAfectadas > 0)
                    {
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo
        public static ML.Resultado UpdateUserSP(ML.MLUsuario usuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    string query = "UsuarioUpdate";

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                    cmd.Parameters.AddWithValue("@UserName", usuario.UserName);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", usuario.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@ApellidoMaterno", usuario.ApellidoMaterno);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@Passwrd", usuario.Passwrd);
                    cmd.Parameters.AddWithValue("@Sexo", usuario.Sexo);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@Celular", usuario.Celular);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@CURP", usuario.CURP);
                    cmd.Parameters.AddWithValue("@IdRol", usuario.Rol.IdRol);

                    context.Open();

                    int FilasAfectadas = cmd.ExecuteNonQuery();

                    if (FilasAfectadas > 0)
                    {
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//
        public static ML.Resultado DeleteUserSP(int IdUsuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    string query = "UsuarioDelete";

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = query;
                    cmd.Connection = context;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    context.Open();

                    int FilasAfectadas = cmd.ExecuteNonQuery();

                    if (FilasAfectadas > 0)
                    {
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//
        #endregion

        #region MÉTODOS DE STORED PROCEDURES Y ENTITY FRAMEWORK

        /************************ MÉTODOS DE STORED PROCEDURES Y ENTITY FRAMEWORK ************************/

        public static ML.Resultado GetAllSPEF()
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var listaUsuarios = context.UsuarioGetAll2().ToList(); //Invoco UsuarioGetAll que es mi SP de mi modeloBD. 

                    if (listaUsuarios.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var usuarioBD in listaUsuarios)
                        {
                            ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis datos

                            usuario.IdUsuario = usuarioBD.IdUsuario;
                            usuario.UserName = usuarioBD.UserName;
                            usuario.Nombre = usuarioBD.UsuarioNombre;
                            usuario.ApellidoPaterno = usuarioBD.ApellidoPaterno;
                            usuario.ApellidoMaterno = usuarioBD.ApellidoMaterno;
                            usuario.Email = usuarioBD.Email;
                            usuario.Passwrd = usuarioBD.Passwrd;
                            usuario.Sexo = usuarioBD.Sexo;
                            usuario.Telefono = usuarioBD.Telefono;
                            usuario.Celular = usuarioBD.Celular;
                            usuario.FechaNacimiento = usuarioBD.FechaNacimiento.ToString();
                            usuario.CURP = usuarioBD.CURP;

                            usuario.Rol = new MLRol();
                            usuario.Rol.IdRol = usuarioBD.IdRol.Value;
                            usuario.Rol.Nombre = usuarioBD.RolNombre;

                            result.Objects.Add(usuario);

                        }//foreach
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                        Console.WriteLine("No se encontaron registros en la Base de Datos");
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo
        public static ML.Resultado GetByIdSPEF(int IdUsuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = context.UsuarioGetById(IdUsuario).SingleOrDefault(); //FirstOrDefault Es para un solo registro.

                    if (resultQuery != null)
                    {
                        ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis datos

                        usuario.IdUsuario = resultQuery.IdUsuario;
                        usuario.UserName = resultQuery.UserName;
                        usuario.Nombre = resultQuery.UsuarioNombre;
                        usuario.ApellidoPaterno = resultQuery.ApellidoPaterno;
                        usuario.ApellidoMaterno = resultQuery.ApellidoMaterno;
                        usuario.Email = resultQuery.Email;
                        usuario.Passwrd = resultQuery.Passwrd;
                        usuario.Sexo = resultQuery.Sexo;
                        usuario.Telefono = resultQuery.Telefono;
                        usuario.Celular = resultQuery.Celular;
                        usuario.FechaNacimiento = resultQuery.FechaNacimiento.ToString();
                        usuario.CURP = resultQuery.CURP;

                        usuario.Rol = new MLRol();
                        usuario.Rol.IdRol = resultQuery.IdRol.Value;
                        usuario.Rol.Nombre = resultQuery.RolNombre;

                        result.Object = usuario; //Envio mi objeto a mi modelo Resultado
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                        Console.WriteLine("No se encontaro el registro en la Base de Datos");
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo
        public static ML.Resultado AddSPEF(ML.MLUsuario usuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = context.UsuarioAdd(usuario.UserName, usuario.Nombre, usuario.ApellidoPaterno, usuario.ApellidoMaterno,
                        usuario.Email, usuario.Passwrd,
                        usuario.Sexo, usuario.Telefono, usuario.Celular,
                        usuario.FechaNacimiento, usuario.CURP, usuario.Rol.IdRol);

                    if (resultQuery > 0)
                    {
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo
        public static ML.Resultado UpdateSPEF(ML.MLUsuario usuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = context.UsuarioUpdate(usuario.IdUsuario, usuario.UserName, usuario.Nombre, usuario.ApellidoPaterno, usuario.ApellidoMaterno,
                        usuario.Email, usuario.Passwrd, usuario.Sexo, usuario.Telefono, usuario.Celular, usuario.FechaNacimiento, usuario.CURP, usuario.Rol.IdRol);

                    if (resultQuery >= 1)
                    {
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//
        public static ML.Resultado DeleteSPEF(int IdUsuario)
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = context.UsuarioDelete(IdUsuario);

                    if (resultQuery >= 1)
                    {
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//

        #endregion

        #region MÉTODOS DE ENTITY FRAMEWORK | LINQ

        /************************ MÉTODOS DE ENTITY FRAMEWORK | LINQ ************************/
        public static ML.Resultado GetAllLINQ()
        {
            ML.Resultado result = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = (from usuarioBD in context.Usuarios

                                       select new
                                       {
                                           usuarioBD.IdUsuario,
                                           usuarioBD.UserName,
                                           usuarioBD.Nombre,
                                           usuarioBD.ApellidoPaterno,
                                           usuarioBD.ApellidoMaterno,
                                           usuarioBD.Email,
                                           usuarioBD.Passwrd,
                                           usuarioBD.Sexo,
                                           usuarioBD.Telefono,
                                           usuarioBD.Celular,
                                           usuarioBD.FechaNacimiento,
                                           usuarioBD.CURP,
                                           usuarioBD.IdRol,
                                       });

                    if (resultQuery != null)
                    {
                        result.Objects = new List<object>();

                        foreach (var usuarioBD in resultQuery)
                        {
                            ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis datos

                            usuario.IdUsuario = usuarioBD.IdUsuario;
                            usuario.UserName = usuarioBD.UserName;
                            usuario.Nombre = usuarioBD.Nombre;
                            usuario.ApellidoPaterno = usuarioBD.ApellidoPaterno;
                            usuario.ApellidoMaterno = usuarioBD.ApellidoMaterno;
                            usuario.Email = usuarioBD.Email;
                            usuario.Passwrd = usuarioBD.Passwrd;
                            usuario.Sexo = usuarioBD.Sexo;
                            usuario.Telefono = usuarioBD.Telefono;
                            usuario.Celular = usuarioBD.Celular;
                            //usuario.FechaNacimiento = (DateTime)usuarioBD.FechaNacimiento;
                            usuario.CURP = usuarioBD.CURP;

                            usuario.Rol = new MLRol();
                            usuario.Rol.IdRol = usuarioBD.IdRol.Value;

                            result.Objects.Add(usuario);

                        }//foreach
                        result.Correct = true;
                    }//if
                    else
                    {
                        result.Correct = false;
                        Console.WriteLine("No se encontaron registros en la Base de Datos");
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch

            return result;
        }//metodo

        public static ML.Resultado GetByIdLINQ(int IdUsuario)
        {
            ML.Resultado resultConsultaUser = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = (from usuarioBD in context.Usuarios
                                       join rolDB in context.Rols on usuarioBD.IdRol equals rolDB.IdRol //recupero los roles de mi usuario
                                       where usuarioBD.IdUsuario == IdUsuario
                                       select new
                                       {
                                           usuarioBD.IdUsuario,
                                           usuarioBD.UserName,
                                           NombreUsuario = usuarioBD.Nombre,
                                           usuarioBD.ApellidoPaterno,
                                           usuarioBD.ApellidoMaterno,
                                           usuarioBD.Email,
                                           usuarioBD.Passwrd,
                                           usuarioBD.Sexo,
                                           usuarioBD.Telefono,
                                           usuarioBD.Celular,
                                           usuarioBD.FechaNacimiento,
                                           usuarioBD.CURP,
                                           usuarioBD.IdRol,
                                       }).SingleOrDefault();

                    if (resultQuery != null)
                    {

                        ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia del Modelo que tiene mis datos
                        usuario.Direccion = new ML.MLDireccion(); //Instancie en mi modelo Usuario, mi modelo Direccion

                        usuario.IdUsuario = resultQuery.IdUsuario;
                        usuario.UserName = resultQuery.UserName;
                        usuario.Nombre = resultQuery.NombreUsuario;
                        usuario.ApellidoPaterno = resultQuery.ApellidoPaterno;
                        usuario.ApellidoMaterno = resultQuery.ApellidoMaterno;
                        usuario.Email = resultQuery.Email;
                        usuario.Passwrd = resultQuery.Passwrd;
                        usuario.Sexo = resultQuery.Sexo;
                        usuario.Telefono = resultQuery.Telefono;
                        usuario.Celular = resultQuery.Celular;
                        usuario.FechaNacimiento = resultQuery.FechaNacimiento.ToString();
                        usuario.CURP = resultQuery.CURP;

                        usuario.Rol = new MLRol();
                        usuario.Rol.IdRol = resultQuery.IdRol.Value;

                        resultConsultaUser.Correct = true;

                        //Consulto la direccion de Mi Usuario
                        ML.Resultado resulDireccionByUsuario = BL.BLDireccion.GetByIdUsuario(usuario.IdUsuario);

                        if (resulDireccionByUsuario.Correct)
                        {
                            usuario.Direccion = (ML.MLDireccion)resulDireccionByUsuario.Object; //Unboxing
                        }
                        else
                        {
                            ////Estados

                            usuario.Direccion = new ML.MLDireccion();
                            usuario.Direccion.Colonia = new ML.MLColonia();
                            usuario.Direccion.Colonia.Municipio = new MLMunicipio();
                            usuario.Direccion.Colonia.Municipio.Estado = new MLEstado();
                            //usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstados.Objects;

                            //No tiene direccion y por lo tanto no hace nada.
                        }

                        resultConsultaUser.Object = usuario; //Envio mi objeto a mi modelo Resultado
                    }//if
                    else
                    {
                        resultConsultaUser.Correct = false;
                        Console.WriteLine("No se encontaron registros en la Base de Datos");
                    }//else

                }//using
            }//try
            catch (Exception ex)
            {
                resultConsultaUser.Correct = false;
                resultConsultaUser.ErrorMessage = ex.Message;
            }//catch

            return resultConsultaUser;
        }//metodo
        public static ML.Resultado AddUserEFLINQ(ML.MLUsuario usuario)
        {
            ML.Resultado resultado = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    DLEF.Usuario usuarioDB = new DLEF.Usuario();

                    usuarioDB.UserName = usuario.UserName;
                    usuarioDB.Nombre = usuario.Nombre;
                    usuarioDB.ApellidoPaterno = usuario.ApellidoPaterno;
                    usuarioDB.ApellidoMaterno = usuario.ApellidoMaterno;
                    usuarioDB.Email = usuario.Email;
                    usuarioDB.Passwrd = usuario.Passwrd;
                    usuarioDB.Sexo = usuario.Sexo;
                    usuarioDB.Telefono = usuario.Telefono;
                    usuarioDB.Celular = usuario.Celular;
                    //usuarioDB.FechaNacimiento = usuario.FechaNacimiento;
                    usuarioDB.CURP = usuario.CURP;
                    usuarioDB.IdRol = usuario.Rol.IdRol; //Consola

                    context.Usuarios.Add(usuarioDB);

                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas > 0)
                    {
                        resultado.Correct = true;
                        resultado.Object = usuarioDB.IdUsuario;  //Guardo mi ID dentro de un objeto. boxing
                    }
                    else
                    {
                        resultado.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.Correct = false;
                resultado.ErrorMessage = ex.Message;
            }
            return resultado;
        }//metodo

        public static ML.Resultado UpdateUserEFLINQ(ML.MLUsuario usuario)
        {
            ML.Resultado resultado = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = (from usuarioBD in context.Usuarios
                                       where usuarioBD.IdUsuario == usuario.IdUsuario
                                       select usuarioBD).FirstOrDefault();

                    if (resultQuery != null)
                    {
                        resultQuery.UserName = usuario.UserName;
                        resultQuery.Nombre = usuario.Nombre;
                        resultQuery.ApellidoPaterno = usuario.ApellidoPaterno;
                        resultQuery.ApellidoMaterno = usuario.ApellidoMaterno;
                        resultQuery.Email = usuario.Email;
                        resultQuery.Passwrd = usuario.Passwrd;
                        resultQuery.Sexo = usuario.Sexo;
                        resultQuery.Telefono = usuario.Telefono;
                        resultQuery.Celular = usuario.Celular;
                        //resultQuery.FechaNacimiento = usuario.FechaNacimiento;
                        resultQuery.CURP = usuario.CURP;
                        resultQuery.IdRol = usuario.Rol.IdRol;
                    }
                    else
                    {
                        resultado.Correct = false;

                        resultado.ErrorMessage = "No se encontró el usuario" + usuario.IdUsuario;
                    }

                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas >= 1)
                    {
                        resultado.Correct = true;
                    }
                    else
                    {
                        resultado.Correct = false;
                    }

                }
            }
            catch (Exception ex)
            {
                resultado.Correct = false;
                resultado.ErrorMessage = ex.Message;
            }
            return resultado;
        }//metodo

        public static ML.Resultado DeleteUserEFLINQ(int IdUsuario)
        {
            ML.Resultado result = new ML.Resultado();
            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var resultQuery = (from usuarioBD in context.Usuarios
                                       where usuarioBD.IdUsuario == IdUsuario
                                       select usuarioBD).SingleOrDefault();

                    context.Usuarios.Remove(resultQuery);

                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas >= 1)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }
                }//using
            }//try
            catch (Exception ex)
            {
                Console.ReadKey(); // Esto es más para depuración en consolas, puedes quitarlo
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }//catch
            return result;
        }

        #endregion

        #region MÉTODOS DE MIS APIS

        public static ML.Resultado GetAllAPI()
        {
            ML.Resultado resultUsuario = new ML.Resultado();

            resultUsuario.Objects = new List<Object>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:64734/api/Usuario/");

                var responseTask = client.GetAsync("GetAll");

                responseTask.Wait();

                var result = responseTask.Result;

                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<ML.Resultado>();

                    //ML.Resultado Correct, Object,Objects => JSON, ErrorMessage, Exepcion

                    readTask.Wait();

                    foreach (var resultItem in readTask.Result.Objects)
                    {
                        ML.MLUsuario resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.MLUsuario>(resultItem.ToString());

                        resultUsuario.Objects.Add(resultItemList);

                    }

                    resultUsuario.Correct = true;

                }

            }

            return resultUsuario;

        }
        public static ML.Resultado GetByIdWebAPI(int IdUsuario)
        {
            ML.Resultado resultGetByIDWeb = new ML.Resultado();

            try
            {
                string urlAPI = System.Configuration.ConfigurationManager.AppSettings["URLapi"];

                using (var client = new HttpClient())
                {
                    //client.BaseAddress = new Uri(urlAPI);

                    client.BaseAddress = new Uri("http://localhost:64734/api/Usuario/");
                    var responseTask = client.GetAsync("GetById?IdUsuario=" + IdUsuario);

                    responseTask.Wait();

                    var resultAPI = responseTask.Result;

                    if (resultAPI.IsSuccessStatusCode)
                    {

                        var readTask = resultAPI.Content.ReadAsAsync<ML.Resultado>();

                        readTask.Wait();

                        ML.MLUsuario resultItemList = new ML.MLUsuario();

                        resultItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.MLUsuario>(readTask.Result.Object.ToString());

                        resultGetByIDWeb.Object = resultItemList;

                        resultGetByIDWeb.Correct = true;

                    }
                    else
                    {

                        resultGetByIDWeb.Correct = false;

                        resultGetByIDWeb.ErrorMessage = "No existen registros en la tabla Departamento";

                    }
                }
            }
            catch (Exception ex)
            {
                resultGetByIDWeb.Correct = false;

                resultGetByIDWeb.ErrorMessage = ex.Message;

            }

            return resultGetByIDWeb;
        }

        public static ML.Resultado AddAPI(ML.MLUsuario usuario)
        {
            ML.Resultado resultAddAPI = new ML.Resultado();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:64734/api/Usuario/");

                //HTTP POST
                var postTask = client.PostAsJsonAsync<ML.MLUsuario>("Add", usuario); //Serializar
                postTask.Wait();
                var resultPeticionPost = postTask.Result;

                if (resultPeticionPost.IsSuccessStatusCode)
                {
                    var readTask = resultPeticionPost.Content.ReadAsAsync<ML.Resultado>();
                    readTask.Wait();

                    resultAddAPI.Object = readTask.Result;
                    resultAddAPI.Correct = true;

                }
                else
                {
                    resultAddAPI.Correct = false;
                    resultAddAPI.ErrorMessage = "No existen registros en la tabla Departamento";
                }

            }//using

            return resultAddAPI;
        }

        public static ML.Resultado UpdateAPI(ML.MLUsuario usuario)
        {
            ML.Resultado resultUpdateAPI = new ML.Resultado();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:64734/api/Usuario/");

                //HTTP POST
                var postTask = client.PutAsJsonAsync<ML.MLUsuario>("Update", usuario); //Serializar
                postTask.Wait();
                var resultPeticionPost = postTask.Result;

                if (resultPeticionPost.IsSuccessStatusCode)
                {
                    var readTask = resultPeticionPost.Content.ReadAsAsync<ML.Resultado>();
                    readTask.Wait();

                    resultUpdateAPI.Object = readTask.Result;
                    resultUpdateAPI.Correct = true;

                }
                else
                {
                    resultUpdateAPI.Correct = false;
                    resultUpdateAPI.ErrorMessage = "No existen registros en la tabla Departamento";
                }

            }//using

            return resultUpdateAPI;
        }

        public static ML.Resultado DeleteAPI(int IdUsuario)
        {
            ML.Resultado resultDeleteAPI = new ML.Resultado();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:64734/api/Usuario/");

                //HTTP POST
                var postTask = client.DeleteAsync("Delete?IdUsuario=" + IdUsuario);
                postTask.Wait();
                var resultPeticionPost = postTask.Result;

                if (resultPeticionPost.IsSuccessStatusCode)
                {
                    var readTask = resultPeticionPost.Content.ReadAsAsync<ML.Resultado>();
                    readTask.Wait();

                    resultDeleteAPI.Object = readTask.Result;
                    resultDeleteAPI.Correct = true;

                }
                else
                {
                    resultDeleteAPI.Correct = false;
                    resultDeleteAPI.ErrorMessage = "";
                }

            }//using

            return resultDeleteAPI;
        }
        #endregion
    }//class
}//namespace