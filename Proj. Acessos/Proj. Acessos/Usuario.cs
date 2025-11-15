using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Acessos
{
    public class Usuario
    {
        private int id;
        private string nome;
        private List<Ambiente> ambientes;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public List<Ambiente> Ambientes { get => ambientes; set => ambientes = value; }

        public Usuario() { }

        public Usuario(int id, string nome)
        {
            Id = id;
            Nome = nome;
            ambientes = new List<Ambiente>();
        }

        public bool concederPermissao(Ambiente ambiente)
        {
            if( ambiente == null) return false;

            if (Ambientes.Any(a => a.Id == ambiente.Id))
            return false;

            Ambientes.Add(ambiente);
            return true;
        }

        public bool revogarPermissao(Ambiente ambiente)
        {
            if(ambiente == null) return false;

            var existente = Ambientes.FirstOrDefault(a =>  a.Id == ambiente.Id);
            if (existente == null) return false;
            return true;
        }

        public override string ToString()
        {
            return $"{Id} - {Nome} - Permissões: {Ambientes.Count}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Usuario u) return u.Id == Id;
            return false;
        }

        public override int GetHashCode() => Id.GetHashCode();
        
    }
}
