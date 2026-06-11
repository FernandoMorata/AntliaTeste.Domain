using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using AntliaTeste.Domain.Entities;
using AntliaTeste.Domain.Interface;
using AntliaTeste.Domain.Common;

namespace AntliaTeste.Business.Services
{
    public class MovimentoManualService
    {
        private readonly IMovimentoManualRepository _repository;

        public MovimentoManualService(IMovimentoManualRepository repository)
        {
            _repository = repository;
        }

        public async Task<DataTable> ObterMovimentacao()
        {
            return await _repository.ListarMovimentos();
        }

        public async Task<IEnumerable<Produto>> ObterProdutosAtivos()
        {
            return await _repository.ListarProdutosAtivos();
        }

        public async Task<IEnumerable<ProdutoCosif>> ObterProdutoCosif(string codProduto)
        {
            if (string.IsNullOrWhiteSpace(codProduto))
            {
                return new List<ProdutoCosif>();
            }
            return await _repository.ListarProdutoCosif(codProduto);
        }

        public async Task<ResultadoOperation> ProcessarInclusaoMovimento(MovimentoManual movimento)
        {
            if (movimento.DatMes < 1 || movimento.DatMes > 12)
                return ResultadoOperation.Falha("O mês informado deve estar entre 1 e 12.");

            if (movimento.DatAno < 1900 || movimento.DatAno > DateTime.Now.Year + 1)
                return ResultadoOperation.Falha("O ano informado é inválido.");

            if(movimento.CodProduto is null)
            {
                return ResultadoOperation.Falha("Selecione um produto.");
            }

            if (movimento.CodCosif is null)
            {
                return ResultadoOperation.Falha("Selecione um Cosif.");
            }

            if (movimento.ValValor <= 0)
                return ResultadoOperation.Falha("O valor do movimento deve ser maior que zero.");

            if (string.IsNullOrWhiteSpace(movimento.DesDescricao))
                return ResultadoOperation.Falha("A descrição do lançamento é obrigatória.");


            int proximoLancamento = await _repository.ObterProximoLancamento(movimento.DatMes, movimento.DatAno);
            movimento.NumLancamento = proximoLancamento;


            movimento.DatMovimento = DateTime.Now;


            movimento.CodUsuario = "TESTE_DEV";


            await _repository.InserirMovimento(movimento);

            return ResultadoOperation.Sucesso();
        }
    }
}
