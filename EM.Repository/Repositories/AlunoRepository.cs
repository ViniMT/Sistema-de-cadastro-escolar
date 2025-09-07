using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using EM.Domain.Models;
using Microsoft.Data.Sqlite;

namespace EM.Repository.Repositories
{
    public class AlunoRepository : RespositoryAbstrato<Aluno>, IDisposable
    {
        private readonly string _connectionString;
        private readonly SqliteConnection _connection;

        public AlunoRepository(string connectionString)
        {
            _connectionString = connectionString;
            _connection = new SqliteConnection(_connectionString);
            _connection.Open();
            EnsureTable();
        }

        private void EnsureTable()
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Aluno (
    Matricula INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT NOT NULL,
    CPF TEXT NULL,
    Nascimento TEXT NOT NULL,
    Sexo INTEGER NOT NULL
);";
            cmd.ExecuteNonQuery();
        }

        public override void Add(Aluno objeto)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Aluno (Nome, CPF, Nascimento, Sexo) VALUES (@nome, @cpf, @nascimento, @sexo); SELECT last_insert_rowid();";
            cmd.Parameters.Add(new SqliteParameter("@nome", DbType.String) { Value = objeto.Nome });
            cmd.Parameters.Add(new SqliteParameter("@cpf", DbType.String) { Value = (object?)objeto.CPF ?? DBNull.Value });
            cmd.Parameters.Add(new SqliteParameter("@nascimento", DbType.String) { Value = objeto.Nascimento.ToString("o") });
            cmd.Parameters.Add(new SqliteParameter("@sexo", DbType.Int32) { Value = (int)objeto.Sexo });
            var id = (long)cmd.ExecuteScalar();
            objeto.Matricula = (int)id;
        }

        public override void Remove(Aluno objeto)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Aluno WHERE Matricula = @matricula";
            cmd.Parameters.Add(new SqliteParameter("@matricula", DbType.Int32) { Value = objeto.Matricula });
            cmd.ExecuteNonQuery();
        }

        public override void Update(Aluno objeto)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "UPDATE Aluno SET Nome=@nome, CPF=@cpf, Nascimento=@nascimento, Sexo=@sexo WHERE Matricula=@matricula";
            cmd.Parameters.Add(new SqliteParameter("@nome", DbType.String) { Value = objeto.Nome });
            cmd.Parameters.Add(new SqliteParameter("@cpf", DbType.String) { Value = (object?)objeto.CPF ?? DBNull.Value });
            cmd.Parameters.Add(new SqliteParameter("@nascimento", DbType.String) { Value = objeto.Nascimento.ToString("o") });
            cmd.Parameters.Add(new SqliteParameter("@sexo", DbType.Int32) { Value = (int)objeto.Sexo });
            cmd.Parameters.Add(new SqliteParameter("@matricula", DbType.Int32) { Value = objeto.Matricula });
            cmd.ExecuteNonQuery();
        }

        public override IEnumerable<Aluno> GetAll()
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT Matricula, Nome, CPF, Nascimento, Sexo FROM Aluno ORDER BY Matricula";
            using var reader = cmd.ExecuteReader();
            var list = new List<Aluno>();
            while (reader.Read())
            {
                list.Add(Map(reader));
            }
            return list;
        }

        public override IEnumerable<Aluno> Get(Expression<Func<Aluno, bool>> predicate)
        {
            // For simplicity this method will fetch all and apply the predicate in memory.
            var all = GetAll().AsQueryable();
            var compiled = predicate.Compile();
            return all.Where(compiled).ToList();
        }

        private Aluno Map(DbDataReader reader)
        {
            return new Aluno
            {
                Matricula = reader.GetInt32(0),
                Nome = reader.GetString(1),
                CPF = reader.IsDBNull(2) ? null : reader.GetString(2),
                Nascimento = DateTime.Parse(reader.GetString(3)),
                Sexo = (EnumeradorSexo)reader.GetInt32(4)
            };
        }

        public Aluno? GetByMatricula(int matricula)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT Matricula, Nome, CPF, Nascimento, Sexo FROM Aluno WHERE Matricula=@m";
            cmd.Parameters.Add(new SqliteParameter("@m", DbType.Int32) { Value = matricula });
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return Map(reader);
            }
            return null;
        }

        public Aluno? GetByContendoNoNome(string parteDoNome)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT Matricula, Nome, CPF, Nascimento, Sexo FROM Aluno WHERE Nome LIKE @p LIMIT 1";
            cmd.Parameters.Add(new SqliteParameter("@p", DbType.String) { Value = "%" + parteDoNome + "%" });
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return Map(reader);
            }
            return null;
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
