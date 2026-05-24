using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.modelos
{
    public class Candidatura
    {
        public int Id { get; set; }
        public Munitario Munitario { get; set; }
        public double ValorSolicitado { get; set; }
        public int PrazoMeses { get; set; }
        public EstadosCandidatura Estado { get; set; }
    }
}
