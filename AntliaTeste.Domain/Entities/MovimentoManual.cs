using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntliaTeste.Domain.Entities
{
    public class MovimentoManual
    {
        public int DatMes { get; set; }                  // NUMBER -> INT [cite: 142]
        public int DatAno { get; set; }                  // NUMBER -> INT [cite: 142]
        public decimal NumLancamento { get; set; }       // NUMBER(18) -> decimal [cite: 142]
        public string CodProduto { get; set; }           // CHAR(4) [cite: 142]
        public string CodCosif { get; set; }             // CHAR(11) [cite: 142]
        public decimal ValValor { get; set; }            // NUMBER(18,2) -> decimal [cite: 142]
        public string DesDescricao { get; set; }         // VARCHAR(50) [cite: 142]
        public DateTime DatMovimento { get; set; }       // SMALLDATETIME -> DateTime [cite: 142]
        public string CodUsuario { get; set; }           // VARCHAR(15) [cite: 142]
    }
}
