using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.modelos
{
    public class PlanoAmortizacao
    {
        public List<Prestacao> Prestacao{ get; set; }
        public Double SaldoDevedor { get; set; }

    }
}
