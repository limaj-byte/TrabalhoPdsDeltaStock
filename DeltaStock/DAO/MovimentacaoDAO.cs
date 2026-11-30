using DeltaStock.Configs;
using DeltaStock.Models;
using System.Data;
using MySql.Data.MySqlClient;

namespace DeltaStock.DAO
{
    public class MovimentacaoDAO
    {
        private readonly Conexao _conexao;

        public MovimentacaoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Movimentacao> Listar()
        {
            var lista = new List<Movimentacao>();
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = "SELECT id_mov, data_mov, tipo_mov, quantidade_mov, saldo_anterior_mov, saldo_final_mov, origem_mov, id_documento_mov, motivo_mov FROM Movimentacao ORDER BY data_mov DESC, id_mov DESC";

            using var leitor = comando.ExecuteReader();
            while (leitor.Read())
            {
                lista.Add(Mapear(leitor));
            }

            return lista;
        }

        public Movimentacao? ObterPorId(int id)
        {
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = "SELECT id_mov, data_mov, tipo_mov, quantidade_mov, saldo_anterior_mov, saldo_final_mov, origem_mov, id_documento_mov, motivo_mov FROM Movimentacao WHERE id_mov = @id";
            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();
            return leitor.Read() ? Mapear(leitor) : null;
        }

        public void Inserir(Movimentacao m)
        {
            ArgumentNullException.ThrowIfNull(m);

            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = @"INSERT INTO Movimentacao
                (data_mov, tipo_mov, quantidade_mov, saldo_anterior_mov, saldo_final_mov, origem_mov, id_documento_mov, motivo_mov)
                VALUES (@data, @tipo, @qtd, @saldoAnt, @saldoFin, @origem, @doc, @motivo);";
            AdicionarParametros(comando, m);
            comando.ExecuteNonQuery();
        }

        public void Atualizar(Movimentacao m)
        {
            ArgumentNullException.ThrowIfNull(m);

            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = @"UPDATE Movimentacao SET
                data_mov = @data,
                tipo_mov = @tipo,
                quantidade_mov = @qtd,
                saldo_anterior_mov = @saldoAnt,
                saldo_final_mov = @saldoFin,
                origem_mov = @origem,
                id_documento_mov = @doc,
                motivo_mov = @motivo
                WHERE id_mov = @id;";
            AdicionarParametros(comando, m);
            comando.Parameters.AddWithValue("@id", m.Id);
            comando.ExecuteNonQuery();
        }

        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = "DELETE FROM Movimentacao WHERE id_mov = @id";
            comando.Parameters.AddWithValue("@id", id);
            comando.ExecuteNonQuery();
        }

        private static Movimentacao Mapear(MySqlDataReader leitor) => new()
        {
            Id = leitor.GetInt32("id_mov"),
            Data = leitor.GetDateTime("data_mov"),
            Tipo = leitor.GetString("tipo_mov"),
            Quantidade = leitor.GetInt32("quantidade_mov"),
            SaldoAnterior = leitor.GetInt32("saldo_anterior_mov"),
            SaldoFinal = leitor.GetInt32("saldo_final_mov"),
            Origem = leitor.GetString("origem_mov"),
            Id_documento = DAOHelper.GetString(leitor, "id_documento_mov"),
            Motivo = DAOHelper.GetString(leitor, "motivo_mov")
        };

        private static void AdicionarParametros(MySqlCommand comando, Movimentacao m)
        {
            comando.Parameters.AddWithValue("@data", m.Data);
            comando.Parameters.AddWithValue("@tipo", m.Tipo.Trim());
            comando.Parameters.AddWithValue("@qtd", m.Quantidade);
            comando.Parameters.AddWithValue("@saldoAnt", m.SaldoAnterior);
            comando.Parameters.AddWithValue("@saldoFin", m.SaldoFinal);
            comando.Parameters.AddWithValue("@origem", m.Origem.Trim());
            comando.Parameters.AddWithValue("@doc", string.IsNullOrWhiteSpace(m.Id_documento) ? DBNull.Value : m.Id_documento.Trim());
            comando.Parameters.AddWithValue("@motivo", string.IsNullOrWhiteSpace(m.Motivo) ? DBNull.Value : m.Motivo.Trim());
        }
    }
}