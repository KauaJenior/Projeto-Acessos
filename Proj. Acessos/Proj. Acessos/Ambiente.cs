using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Proj.Acessos
{
    public class Ambiente
    {
        private int id;
        private string nome;


        private Queue<Log> logs = new Queue<Log>();
        public IReadOnlyCollection<Log> Logs => logs;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
     
        public Ambiente() { }

        public Ambiente(int id, string nome)
        {
            Id = id;
            Nome = nome;    
        }

        public void registrarLog(Log log)
        {
            if (Logs == null) return;
            
            logs.Enqueue(log);

            while(Logs.Count > 100)
            {
                logs.Dequeue();
            }
        }

        public override string ToString()
        {
            return $"{Id} - {Nome} - Logs: {logs.Count}";
        }
        public override bool Equals(object obj)
        {
            if(obj is Ambiente a) return a.Id == Id;
            return false;
        }

        public override int GetHashCode() => Id.GetHashCode();
    }
}
