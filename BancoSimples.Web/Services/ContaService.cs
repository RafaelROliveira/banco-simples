using BancoSimples.Web.Data;
using Oracle.ManagedDataAccess.Client;
using BancoSimples.Web.Models;
using System.Data;

namespace BancoSimples.Web.Services;

public class ContaService
{
    private readonly OracleDbContext _db;

    public ContaService(OracleDbContext db)
    {
        _db = db;
    }

    public void Depositar(int contaId, decimal valor, string descricao)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_DEPOSITAR", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_CONTA_ID", contaId);
        command.Parameters.Add("P_VALOR", valor);
        command.Parameters.Add("P_DESCRICAO", descricao);

        command.ExecuteNonQuery();
    }

    public void Sacar(int contaId, decimal valor, string descricao)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_SACAR", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_CONTA_ID", contaId);
        command.Parameters.Add("P_VALOR", valor);
        command.Parameters.Add("P_DESCRICAO", descricao);

        command.ExecuteNonQuery();
    }

    public void Transferir(int origemId, int destinoId, decimal valor)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_TRANSFERIR", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_CONTA_ORIGEM", origemId);
        command.Parameters.Add("P_CONTA_DESTINO", destinoId);
        command.Parameters.Add("P_VALOR", valor);

        command.ExecuteNonQuery();
    }

    public void AbrirConta(int clienteId, string numeroConta)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_ABRIR_CONTA", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_CLIENTE_ID", OracleDbType.Int32).Value = clienteId;
        command.Parameters.Add("P_NUMERO_CONTA", OracleDbType.Varchar2).Value = numeroConta;

        command.ExecuteNonQuery();
    }

    public List<Conta> ListarTodas()
    {
        var contas = new List<Conta>();

        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand(@"
            SELECT ID, CLIENTE_ID, NUMERO_CONTA, SALDO, DATA_CRIACAO
            FROM CONTAS
            ORDER BY ID
        ", connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            contas.Add(new Conta
            {
                Id = reader.GetInt32(0),
                ClienteId = reader.GetInt32(1),
                NumeroConta = reader.GetString(2),
                Saldo = reader.GetDecimal(3),
                DataCriacao = reader.GetDateTime(4)
            });
        }

        return contas;
    }

    public List<Movimentacao> ObterExtrato(int contaId)
    {
        var movimentacoes = new List<Movimentacao>();

        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand(@"
        SELECT ID, CONTA_ID, TIPO, VALOR, DESCRICAO, DATA_MOVIMENTACAO
        FROM MOVIMENTACOES
        WHERE CONTA_ID = :contaId
        ORDER BY DATA_MOVIMENTACAO DESC, ID DESC
    ", connection);

        command.Parameters.Add("contaId", OracleDbType.Int32).Value = contaId;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            movimentacoes.Add(new Movimentacao
            {
                Id = reader.GetInt32(0),
                ContaId = reader.GetInt32(1),
                Tipo = reader.GetString(2),
                Valor = reader.GetDecimal(3),
                Descricao = reader.IsDBNull(4) ? null : reader.GetString(4),
                DataMovimentacao = reader.GetDateTime(5)
            });
        }

        return movimentacoes;
    }

    public List<ContaListagemViewModel> ListarComClientes()
    {
        var contas = new List<ContaListagemViewModel>();

        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand(@"
            SELECT
                C.ID,
                C.CLIENTE_ID,
                CL.NOME,
                CL.CPF,
                C.NUMERO_CONTA,
                C.SALDO,
                C.DATA_CRIACAO
            FROM CONTAS C
            INNER JOIN CLIENTES CL ON CL.ID = C.CLIENTE_ID
            ORDER BY C.ID
        ", connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            contas.Add(new ContaListagemViewModel
            {
                Id = reader.GetInt32(0),
                ClienteId = reader.GetInt32(1),
                NomeCliente = reader.GetString(2),
                CpfCliente = reader.GetString(3),
                NumeroConta = reader.GetString(4),
                Saldo = reader.GetDecimal(5),
                DataCriacao = reader.GetDateTime(6),
            });
        }

        return contas;
    }

    public EditarContaViewModel? ObterContaParaEdicao(int id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand(@"
            SELECT
                C.ID,
                C.CLIENTE_ID,
                CL.NOME,
                CL.CPF,
                C.NUMERO_CONTA,
                C.SALDO,
                C.DATA_CRIACAO
            FROM CONTAS C
            INNER JOIN CLIENTES CL ON CL.ID = C.CLIENTE_ID
            WHERE C.ID = :id
        ", connection);

        command.Parameters.Add("id", OracleDbType.Int32).Value = id;

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new EditarContaViewModel
            {
                Id = reader.GetInt32(0),
                ClienteId = reader.GetInt32(1),
                NomeCliente = reader.GetString(2),
                CpfCliente = reader.GetString(3),
                NumeroConta = reader.GetString(4),
                Saldo = reader.GetDecimal(5),
                DataCriacao = reader.GetDateTime(6),
            };
        }

        return null;
    }

    public void AtualizarConta(int id, string numeroConta)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_ATUALIZAR_CONTA", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_ID", OracleDbType.Int32).Value = id;
        command.Parameters.Add("P_NUMERO_CONTA", OracleDbType.Varchar2).Value = numeroConta;

        command.ExecuteNonQuery();
    }

    public void ExcluirConta(int id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_EXCLUIR_CONTA", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_ID", OracleDbType.Int32).Value = id;

        command.ExecuteNonQuery();
    }
}