using ML;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace PLMVC.Controllers
{
    public class UsuarioController : Controller
    {

        #region VISTA USUARIOS(GETALL)

        /** VISTA USUARIOS (GETALL) **/

        [HttpGet] //Action Verb -> Especifica el tipo de peticion (Get,Post)

        // GET: Usuario
        public ActionResult GetAll() //Action Method -> Es todo mi método.
        {
            ML.MLUsuario usuario = new ML.MLUsuario(); //Instancia de mi modelo Usuario

            //ML.Resultado resultado = BL.BLUsuario.GetAllLINQ();
            //ML.Resultado resultado = BL.BLUsuario.GetAllSPEF();
            ML.Resultado resultado = BL.BLUsuario.GetAllAPI();

            if (resultado.Correct)
            {
                usuario.Usuarios = resultado.Objects;
            }
            else
            {
                ViewBag.Error = resultado.ErrorMessage;
            }

            return View(usuario); //Action Result -> Es el resultado que quiero retornar. (View, RedirectToAction, JsonResult)
        }
        #endregion


        #region SELECT Usuario

        /** FORMULARIO USUARIO **/

            [HttpGet] // GET -> muestra.
        public ActionResult Form(int? IdUsuario, bool? BorrarSesion)  //Este método verifica el IdUsuario, si existe lo consulta.
        {
            ML.MLUsuario usuario = new MLUsuario();

            if (Session["ModelUsuario"] != null)
            {
                usuario = (ML.MLUsuario)Session["ModelUsuario"];

            }
            else
            {
                usuario.Rol = new MLRol();

                usuario.Direccion = new ML.MLDireccion();
                usuario.Direccion.Colonia = new ML.MLColonia();
                usuario.Direccion.Colonia.Municipio = new MLMunicipio();
                usuario.Direccion.Colonia.Municipio.Estado = new MLEstado();
            }

            usuario.ImagenUsuario = new ML.ImagenUsuario(); //Instancia de mi modelo ImagenUsuario para acceder a su propiedad de navegacion

            //Roles
            ML.Resultado resultRoles = new ML.Resultado(); //Instancia de resultado
            resultRoles = BL.BLRol.RolGetAllSPEF(); // Invoco mi metodo RolGetAll

            //Estados
            ML.Resultado resultEstados = new ML.Resultado(); //Instancia de resultado
            resultEstados = BL.BLEstado.GetAllSP(); //Invoco mi metodo GetAll

            if (resultRoles.Correct)
            {
                usuario.Rol.Roles = resultRoles.Objects;  //resultRoles.Objects trae mi lista y se lo asigna a usuario.Rol.Roles unboxing
            }

            if (resultEstados.Correct)
            {
                usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstados.Objects;
            }

            if (BorrarSesion != null)
            {
                //Session Imagenes
                if (BorrarSesion.Value == true)
                {
                    if (Session["ListaImagenes"] != null)
                    {
                        Session["ListaImagenes"] = null;
                    }

                    if (Session["ModelUsuario"] != null)
                    {
                        Session["ModelUsuario"] = null;
                    }


                }
            }

            if (IdUsuario > 0) //Si mi IdUsuario es mayor a 0, lo consulto.
            {
                if (Session["ModelUsuario"] == null)
                {
                    //Get by id
                    //ML.Resultado resultConsultaUsuarios = BL.BLUsuario.GetByIdLINQ(IdUsuario.Value);

                    ML.Resultado resultConsultaUsuarios = BL.BLUsuario.GetByIdWebAPI(IdUsuario.Value);

                    if (resultConsultaUsuarios.Correct)
                    {
                        usuario = (ML.MLUsuario)resultConsultaUsuarios.Object;//Unboxing
                        usuario.Rol.Roles = resultRoles.Objects;  //resultRoles.Objects trae mi lista y se lo asigna a usuario.Rol.Roles //Unboxing

                        ML.MLUsuario usuarioImagenesResult = AddImagen(IdUsuario.Value);
                        usuario.ImagenUsuario = usuarioImagenesResult.ImagenUsuario;

                        usuario.Direccion = new MLDireccion();
                        usuario.Direccion.Colonia = new MLColonia();
                        usuario.Direccion.Colonia.Municipio = new MLMunicipio();
                        usuario.Direccion.Colonia.Municipio.Estado = new MLEstado();
                        usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstados.Objects; //Asigno mis estados unboxing

                        if (usuario.Direccion != null)
                        {
                            //Recupero el Municipio del usuario.
                            ML.Resultado resultMununicipioByEstado = BL.BLMunicipio.GetByIdEstado(usuario.Direccion.Colonia.Municipio.Estado.IdEstado);
                            usuario.Direccion.Colonia.Municipio.Municipios = resultMununicipioByEstado.Objects; //Unboxing

                            //Recupero la colonia del usuario.
                            ML.Resultado resultColoniaByMunicipio = BL.BLColonia.ColoniaGetByIdMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio);
                            usuario.Direccion.Colonia.Colonias = resultColoniaByMunicipio.Objects; //Unboxing
                        }

                    }
                }//if session ModelUsuario
                else
                {
                    //ViewBag.Error = resultConsultaUsuarios.ErrorMessage;

                    ML.MLUsuario usuarioImagenesResult = AddImagen(IdUsuario.Value);
                    usuario.ImagenUsuario = usuarioImagenesResult.ImagenUsuario;

                    if (usuario.Direccion != null)
                    {
                        //Recupero el Municipio del usuario.
                        ML.Resultado resultMununicipioByEstado = BL.BLMunicipio.GetByIdEstado(usuario.Direccion.Colonia.Municipio.Estado.IdEstado);
                        usuario.Direccion.Colonia.Municipio.Municipios = resultMununicipioByEstado.Objects; //Unboxing lleno mis listas de Municipios

                        //Recupero la colonia del usuario.
                        ML.Resultado resultColoniaByMunicipio = BL.BLColonia.ColoniaGetByIdMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio);
                        usuario.Direccion.Colonia.Colonias = resultColoniaByMunicipio.Objects; //Unboxing lleno mis listas de Colonias
                    }


                }//else Session ModelUsuario
            }
            else //Si no, retorno mi vista
            {
                //Recupero el Municipio del usuario.
                ML.Resultado resultMununicipioByEstado = BL.BLMunicipio.GetByIdEstado(usuario.Direccion.Colonia.Municipio.Estado.IdEstado);
                usuario.Direccion.Colonia.Municipio.Municipios = resultMununicipioByEstado.Objects; //Unboxing

                //Recupero la colonia del usuario.
                ML.Resultado resultColoniaByMunicipio = BL.BLColonia.ColoniaGetByIdMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio);
                usuario.Direccion.Colonia.Colonias = resultColoniaByMunicipio.Objects; //Unboxing

            }

            if (Session["ListaImagenes"] != null) //Mi lista de mi session es diferente de null
            {
                List<object> prueba = (Session["ListaImagenes"]) as List<object>; //unboxing
                usuario.ImagenUsuario.ImagenesUsuarios = prueba; //Agrego mi lista de imagenes a mi objeto usuario
            }


            return View(usuario);
        }
        #endregion

        #region CREATE, UPDATE, DELETE Usuario

        [HttpPost] //POST -> Recibir datos, guardar datos.
        public ActionResult Form(ML.MLUsuario usuario, string Action) //Este método agrega y actualiza
        {
            if (Action == "GuardarUsuario")
            {
                if (usuario.IdUsuario == 0) //Si IdUsuario es 0, agrega
                {
                    //ML.Resultado resultAddUser = BL.BLUsuario.AddUserEFLINQ(usuario);

                    ML.Resultado resultAddUser = BL.BLUsuario.AddAPI(usuario);

                    //int IdUsuario = (int)resultAddUser.Object;  //Recupera de mi objeto el IdUsuario unboxing

                    //if (IdUsuario > 0)
                    //{
                    //    //Recuperar mi sesion
                    //    usuario.ImagenUsuario = new ML.ImagenUsuario(); //Instancia de mi modelo ImagenUsuario para acceder a su propiedad de navegacion
                    //    usuario.ImagenUsuario.ImagenesUsuarios = (Session["ListaImagenes"] as List<object>); //Unboxing

                    //    if (usuario.ImagenUsuario.ImagenesUsuarios != null)
                    //    {
                    //        foreach (ML.ImagenUsuario imagenUsuarioObj in usuario.ImagenUsuario.ImagenesUsuarios)
                    //        {

                    //            usuario.ImagenUsuario = imagenUsuarioObj;
                    //            usuario.IdUsuario = IdUsuario;

                    //            ML.Resultado resultInsertImagenUsuario = BL.BLImagenUsuario.AddEFLINQ(usuario);

                    //        }
                    //    }

                    //    usuario.IdUsuario = IdUsuario;

                    //    if (usuario.Direccion.Calle != null && usuario.Direccion.Colonia.IdColonia > 0)
                    //    {
                    //        ML.Resultado resultAddDirection = BL.BLDireccion.AddDireccionLINQ(usuario);
                    //    }
                    //}

                } //if usuario == 0
                else //Si IdUsuario es > 0, actualiza
                {
                    //ML.Resultado resultadoUpdateUser = BL.BLUsuario.UpdateUserEFLINQ(usuario);

                    ML.Resultado resultadoUpdateUser = BL.BLUsuario.UpdateAPI(usuario);

                    if (resultadoUpdateUser.Correct)
                    {
                        //Recuperar mi sesion
                        usuario.ImagenUsuario = new ML.ImagenUsuario(); //Instancia de mi modelo ImagenUsuario para acceder a su propiedad de navegacion
                        usuario.ImagenUsuario.ImagenesUsuarios = (Session["ListaImagenes"] as List<object>); //Unboxing de la lista de mi session

                        if (usuario.ImagenUsuario.ImagenesUsuarios != null) //Si mis imagenes traen datos entra al foreach
                        {
                            foreach (ML.ImagenUsuario imagenUsuarioObj in usuario.ImagenUsuario.ImagenesUsuarios)
                            {
                                // Si recibe "123" lo convierte 123 y es true 
                                // Si recibe "bb0b82e5-ae00-4e91-be4f-20b8737b248d" no lo puede convertir a INT y es False

                                int x; //salida int
                                       //String                         int
                                bool PudoConvertir = int.TryParse(imagenUsuarioObj.IdImagenUsuario, out x);
                                if (PudoConvertir == true)
                                {

                                }
                                else
                                {
                                    imagenUsuarioObj.IdUsuario = usuario.IdUsuario;
                                    usuario.ImagenUsuario = imagenUsuarioObj;
                                    ML.Resultado resultInsertImagenUsuario = BL.BLImagenUsuario.AddEFLINQ(usuario);
                                }

                                /*
                                bool Convertir = int.TryParse(imagenUsuarioObj.IdImagenUsuario, out int variableSalida);

                                if(Convertir == false)
                                {
                                    ML.MLUsuario usuarioML = new MLUsuario();

                                    usuarioML.IdUsuario = imagenUsuarioObj.IdUsuario;
                                    usuarioML.ImagenUsuario = imagenUsuarioObj;

                                    ML.Resultado resultInsertImagenUsuario = BL.BLImagenUsuario.AddEFLINQ(usuarioML);
                                }*/
                            }//foreach
                        }//if lista de imagenesUsuario

                        if (usuario.Direccion != null && usuario.Direccion.IdDireccion > 0) //Si IdDireccion > 0 actualiza
                        {
                            ML.Resultado resultUpdateDireccion = BL.BLDireccion.UpdateDireccionLINQ(usuario);

                        }
                        else
                        {
                            //Agrega la direccion al usuario que no tiene
                            ML.Resultado resultAddDirection = BL.BLDireccion.AddDireccionLINQ(usuario);
                        }
                    }//resultadoUpdateUser
                }///else IdUsuario es > 0, actualiza
            }//if Action GuardarUsuario
            else
            {
                usuario.ImagenUsuario.ImagenesUsuarios = new List<object>(); //Inicializo una lista de objetos

                HttpPostedFileBase imagen = Request.Files["ImageFile"]; //Obtengo mi imagen

                #region ConvertStreamToByte
                if (imagen.ContentLength > 0)
                {
                    MemoryStream target = new MemoryStream();
                    imagen.InputStream.CopyTo(target);
                    byte[] data = target.ToArray();
                    usuario.ImagenUsuario.Imagen = data; //Agrego mi imagen a mi objeto usuario
                    usuario.ImagenUsuario.IdImagenUsuario = Guid.NewGuid().ToString(); //Agrego mi id temporal a mi objeto usuario
                    usuario.ImagenUsuario.Nombre = imagen.FileName; //Agrego el nombre de la imagen a mi objeto usuario

                }
                #endregion

                //Creo mi Session

                if (Session["ListaImagenes"] == null) //Lista vacia
                {
                    usuario.ImagenUsuario.ImagenesUsuarios.Add(usuario.ImagenUsuario); //Agrego mi imagen,id,filename,descripcion a mi lista de ImagenesUsuarios
                }
                else
                {
                    usuario.ImagenUsuario.ImagenesUsuarios = (Session["ListaImagenes"] as List<object>); //Unboxing
                    usuario.ImagenUsuario.ImagenesUsuarios.Add(usuario.ImagenUsuario);
                }

                Session["ListaImagenes"] = usuario.ImagenUsuario.ImagenesUsuarios; //boxing 
                Session["ModelUsuario"] = usuario; //boxing
                return RedirectToAction("Form", new { IdUsuario = usuario.IdUsuario, BorrarSesion = false });

            }//else Action GuardarImagen

            return RedirectToAction("GetAll");
        }//metodo

        //[HttpPost]
        public ActionResult Delete(int IdUsuario)
        {
            ML.Resultado result = new ML.Resultado();

            #region Eliminar Imagenes del Usuario
            ML.Resultado resultDeleteImages = BL.BLImagenUsuario.DeleteImagenEFLINQ(IdUsuario);

            #region Eliminar Direcciones del Usuario
            ML.Resultado resultDeleteDirreccion = BL.BLDireccion.DeleteDireccionLINQ(IdUsuario);
            #endregion

            if (resultDeleteImages.Correct && resultDeleteDirreccion.Correct)
            {
                #region Eliminar Usuario
                //ML.Resultado resultDeleteUserAndImage = BL.BLUsuario.DeleteUserEFLINQ(IdUsuario);

                ML.Resultado resultDeleteUserAndImage = BL.BLUsuario.DeleteAPI(IdUsuario);
                #endregion
            }
            else
            {
                ViewBag.Error = result.ErrorMessage;
            }
            #endregion

            return RedirectToAction("GetAll");
        }

        #region Metodos para los DropDownsList
        public JsonResult MunicipioGetByIdEstado(int IdEstado)  //Recibe el IdEstado de mi DropDownList ddlMunicipio
        {
            ML.Resultado resultMunicipiosByEstado = BL.BLMunicipio.GetByIdEstado(IdEstado);

            return Json(resultMunicipiosByEstado, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ColoniaGetByIdMunicipio(int IdMunicipio) //Recibe el IdMunicipio de mi DropDownList ddlColonia
        {
            ML.Resultado resultColoniasByMunicipio = BL.BLColonia.ColoniaGetByIdMunicipio(IdMunicipio);

            return Json(resultColoniasByMunicipio, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #endregion

        #region Metodos Imagen

        [NonAction]
        public ML.MLUsuario AddImagen(int IdUsuario)
        {
            ML.MLUsuario usuario = new MLUsuario();

            //ImagenesUsuario
            usuario.ImagenUsuario = new ML.ImagenUsuario(); //Instania de mi modelo ImagenUsuario
            ML.Resultado resultImagenes = BL.BLImagenUsuario.GetByIdUsuario(IdUsuario);

            if (Session["ListaImagenes"] != null)
            {
                List<object> list1 = (Session["ListaImagenes"]) as List<object>; //unboxing obtengo mis imagenes de la sesion
                usuario.ImagenUsuario.ImagenesUsuarios = resultImagenes.Objects; //unboxing obtengo mis imagenes de la BD
                List<object> list2 = resultImagenes.Objects; //boxing guardo mis imagenes de la BD en list2

                if (list1 == null)
                {
                    list1 = new List<object>(); // Inizialiso mi lista a count = 0
                }

                ////Operador Ternario -> list 1 es igual a = condicion (list1 es nulla? entonces inicializala) si no dejala como esta.
                //list1 = list1 == null ? list1 = new List<object>() : list1; 

                //list1 = list1 ?? new List<object>();  // operador nulleable , solo valores null

                if (list2 == null)
                {
                    list2 = new List<object>();
                }

                var lista3 = list1.Concat(list2).Distinct().ToList();

                List<ImagenUsuario> list4 = new List<ImagenUsuario>();

                foreach (ML.ImagenUsuario obj in lista3)
                {
                    var obj4 = list4.Find(x => x.IdImagenUsuario == obj.IdImagenUsuario);
                    if (obj4 == null)
                    {
                        list4.Add(obj);
                    }

                }

                Session["ListaImagenes"] = list4.Cast<object>().ToList();
                usuario.ImagenUsuario.ImagenesUsuarios = list4.Cast<object>().ToList();

            }
            else
            {
                usuario.ImagenUsuario.ImagenesUsuarios = resultImagenes.Objects; //unboxing
            }


            if (resultImagenes.Correct)
            {
                ViewBag.Correct = "Se obtuvieron las siguientes imagenes.";
            }
            else
            {
                ViewBag.Error = resultImagenes.ErrorMessage;
            }


            return usuario;
        }

        public ActionResult DeleteImagen(string IdImagenUsuario, int IdUsuario)
        {
            ML.ImagenUsuario imagenUsuario = new ImagenUsuario(); //Instancio mi modelo

            if (Session["ListaImagenes"] != null)
            {
                imagenUsuario.ImagenesUsuarios = (Session["ListaImagenes"] as List<object>);/* Unboxing de mi Lista de objetos lo guardo en mi objeto imagenUsuario.ImagenesUsuarios */

                foreach (ML.ImagenUsuario obj in imagenUsuario.ImagenesUsuarios) //Itero de mi lista de imagenes 
                {
                    if (obj.IdImagenUsuario == IdImagenUsuario) //Si el id de mi lista es igual al del parametro
                    {
                        imagenUsuario.ImagenesUsuarios.Remove(obj); //Lo borra
                        break;                  //Deja de buscar en la lista.
                    }
                }
            }
            else
            {
                ViewBag.Error = "La lista esta vacia, no contiene imagenes";
            }

            int x;

            bool PudoConvertir = int.TryParse(IdImagenUsuario, out x);

            if (PudoConvertir == true)
            {
                BL.BLImagenUsuario.DeleteImageById(Convert.ToInt32(IdImagenUsuario));
            }

            Session["ListaImagenes"] = imagenUsuario.ImagenesUsuarios;

            return RedirectToAction("Form", new { IdUsuario = IdUsuario, BorrarSesion = false });
        }

        #endregion


        public ActionResult DeleteDireccion(int IdUsuario)
        {
            ML.MLUsuario usuario = new MLUsuario();

            #region Eliminar Direcciones del Usuario
            ML.Resultado resultDeleteDirreccion = BL.BLDireccion.DeleteDireccionLINQ(IdUsuario);
            #endregion

            if (Session["ModelUsuario"] != null) 
            {
                Session["ModelUsuario"] = null;
            }
   
            return RedirectToAction("Form", new { IdUsuario = IdUsuario, BorrarSesion = false });

        }
    }//clase
}//namespace