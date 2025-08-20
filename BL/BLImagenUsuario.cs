using DLEF;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class BLImagenUsuario
    {
        public static ML.Resultado AddEFLINQ(ML.MLUsuario usuario) //Agregar imagenes por Usuario a la BD
        {
            ML.Resultado resultado = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    DLEF.ImagenUsuario imagenUsuarioDB = new DLEF.ImagenUsuario();

                    /*
                     * La asignación va de derecha (Trae mis valores) a izquierda (Se asignan a el modelo de EF)
                     * usuario.ImagenUsuario.Imagen -> imagenUsuarioDB.Imagen                                            
                    */

                    imagenUsuarioDB.IdUsuario = usuario.IdUsuario;
                    imagenUsuarioDB.Imagen = usuario.ImagenUsuario.Imagen;
                    imagenUsuarioDB.Nombre = usuario.ImagenUsuario.Nombre;
                    imagenUsuarioDB.Descripcion = usuario.ImagenUsuario.Descripcion;

                    context.ImagenUsuarios.Add(imagenUsuarioDB);

                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas > 0)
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
        public static ML.Resultado GetByIdUsuario(int IdUsuario) //Consulto las imagenes por Usuario
        {
            ML.Resultado resultImagenesByUsuario = new ML.Resultado();

            using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
            {
                try
                {
                    var queryResult = (from imagenUsuarioDB in context.ImagenUsuarios
                                       where imagenUsuarioDB.IdUsuario == IdUsuario
                                       select imagenUsuarioDB).ToList();

                    if (queryResult.Count > 0) //Count -> Cuenta los elementos de la lista
                    {
                        resultImagenesByUsuario.Objects = new List<object>(); //Inicializo una lista de objectos

                        foreach (DLEF.ImagenUsuario imagenUsuarioObj in queryResult)
                        {
                            ML.ImagenUsuario imagenUsuario = new ML.ImagenUsuario();

                            imagenUsuario.IdImagenUsuario = imagenUsuarioObj.IdImagenUsuario.ToString();
                            imagenUsuario.IdUsuario = imagenUsuarioObj.IdUsuario.Value;
                            imagenUsuario.Imagen = imagenUsuarioObj.Imagen;
                            imagenUsuario.Nombre = imagenUsuarioObj.Nombre;
                            imagenUsuario.Descripcion = imagenUsuarioObj.Descripcion;

                            resultImagenesByUsuario.Objects.Add(imagenUsuario);

                        }
                        if (resultImagenesByUsuario != null)
                        {
                            resultImagenesByUsuario.Correct = true;
                        }
                        else
                        {
                            resultImagenesByUsuario.Correct = false;
                        }
                    }
                    else
                    {
                        //No tiene imagenes ese usuario
                    }

                }
                catch (Exception ex)
                {
                    resultImagenesByUsuario.Correct = false;
                    resultImagenesByUsuario.ErrorMessage = ex.Message;
                }
            }

            return resultImagenesByUsuario;
        }//metodo

        public static ML.Resultado DeleteImagenEFLINQ(int IdUsuario) //Elimino TODAS las imagenes por usuario 
        {
            ML.Resultado resultImagenesDelete = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new MRodriguezProgramacionNCapasEntities())
                {
                    var queryResult = (from ImagenesUsuarioDb in context.ImagenUsuarios
                                       where ImagenesUsuarioDb.IdUsuario == IdUsuario
                                       select ImagenesUsuarioDb).ToList();

                    if(queryResult.Count > 0)
                    {
                        foreach (DLEF.ImagenUsuario imagenUsuarioOBJ in queryResult)
                        {
                            imagenUsuarioOBJ.IdUsuario = IdUsuario;

                            context.ImagenUsuarios.Remove(imagenUsuarioOBJ);
                        }

                        int affectedRows = context.SaveChanges();

                        if (affectedRows >= 1)
                        {
                            resultImagenesDelete.Correct = true;
                        }
                        else
                        {
                            resultImagenesDelete.Correct = false;
                        }
                    }
                    else
                    {
                        resultImagenesDelete.Correct = true;
                    }
                }
            }
            catch (Exception ex)
            {
                resultImagenesDelete.Correct = false;
                resultImagenesDelete.ErrorMessage = ex.Message;
            }

            return resultImagenesDelete;
        }//metodo

        public static ML.Resultado DeleteImageById(int IdImagenUsuario) //Elimino 1 imagen
        {
            ML.Resultado resultDeleteByIdImage = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new MRodriguezProgramacionNCapasEntities())
                {
                    var queryResult = (from imagenUsuarioBD in context.ImagenUsuarios
                                       where imagenUsuarioBD.IdImagenUsuario == IdImagenUsuario
                                       select imagenUsuarioBD).SingleOrDefault();

                    context.ImagenUsuarios.Remove(queryResult);

                    int affectedRows = context.SaveChanges();

                    if (affectedRows >= 1)
                    {
                        resultDeleteByIdImage.Correct = true;
                    }
                    else
                    {
                        resultDeleteByIdImage.Correct = false;
                    }

                }

            }
            catch (Exception ex)
            {
                resultDeleteByIdImage.ErrorMessage = ex.Message;
                resultDeleteByIdImage.Correct = false;
            }

            return resultDeleteByIdImage;
        }//metodo

    }//class
}//namespace
