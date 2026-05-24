using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.modelos
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public Munitario Munitario { get; set; }
        public double Valor { get; set; }
        public double TaxaJuru { get; set; }
        public int PrazoMeses { get; set; }
        public PlanoAmortizacao Plano { get; set; }
    }
}
