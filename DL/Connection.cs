using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class Connection
    {
        //Primero Referencio la biblioteca System.Configuration
        //Creo mi método que me permite conectarme a la BD
        public static string GetConnection()
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings["MRodriguezProgramacionNCapas"].ToString();
        }
    }
}
