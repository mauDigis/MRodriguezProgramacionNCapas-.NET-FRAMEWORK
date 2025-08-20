using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BL
{
    public class BLMunicipio
    {
        public static ML.Resultado GetByIdEstado(int IdEstado)
        {
            ML.Resultado resultGetByIdEstado = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                    var listaMunicipiosByEstado = context.MunicipioGetByIdEstado(IdEstado).ToList(); //Trae en una lista todos los municipios por estado

                    if (listaMunicipiosByEstado != null)
                    {
                        resultGetByIdEstado.Objects = new List<object>();

                        foreach (var municipioOBJ in listaMunicipiosByEstado)
                        {
                            ML.MLMunicipio municipio = new ML.MLMunicipio(); //Instancia de mi modelo

                            municipio.IdMunicipio = municipioOBJ.IdMunicipio;
                            municipio.Nombre = municipioOBJ.Nombre;

                            municipio.Estado = new ML.MLEstado(); //Instancia de mi propiedad de navegación.
                            municipio.Estado.IdEstado = municipioOBJ.IdEstado.Value;

                            resultGetByIdEstado.Objects.Add(municipio);
                        }

                        resultGetByIdEstado.Correct = true;
                    }
                    else
                    {
                        resultGetByIdEstado.Correct = false;
                    }

                }
            }
            catch (Exception e) 
            {
                resultGetByIdEstado.Correct = false;
                resultGetByIdEstado.ErrorMessage = e.Message;
                resultGetByIdEstado.Ex = e;
            }

            return resultGetByIdEstado;
        }
    }//class
}//namespace
