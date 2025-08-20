using DLEF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class BLEstado
    {
        public static ML.Resultado GetAllSP()
        {
            ML.Resultado resultGetAllEstado = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var listaEstados = context.EstadoGetAll().ToList();

                    if (listaEstados.Count > 0)
                    {
                        resultGetAllEstado.Objects = new List<object>(); //Inicializo una lista

                        foreach (var estadoDBObj in listaEstados) //De mi listaEstados va pasando a estadoDB cada uno de mis estados.
                        {
                            ML.MLEstado estados = new ML.MLEstado(); //Instancia de mi modelo

                            estados.IdEstado = estadoDBObj.IdEstado;
                            estados.Nombre   = estadoDBObj.Nombre;

                            resultGetAllEstado.Objects.Add(estados);

                        }//foreach
                        resultGetAllEstado.Correct = true;
                    }
                    else
                    {
                        resultGetAllEstado.Correct = false;
                        Console.WriteLine("No se encontaron registros en la Base de Datos");
                    }//if
                }//using
            }
            catch (Exception ex)
            {
                resultGetAllEstado.Correct = false;
                resultGetAllEstado.ErrorMessage = ex.Message;
            }


            return resultGetAllEstado;
        }


    }//class
}//homespace
