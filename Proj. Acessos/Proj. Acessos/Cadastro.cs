using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Acessos
{
    public class Cadastro
    {
        private List<Usuario> usuarios = new List<Usuario>();
        private List<Ambiente> ambientes = new List<Ambiente>();

        public IReadOnlyList<Usuario> Usuarios => usuarios;
        public IReadOnlyList<Ambiente> Ambientes => ambientes;

        public void adicionarUsuario(Usuario usuario) 
        {
            if (usuario == null) return;
            if (!usuarios.Any(u => u.Id == usuario.Id))
                usuarios.Add(usuario);

        }

        public bool removerUsuario(Usuario usuario)
        {
            if (usuario == null) return false;

            var u = pesquisarUsuario(usuario);
            if (u == null) return false;

            if (u.Ambientes != null && u.Ambientes.Count > 0)
                return false; 

            return usuarios.Remove(u);
        }
        public Usuario pesquisarUsuario(Usuario usuario)
        {
            if (usuario == null) return null;
            return usuarios.FirstOrDefault(u => u.Id == usuario.Id);
        }

        public void adicionarAmbiente(Ambiente ambiente)
        {
            if (ambiente == null) return;
            if (!ambientes.Any(a => a.Id == ambiente.Id))
                ambientes.Add(ambiente);
        }

        public bool removerAmbiente(Ambiente ambiente)
        {
            if (ambiente == null) return false;

            var a = pesquisarAmbiente(ambiente);
            if (a == null) return false;

            
            foreach (var u in usuarios)
            {
                
                var paraRemover = u.Ambientes.FindIndex(x => x.Id == a.Id);
                if (paraRemover >= 0)
                {
                    
                    var ambienteExistente = u.Ambientes[paraRemover];
                    u.revogarPermissao(ambienteExistente);
                }
            }

            return ambientes.Remove(a);
        }

        public Ambiente pesquisarAmbiente(Ambiente ambiente)
        {
            if (ambiente == null) return null;
            return ambientes.FirstOrDefault(a => a.Id == ambiente.Id);
        }
    }
}
