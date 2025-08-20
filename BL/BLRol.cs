using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class BLRol
    {
        public static ML.Resultado RolGetAllSPEF()
        {
            ML.Resultado result = new ML.Resultado();

            using (DLEF.MRodriguezProgramacionNCapasEntities context = new DLEF.MRodriguezProgramacionNCapasEntities())
            {
                try
                {
                    var listRoles = (from rolBD in context.Rols
                                     select rolBD).ToList();

                    if (listRoles.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var rolBD in listRoles)
                        {
                           ML.MLRol rol = new ML.MLRol();
                            rol.IdRol =  rolBD.IdRol;  //rolBD. que trae los roles de mi lista asigna el valor a rol.
                            rol.Nombre =  rolBD.Nombre;

                            result.Objects.Add(rol);
                        }

                        result.Correct = true;  
                    }
                }
                catch(Exception ex)
                {
                    result.Correct = false;
                    result.ErrorMessage = ex.Message;
                }
            }

            return result;
        }
    }//class
}//namespace
