using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntliaTeste.Domain.Entities
{
    
    public class Produto
    {
        public int DatMes { get; set; }                  // INT (Mês)
        public int DatAno { get; set; }                  // INT (Ano)
        public decimal NumLancamento { get; set; }       // NUMERIC(18,0)
        public string CodProduto { get; set; }           // CHAR(4)
        public string CodCosif { get; set; }             // CHAR(11)
        public decimal ValValor { get; set; }            // NUMERIC(18,2)
        public string DesDescricao { get; set; }         // VARCHAR(50)
        public DateTime DatMovimento { get; set; }       // SMALLDATETIME
        public string CodUsuario { get; set; }           // VARCHAR(15)
    }

}
