using BancoSimples.Web.Data;
using BancoSimples.Web.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace BancoSimples.Web.Services;

public class ClienteService
{
    private readonly OracleDbContext _db;

    public ClienteService(OracleDbContext db)
    {
        _db = db;
    }

    public void Cadastrar(string nome, string cpf)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_CADASTRAR_CLIENTE", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_NOME", OracleDbType.Varchar2).Value = nome;
        command.Parameters.Add("P_CPF", OracleDbType.Varchar2).Value = cpf;

        command.ExecuteNonQuery();
    }

    public List<Cliente> ListarTodos()
    {
        var clientes = new List<Cliente>();

        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand(@"
            SELECT ID, NOME, CPF, DATA_CRIACAO
            FROM CLIENTES
            ORDER BY ID
        ", connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            clientes.Add(new Cliente
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Cpf = reader.GetString(2),
                DataCriacao = reader.GetDateTime(3)
            });
        }

        return clientes;
    }

    public Cliente? ObterPorId(int id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand(@"
            SELECT ID, NOME, CPF, DATA_CRIACAO
            FROM CLIENTES
            WHERE ID = :id
        ", connection);

        command.Parameters.Add("id", OracleDbType.Int32).Value = id;

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Cliente
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Cpf = reader.GetString(2),
                DataCriacao = reader.GetDateTime(3)
            };
        }

        return null;
    }

    public void Atualizar(int id, string nome, string cpf)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_ATUALIZAR_CLIENTE", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_ID", OracleDbType.Int32).Value = id;
        command.Parameters.Add("P_NOME", OracleDbType.Varchar2).Value = nome;
        command.Parameters.Add("P_CPF", OracleDbType.Varchar2).Value = cpf;

        command.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = new OracleCommand("PROC_EXCLUIR_CLIENTE", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("P_ID", OracleDbType.Int32).Value = id;

        command.ExecuteNonQuery();
    }
}