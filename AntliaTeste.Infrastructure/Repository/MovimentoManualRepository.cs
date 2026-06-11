using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using AntliaTeste.Domain.Entities;
using AntliaTeste.Domain.Interface;
using AntliaTeste.Domain.Enum;

namespace AntliaTeste.Infrastructure.Repository
{
    public class MovimentoManualRepository : IMovimentoManualRepository
    {
        private readonly string _connectionString;

        public MovimentoManualRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<DataTable> ListarMovimentos()
        {
            var dataTable = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("PRC_LISTAR_MOVIMENTOS_MANUAIS", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    await conn.OpenAsync();
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        public async Task<int> ObterProximoLancamento(int mes, int ano)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = @"   SELECT ISNULL(MAX(NUM_LANCAMENTO),0) + 1
                                    FROM MOVIMENTO_MANUAL
                                    WHERE DAT_MES = @Mes AND DAT_ANO = @Ano";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Mes", mes);
                    cmd.Parameters.AddWithValue("@Ano", ano);

                    await conn.OpenAsync();
                    var result = await cmd.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
        }
        public async Task InserirMovimento(MovimentoManual movimento)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO MOVIMENTO_MANUAL
                                (DAT_MES, DAT_ANO, NUM_LANCAMENTO, COD_PRODUTO, COD_COSIF, VAL_VALOR, DES_DESCRICAO, DAT_MOVIMENTO, COD_USUARIO)
                                VALUES
                                (@Mes, @Ano, @Lancamento, @CodProduto, @CodCosif, @Valor, @Descricao, @DatMovimento, @CodUsuario)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Mes", movimento.DatMes);
                    cmd.Parameters.AddWithValue("@Ano", movimento.DatAno);
                    cmd.Parameters.AddWithValue("@Lancamento", movimento.NumLancamento);
                    cmd.Parameters.AddWithValue("@CodProduto", movimento.CodProduto);
                    cmd.Parameters.AddWithValue("@CodCosif", movimento.CodCosif);
                    cmd.Parameters.AddWithValue("@Valor", movimento.ValValor);
                    cmd.Parameters.AddWithValue("@Descricao", movimento.DesDescricao);
                    cmd.Parameters.AddWithValue("@DatMovimento", movimento.DatMovimento);
                    cmd.Parameters.AddWithValue("@CodUsuario", movimento.CodUsuario);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }

            }
        }

        public async Task<IEnumerable<Produto>> ListarProdutosAtivos()
        {
            var produtos = new List<Produto>();

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT COD_PRODUTO, DES_PRODUTO FROM PRODUTO WHERE STA_STATUS = " + (int)StatusEnum.Ativo;

                using (var cmd = new SqlCommand(query, conn))
                {
                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            produtos.Add(new Produto
                            {
                                CodProduto = reader["COD_PRODUTO"].ToString(),
                                DesDescricao = reader["DES_PRODUTO"].ToString()
                            });
                        }
                    }
                }
            }
            return produtos;
        }
        public async Task<IEnumerable<ProdutoCosif>> ListarProdutoCosif(string codProduto)
        {
            var cosif = new List<ProdutoCosif>();

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = @"   SELECT COD_PRODUTO, COD_COSIF, COD_CLASSIFICACAO
                                    FROM PRODUTO_COSIF
                                    WHERE COD_PRODUTO = @codProduto AND STA_STATUS = " + (int)StatusEnum.Ativo;

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@codProduto", codProduto);

                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            cosif.Add(new ProdutoCosif
                            {
                                CodProduto = reader["COD_PRODUTO"].ToString(),
                                CodCosif = reader["COD_COSIF"].ToString(),
                                CodClassificacao = reader["COD_CLASSIFICACAO"].ToString()
                            });
                        }
                    }

                }
            }
            return cosif;
        }
    }
}

