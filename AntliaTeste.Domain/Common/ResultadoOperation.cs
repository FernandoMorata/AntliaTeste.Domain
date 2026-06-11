using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntliaTeste.Domain.Common
{
    public class ResultadoOperation
    {
        public bool EhValido { get; set; }
        public required string Mensagem { get; set; }
        public static ResultadoOperation Sucesso() => new() { EhValido = true, Mensagem = string.Empty };
        
        public static ResultadoOperation Falha(string msg) => new() { EhValido = false, Mensagem = msg };
    }
}
