using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class MLColonia
    {
        public int IdColonia { get; set; }

        public string Nombre { get; set; }

        public string CodigoPostal { get; set; }

        public ML.MLMunicipio Municipio { get; set; }

        public List<object> Colonias { get; set; }
    }
}
