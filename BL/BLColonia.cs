using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class BLColonia
    {
        public static ML.Resultado ColoniaGetByIdMunicipio(int IdMunicipio)
        {
            ML.Resultado resultColoniasByIdMunicipio = new ML.Resultado();

            try
            {
                using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
                {
                      var listColoniasByMunicipio = context.ColoniaGetByIdMunicipio(IdMunicipio).ToList();

                    if (listColoniasByMunicipio != null)
                    {

                        resultColoniasByIdMunicipio.Objects = new List<object>(); //Inicializo mi lista de objetos

                        foreach(var coloniasDB in listColoniasByMunicipio)
                        {
                            ML.MLColonia colonia = new ML.MLColonia();

                            colonia.IdColonia = coloniasDB.IdColonia;
                            colonia.Nombre = coloniasDB.Nombre;
                            colonia.CodigoPostal = coloniasDB.CodigoPostal;

                            colonia.Municipio = new ML.MLMunicipio(); //Propiedad de Navegación
                            colonia.Municipio.IdMunicipio = coloniasDB.IdMunicipio.Value;

                            resultColoniasByIdMunicipio.Objects.Add(colonia);
                        }

                        resultColoniasByIdMunicipio.Correct = true;
                    }
                    else
                    {
                        resultColoniasByIdMunicipio.Correct = false;
                    }
                }
            }
            catch (Exception ex) 
            {
                resultColoniasByIdMunicipio.Correct = false;
                resultColoniasByIdMunicipio.ErrorMessage = ex.Message;

            }

            return resultColoniasByIdMunicipio;
        }
    }//class
}//namespace
