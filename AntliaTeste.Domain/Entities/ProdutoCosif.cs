using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntliaTeste.Domain.Entities
{

    public class ProdutoCosif
    {
        public string CodProduto { get; set; }       // CHAR(4) [cite: 137]
        public string CodCosif { get; set; }         // VARCHAR(11) [cite: 137]
        public string CodClassificacao { get; set; } // CHAR(6) [cite: 137]
        public string StaStatus { get; set; }        // CHAR(1) [cite: 137]
    }

}
