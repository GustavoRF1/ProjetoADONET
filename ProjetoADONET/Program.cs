using Microsoft.Data.SqlClient;
using ProjetoADONET;
using System.Data;
using System.Data.Common;

var connection = new SqlConnection(DBConnection.GetConnectionString());

var pessoa = new Pessoa("Fabricio", "2", new DateOnly(2001, 5, 13));


#region Create

connection.Open();

var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@nome, @cpf, @dataNascimento);" +
        "SELECT SCOPE_IDENTITY();";

var command = new SqlCommand(sqlInsertPessoa, connection);

command.Parameters.AddWithValue("@nome", pessoa.Nome);
command.Parameters.AddWithValue("@cpf", pessoa.Cpf);
command.Parameters.AddWithValue("@dataNascimento", pessoa.DataNascimento);

int pessoaId = Convert.ToInt32(command.ExecuteScalar());

var telefone = new Telefone("11", "987654321", "Celular", pessoaId);

var sqlInsertTelefone = $"INSERT INTO Telefones (ddd, numero, tipo, pessoaId) VALUES (@ddd, @numero, @tipo, @pessoaId)";

command = new SqlCommand(sqlInsertTelefone, connection);
command.Parameters.AddWithValue("@ddd", telefone.Ddd);
command.Parameters.AddWithValue("@numero", telefone.Numero);
command.Parameters.AddWithValue("@tipo", telefone.Tipo);
command.Parameters.AddWithValue("@pessoaId", telefone.PessoaId);

var endereco = new Endereco("Rua A", 123, "Casa A", "Bairro A", "Cidade A", "SP", "123456", pessoaId);

var sqlInsertEndereco = $"INSERT INTO Enderecos (logradouro, numero, complemento, bairro, cidade, estado, cep, pessoaId)" +
    $"VALUES (@logradouro, @numero, @complemento, @bairro, @cidade, @estado, @cep, @pessoaId)";
command = new SqlCommand(sqlInsertEndereco, connection);
command.Parameters.AddWithValue("@logradouro", endereco.Logradouro);
command.Parameters.AddWithValue("@numero", endereco.Numero);
command.Parameters.AddWithValue("@complemento", endereco.Complemento);
command.Parameters.AddWithValue("@bairro", endereco.Bairro);
command.Parameters.AddWithValue("@cidade", endereco.Cidade);
command.Parameters.AddWithValue("@estado", endereco.Estado);
command.Parameters.AddWithValue("@cep", endereco.Cep);
command.Parameters.AddWithValue("@pessoaId", endereco.PessoaId);

command.ExecuteNonQuery();

connection.Close();
#endregion

# region Read
connection.Open();

var pessoas = new List<Pessoa>();

var sqlSelectPessoas = "SELECT id, nome, cpf, dataNascimento FROM Pessoas";
var cmdSelectPessoas = new SqlCommand(sqlSelectPessoas, connection);
var reader = cmdSelectPessoas.ExecuteReader();

while (reader.Read())
{
    var p = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
    );
    p.setId(reader.GetInt32(0));
    pessoas.Add(p);
}

reader.Close();

foreach (var p in pessoas)
{
    var sqlSelectTelefones = "SELECT ddd, numero, tipo FROM Telefones WHERE pessoaId = @pessoaId";
    var cmdSelectTelefones = new SqlCommand(sqlSelectTelefones, connection);

    cmdSelectTelefones.Parameters.AddWithValue("@pessoaId", p.Id);

    reader = cmdSelectTelefones.ExecuteReader();

    while (reader.Read())
    {
        var tel = new Telefone(
            reader.GetString(0),
            reader.GetString(1),
            reader.GetString(2),
            p.Id
        );

        p.Telefones.Add(tel);
    }

    reader.Close();

    var sqlSelectEnderecos = "SELECT logradouro, numero, complemento, bairro, cidade, estado, cep FROM Enderecos WHERE pessoaId = @pessoaId";
    var cmdSelectEnderecos = new SqlCommand(sqlSelectEnderecos, connection);

    cmdSelectEnderecos.Parameters.AddWithValue("@pessoaId", p.Id);

    reader = cmdSelectEnderecos.ExecuteReader();

    while (reader.Read())
    {
        var end = new Endereco(
            reader.GetString(0),
            reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
            reader.IsDBNull(2) ? null : reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetString(5),
            reader.GetString(6),
            p.Id
            );

        p.Enderecos.Add(end);
    }
    reader.Close();
}

var pessoaInserida = pessoas.First(p => p.Id == pessoaId);

Console.WriteLine(pessoaInserida);

foreach (var t in pessoaInserida.Telefones)
{
    Console.WriteLine(t);
}

Console.WriteLine("\nDeseja adicionar mais um número para essa pessoa? (1 - Sim 2 - Não): ");
int op = int.Parse(Console.ReadLine()!);

