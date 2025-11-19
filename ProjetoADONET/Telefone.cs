using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoADONET
{
    public class Telefone
    {
        public int Id { get; private set; }
        public string Ddd { get; private set; }
        public string Numero { get; private set; }
        public string Tipo { get; private set; }
        public int PessoaId { get; private set; }

        public List<Telefone> Telefones { get; private set; } = new List<Telefone>();

        public Telefone(string ddd, string numero, string tipo, int pessoaId)
        {
            Ddd = ddd;
            Numero = numero;
            Tipo = tipo;
            PessoaId = pessoaId;
        }

        public void setId(int id)
        {
            Id = id;
        }

        public override string? ToString()
        {
            return $"DDD: {Ddd}\n" +
                $"Número: {Numero}\n" +
                $"Tipo: {Tipo}\n";
        }
    }
}
