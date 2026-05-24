using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.modelos
{
    public class Prestacao
    {
        public int Numero { get; set; }
        public Double Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public bool Paga { get; set; }
    }
}
