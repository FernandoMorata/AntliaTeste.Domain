using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using AntliaTeste.Domain.Entities;

namespace AntliaTeste.Domain.Interface
{
    public interface IMovimentoManualRepository
    {
        Task<DataTable> ListarMovimentos();
        Task<int> ObterProximoLancamento(int mes, int ano);
        Task InserirMovimento(MovimentoManual movimento);
        Task<IEnumerable<Produto>> ListarProdutosAtivos();
        Task<IEnumerable<ProdutoCosif>> ListarProdutoCosif(string codProduto);
    }
}
