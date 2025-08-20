using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ML
{
    public class ImagenUsuario
    {
        public string IdImagenUsuario { get; set; }
        public int IdUsuario { get; set; }
        public byte[] Imagen { get; set; } //byte[] Es un arreglo de bytes
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<object> ImagenesUsuarios { get; set; } //Lista de Objetos de mis Imagenes de los Usuarios

    }//class
}//namespace
