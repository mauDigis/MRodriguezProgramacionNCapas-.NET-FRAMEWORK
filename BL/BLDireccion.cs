using DLEF;
using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class BLDireccion
    {
        public static ML.Resultado GetByIdUsuario(int IdUsuario)
        {
            ML.Resultado resultGetDireccionesByIdUsuario = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var queryResult = (from direccionDB in context.Direccions
                                       join coloniaDB in context.Colonias on direccionDB.IdColonia equals coloniaDB.IdColonia //recupero las colonias de mi direccion
                                       join municipioDB in context.Municipios on coloniaDB.IdMunicipio equals municipioDB.IdMunicipio //recupero los municipios de mi colonia
                                       join estadoDB in context.Estadoes on municipioDB.IdEstado equals estadoDB.IdEstado //recupero los estados de mi municipio
                                       where direccionDB.IdUsuario == IdUsuario
                                       select direccionDB).SingleOrDefault();

                    if (queryResult != null)
                    {
                        ML.MLDireccion direccionML = new ML.MLDireccion();

                        direccionML.IdDireccion = queryResult.IdDireccion;
                        direccionML.Calle = queryResult.Calle;
                        direccionML.NumeroInterior = queryResult.NumeroInterior;
                        direccionML.NumeroExterior = queryResult.NumeroExterior;

                        direccionML.Colonia = new ML.MLColonia();
                        direccionML.Colonia.IdColonia = queryResult.IdColonia.Value;

                        direccionML.Colonia.Municipio = new MLMunicipio();
                        direccionML.Colonia.Municipio.IdMunicipio = queryResult.Colonia.IdMunicipio.Value;

                        direccionML.Colonia.Municipio.Estado = new MLEstado();
                        direccionML.Colonia.Municipio.Estado.IdEstado = queryResult.Colonia.Municipio.IdEstado.Value;

                        resultGetDireccionesByIdUsuario.Object = direccionML; //Boxing

                        resultGetDireccionesByIdUsuario.Correct = true;
                    }
                    else
                    {
                        resultGetDireccionesByIdUsuario.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                resultGetDireccionesByIdUsuario.Correct = false;
                resultGetDireccionesByIdUsuario.ErrorMessage = ex.Message;
            }

            return resultGetDireccionesByIdUsuario;
        }

        public static ML.Resultado AddDireccionLINQ(ML.MLUsuario usuario)
        {
            ML.Resultado resultAddDirection = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    DLEF.Direccion direccionBD = new DLEF.Direccion();

                    direccionBD.Calle = usuario.Direccion.Calle;
                    direccionBD.NumeroInterior = usuario.Direccion.NumeroInterior;
                    direccionBD.NumeroExterior = usuario.Direccion.NumeroExterior;
                    direccionBD.IdColonia = usuario.Direccion.Colonia.IdColonia;
                    direccionBD.IdUsuario = usuario.IdUsuario;

                    context.Direccions.Add(direccionBD);

                    int Rowsaffected = context.SaveChanges();

                    if (Rowsaffected > 0)
                    {
                        resultAddDirection.Correct = true;
                    }
                    else
                    {
                        resultAddDirection.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                resultAddDirection.Correct = false;
                resultAddDirection.ErrorMessage = ex.Message;
            }

            return resultAddDirection;
        }

        public static ML.Resultado UpdateDireccionLINQ(ML.MLUsuario usuario)
        {
            ML.Resultado resultUpdateDireccion = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var queryResult = (from direccionBD in context.Direccions
                                       join coloniaBD in context.Colonias on direccionBD.IdColonia equals coloniaBD.IdColonia
                                       join municipioBD in context.Municipios on coloniaBD.IdMunicipio equals municipioBD.IdMunicipio
                                       join estadoBD in context.Estadoes on municipioBD.IdEstado equals estadoBD.IdEstado
                                       where direccionBD.IdDireccion == usuario.Direccion.IdDireccion
                                       select new
                                       {
                                           Direccion = direccionBD,
                                           Colonia = coloniaBD,
                                           Municipio = municipioBD,
                                           Estado = estadoBD
                                       }).SingleOrDefault();

                    //direccionBD).SingleOrDefault();

                    if (queryResult != null)
                    {
                        queryResult.Direccion.Calle = usuario.Direccion.Calle;
                        queryResult.Direccion.NumeroExterior = usuario.Direccion.NumeroExterior;
                        queryResult.Direccion.NumeroInterior = usuario.Direccion.NumeroInterior;
                        queryResult.Direccion.IdColonia = usuario.Direccion.Colonia.IdColonia;
                        queryResult.Direccion.Colonia.IdMunicipio = usuario.Direccion.Colonia.Municipio.IdMunicipio;
                        queryResult.Direccion.Colonia.Municipio.IdEstado = usuario.Direccion.Colonia.Municipio.Estado.IdEstado;
                    }
                    else
                    {
                        resultUpdateDireccion.ErrorMessage = "No se encontro la dirección";
                    }

                    int rowsAffected = context.SaveChanges();

                    if (rowsAffected > 0)
                    {
                        resultUpdateDireccion.Correct = true;
                    }
                    else
                    {
                        resultUpdateDireccion.Correct = false;
                    }
                }

            }
            catch (Exception ex)
            {
                resultUpdateDireccion.Correct = false;
                resultUpdateDireccion.ErrorMessage = ex.Message;

            }

            return resultUpdateDireccion;
        }

        public static ML.Resultado DeleteDireccionLINQ(int IdUsuario)
        {
            ML.Resultado resultDeleteDireccion = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var queryResult = (from direccionBD in context.Direccions
                                       where direccionBD.Usuario.IdUsuario == IdUsuario
                                       select direccionBD).ToList();

                    if (queryResult.Count > 0)
                    {
                        foreach (DLEF.Direccion direccionesOBJ in queryResult)
                        {
                            direccionesOBJ.IdUsuario = IdUsuario;

                            context.Direccions.Remove(direccionesOBJ);
                        }

                        int rowsAffected = context.SaveChanges();

                        if (rowsAffected > 0)
                        {
                            resultDeleteDireccion.Correct = true;
                        }
                        else
                        {
                            resultDeleteDireccion.Correct = false;
                        }

                        //Consulto a mi usuario y le mando el objeto a mi resultDeleteDireccion


                    }
                    else
                    {
                        resultDeleteDireccion.Correct = true;
                    }
                }
            }
            catch (Exception ex)
            {
                resultDeleteDireccion.Correct = false;
                resultDeleteDireccion.ErrorMessage = ex.Message;
            }

            return resultDeleteDireccion;
        }
    }//class
}//namespace
