using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SL_WebAPI.Controllers
{
    [RoutePrefix("api/Usuario")]
    public class UsuarioAPIController : ApiController
    {
        [HttpGet]
        [Route("GetAll")]
        public IHttpActionResult GetAll() 
        {
            ML.Resultado resultGetAllAPI = BL.BLUsuario.GetAllSPEF();

            if (resultGetAllAPI.Correct)
            {
                return Content(HttpStatusCode.OK, resultGetAllAPI);
            }
            else
            {
                return Content(HttpStatusCode.NotAcceptable, "No se encontraron usuarios.");
            }
        }

        [HttpGet]
        [Route("GetById")]
        public IHttpActionResult GetById(int IdUsuario)
        {
            ML.Resultado resultGetByIdAPI = BL.BLUsuario.GetByIdSPEF(IdUsuario);

            if (resultGetByIdAPI.Correct)
            {
                return Content(HttpStatusCode.OK, resultGetByIdAPI);
            }
            else
            {
                return Content(HttpStatusCode.NotAcceptable, "No se encontro el usuario.");
            }
        }


        [HttpPost]
        [Route("Add")]
        public IHttpActionResult Add([FromBody] ML.MLUsuario usuario)
        {
            ML.Resultado resultAddAPI = BL.BLUsuario.AddSPEF(usuario);

            if (resultAddAPI.Correct) 
            {
                return Content(HttpStatusCode.OK, resultAddAPI);
            }
            else
            {
                return Content(HttpStatusCode.NotAcceptable, "Verifica los datos.");
            }

        }

        [HttpPut]
        [Route("Update")]
        public IHttpActionResult Update([FromBody] ML.MLUsuario usuario)
        {
            ML.Resultado resultUpdateAPI = BL.BLUsuario.UpdateSPEF(usuario);

            if (resultUpdateAPI.Correct)
            {
                return Content(HttpStatusCode.OK, resultUpdateAPI);
            }
            else
            {
                return Content(HttpStatusCode.NotAcceptable, "Verifica los datos.");
            }

        }

        [HttpDelete]
        [Route("Delete")]
        public IHttpActionResult Delete(int IdUsuario)
        {
            ML.Resultado resultDeleteAPI = BL.BLUsuario.DeleteSPEF(IdUsuario);

            if (resultDeleteAPI.Correct)
            {
                return Content(HttpStatusCode.OK, resultDeleteAPI);
            }
            else
            {
                return Content(HttpStatusCode.NotAcceptable, "Verifica que el IdUsuario exista.");
            }

        }
    }
}
