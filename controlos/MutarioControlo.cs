using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SGMI_Sistema_de_Gestão_de_Microcredito.modelos;

namespace SGMI_Sistema_de_Gestão_de_Microcredito.controlos
{
    public class MutarioControlo
    {
        private List<Munitario> munitarios = new();
        public void Adicionar (Munitario m)
        {  
            munitarios.Add(m);
        }
        public List<Munitario> Listar ( ) 
        {
            return munitarios;
        }
    }
}
