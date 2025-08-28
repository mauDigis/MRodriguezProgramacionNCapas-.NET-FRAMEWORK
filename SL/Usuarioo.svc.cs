using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Usuarioo" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Usuarioo.svc or Usuarioo.svc.cs at the Solution Explorer and start debugging.
    public class Usuarioo : IUsuarioo
    {
        public SL.Result Add(ML.MLUsuario usuario)
        {

            ML.Resultado resultML = BL.BLUsuario.AddSPEF(usuario);

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultML.Correct;
            resultSL.ErrorMessage = resultML.ErrorMessage;
            resultSL.Ex = resultML.Ex;

            return resultSL;
        }

        public SL.Result Update(ML.MLUsuario usuario)
        {
            ML.Resultado resultML = BL.BLUsuario.UpdateSPEF(usuario);

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultML.Correct;
            resultSL.ErrorMessage = resultML.ErrorMessage;
            resultSL.Ex = resultML.Ex;

            return resultSL;
        }

        public SL.Result Delete(int IdUsuario)
        {
            ML.Resultado resultML = BL.BLUsuario.DeleteSPEF(IdUsuario);

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultML.Correct;
            resultSL.ErrorMessage = resultML.ErrorMessage;
            resultSL.Ex = resultML.Ex;

            return resultSL;
        }

        public SL.Result GetAll()
        {
            ML.Resultado resultMLGetAll =  BL.BLUsuario.GetAllSPEF();

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultMLGetAll.Correct;
            resultSL.ErrorMessage = resultMLGetAll.ErrorMessage;
            resultSL.Ex = resultMLGetAll.Ex;
            resultSL.Objects = resultMLGetAll.Objects;

            return resultSL;
        }
        public SL.Result GetById(int IdUsuario)
        {
            ML.Resultado resultMLGetById = BL.BLUsuario.GetByIdSPEF(IdUsuario);

            SL.Result resultSL = new SL.Result();

            resultSL.Correct = resultMLGetById.Correct;
            resultSL.ErrorMessage = resultMLGetById.ErrorMessage;
            resultSL.Ex = resultMLGetById.Ex;
            resultSL.Object = resultMLGetById.Object;

            return resultSL;
        }


    }
}
