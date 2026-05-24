using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.modelos
{
    public class Munitario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string BI { get; set; }
        public string Telefone { get; set; }
        public double RendaMensal { get; set; }
        public bool Emcumprimento { get; set; }

    }
}
