using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoADONET
{
    public class Pessoa
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Cpf { get; private set; }
        public DateOnly DataNascimento { get; private set; }
        public List<Telefone> Telefones { get; private set; }
        public List<Endereco> Enderecos { get; private set; }

        public Pessoa(string nome, string cpf, DateOnly dataNascimento)
        {
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Telefones = new List<Telefone>();
            Enderecos = new List<Endereco>();
        }

        public void setId(int id)
        {
            Id = id;
        }

        public override string? ToString()
        {
            return $"Id: {Id}\n" +
                $"Nome: {Nome}\n" +
                $"Cpf: {Cpf}\n" +
                $"Data de Nascimento: {DataNascimento}";
        }
    }
}
