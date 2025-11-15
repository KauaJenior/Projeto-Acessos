using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Acessos
{
    public class Log
    {
        private DateTime dtAcesso;
        private Usuario usuario;
        private bool tipoAcesso;

        public DateTime DtAcesso { get => dtAcesso; set => dtAcesso = value; }
        public bool TipoAcesso { get => tipoAcesso; set => tipoAcesso = value; }
        internal Usuario Usuario { get => usuario; set => usuario = value; }

        public Log() { }    

        public Log(DateTime dtAcesso, Usuario usuario, bool tipoAcesso)
        {
            DtAcesso = dtAcesso;
            Usuario = usuario;
            TipoAcesso = tipoAcesso;
        }

        public override string ToString()
        {
            string tipo = TipoAcesso ? "Autorizado" : "Negado";
            string nomeUsuario = Usuario != null ? $"{Usuario.Id} - {Usuario.Nome}" : "N/D";
            return $"{dtAcesso:yyyy-MM-dd HH:mm:ss} | {nomeUsuario} | {tipo}";
        }
    }
}