if (op == 1)
{
    int opcao = 1;

    while (opcao == 1)
    {
        Console.Write("DDD: ");
        string ddd = Console.ReadLine()!;

        Console.Write("Número: ");
        string numero = Console.ReadLine()!;

        Console.Write("Tipo: ");
        string tipo = Console.ReadLine()!;

        string sqlInsertOutroTelefone = @"
            INSERT INTO Telefones (ddd, numero, tipo, pessoaId)
            VALUES (@ddd, @numero, @tipo, @pessoaId)
        ";

        using (var cmd = new SqlCommand(sqlInsertOutroTelefone, connection))
        {
            cmd.Parameters.AddWithValue("@ddd", ddd);
            cmd.Parameters.AddWithValue("@numero", numero);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.Parameters.AddWithValue("@pessoaId", pessoaId);

            cmd.ExecuteNonQuery();
        }

        Console.Write("\nAdicionar mais um número? (1 - Sim 2 - Não): ");
        opcao = int.Parse(Console.ReadLine()!);
    }

    pessoaInserida.Telefones.Clear();

    string sqlSelectAtualizadoTelefone = "SELECT ddd, numero, tipo FROM Telefones WHERE pessoaId = @pessoaId";
    var cmdSelectAtualAtualizado = new SqlCommand(sqlSelectAtualizadoTelefone, connection);
    cmdSelectAtualAtualizado.Parameters.AddWithValue("@pessoaId", pessoaId);

    reader = cmdSelectAtualAtualizado.ExecuteReader();

    while (reader.Read())
    {
        pessoaInserida.Telefones.Add(
            new Telefone(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                pessoaId
            )
        );
    }

    reader.Close();
}

Console.Clear();

Console.WriteLine(pessoaInserida);
foreach (var t in pessoaInserida.Telefones)
{
    Console.WriteLine(t);
}

foreach (var e in pessoaInserida.Enderecos)
{
    Console.WriteLine(e);
}

Console.WriteLine("\nDeseja adicionar mais um endereço para essa pessoa? (1 - Sim 2 - Não): ");
op = int.Parse(Console.ReadLine()!);

if (op == 1)
{
    int opcao = 1;
    while (opcao == 1)
    {
        Console.Write("Logradouro: ");
        string logradouro = Console.ReadLine()!;
        Console.Write("Número: ");
        string numeroStr = Console.ReadLine()!;
        int? numero = string.IsNullOrWhiteSpace(numeroStr) ? null : int.Parse(numeroStr);
        Console.Write("Complemento: ");
        string complemento = Console.ReadLine();
        complemento = string.IsNullOrWhiteSpace(complemento) ? null : complemento;
        Console.Write("Bairro: ");
        string bairro = Console.ReadLine()!;
        Console.Write("Cidade: ");
        string cidade = Console.ReadLine()!;
        Console.Write("Estado: ");
        string estado = Console.ReadLine()!;
        Console.Write("CEP: ");
        string cep = Console.ReadLine()!;
        string sqlInsertOutroEndereco = @"
            INSERT INTO Enderecos (logradouro, numero, complemento, bairro, cidade, estado, cep, pessoaId)
            VALUES (@logradouro, @numero, @complemento, @bairro, @cidade, @estado, @cep, @pessoaId)
        ";
        using (var cmd = new SqlCommand(sqlInsertOutroEndereco, connection))
        {
            cmd.Parameters.AddWithValue("@logradouro", logradouro);
            cmd.Parameters.AddWithValue("@numero", numero.HasValue ? numero.Value : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@complemento", complemento ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@bairro", bairro);
            cmd.Parameters.AddWithValue("@cidade", cidade);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@cep", cep);
            cmd.Parameters.AddWithValue("@pessoaId", pessoaId);
            cmd.ExecuteNonQuery();
        }
        Console.Write("\nDeseja adicionar mais um endereço para essa pessoa? (1 - Sim 2 - Não): ");
        opcao = int.Parse(Console.ReadLine()!);
    }

    pessoaInserida.Enderecos.Clear();

    string sqlSelectAtualizadoEndereco = "SELECT logradouro, numero, complemento, bairro, cidade, estado, cep FROM Enderecos WHERE pessoaId = @pessoaId";
    var cmdSelectAtualAtualizadoEndereco = new SqlCommand(sqlSelectAtualizadoEndereco, connection);
    cmdSelectAtualAtualizadoEndereco.Parameters.AddWithValue("@pessoaId", pessoaId);

    reader = cmdSelectAtualAtualizadoEndereco.ExecuteReader();

    while (reader.Read())
    {
        pessoaInserida.Enderecos.Add(
            new Endereco(
                reader.GetString(0),
                reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                pessoaId
            )
        );
    }
    reader.Close();
}

Console.Clear();

Console.WriteLine("Lista atual:");

foreach (var p in pessoas)
{
    Console.WriteLine(p);

    foreach (var t in p.Telefones)
    {
        Console.WriteLine(t);
    }
    foreach (var e in p.Enderecos)
    {
        Console.WriteLine(e);
    }
}

connection.Close();
#endregion

#region Update

connection.Open();

var sqlUpdatePessoa = "UPDATE Pessoas SET nome = @nome WHERE id = @id";

command = new SqlCommand(sqlUpdatePessoa, connection);
command.Parameters.AddWithValue("@nome", "Gustavo Freire");
command.Parameters.AddWithValue("@id", 1);

command.ExecuteNonQuery();

var pessoaEscolhida = "SELECT id, nome, cpf, dataNascimento FROM Pessoas WHERE id = @id";

command = new SqlCommand(pessoaEscolhida, connection);
command.Parameters.AddWithValue("@id", 1);

var SqlReader = command.ExecuteReader();

connection.Close();

#endregion

#region Delete

connection.Open();

var sqlDeletePessoa = "DELETE FROM Pessoas WHERE id = @id";

command = new SqlCommand(sqlDeletePessoa, connection);

command.Parameters.AddWithValue("@id", 3);

command.ExecuteNonQuery();

connection.Close();

#endregion