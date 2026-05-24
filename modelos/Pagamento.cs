using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.modelos
{
    public class Pagamento
    {
        public Prestacao Prestacao { get; set; }
        public DateTime Datapagamento { get; set; }
        public Double ValorPago { get; set; }

    }
}
