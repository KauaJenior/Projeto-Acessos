using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Acessos
{
     class Program
    {
            static Cadastro cadastro = new Cadastro();
            static void Main(string[] args)
            {
                SeedSampleData(); // opcional: cria dados iniciais para testes
                int opcao = -1;

                while (opcao != 0)
                {
                    MostrarMenu();
                    opcao = LerInt("Opção: ");

                    Console.WriteLine();
                    switch (opcao)
                    {
                        case 0: break;
                        case 1: CadastrarAmbiente(); break;
                        case 2: ConsultarAmbiente(); break;
                        case 3: ExcluirAmbiente(); break;
                        case 4: CadastrarUsuario(); break;
                        case 5: ConsultarUsuario(); break;
                        case 6: ExcluirUsuario(); break;
                        case 7: ConcederPermissao(); break;
                        case 8: RevogarPermissao(); break;
                        case 9: RegistrarAcesso(); break;
                        case 10: ConsultarLogs(); break;
                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                    Console.WriteLine();
                }
            }

            static void MostrarMenu()
            {
                Console.WriteLine("==== PROJETO ACESSO ====");
                Console.WriteLine("0. Sair");
                Console.WriteLine("1. Cadastrar ambiente");
                Console.WriteLine("2. Consultar ambiente");
                Console.WriteLine("3. Excluir ambiente");
                Console.WriteLine("4. Cadastrar usuario");
                Console.WriteLine("5. Consultar usuario");
                Console.WriteLine("6. Excluir usuario");
                Console.WriteLine("7. Conceder permissão de acesso ao usuario");
                Console.WriteLine("8. Revogar permissão de acesso ao usuario");
                Console.WriteLine("9. Registrar acesso");
                Console.WriteLine("10. Consultar logs de acesso");
                Console.WriteLine("========================");
            }

            static int LerInt(string prompt)
            {
                int v;
                Console.Write(prompt);
                while (!int.TryParse(Console.ReadLine(), out v))
                {
                    Console.Write("Entrada inválida. " + prompt);
                }
                return v;
            }

            static string LerTexto(string prompt)
            {
                Console.Write(prompt);
                return Console.ReadLine();
            }

            static void CadastrarAmbiente()
            {
                int id = LerInt("ID ambiente: ");
                string nome = LerTexto("Nome ambiente: ");

                if (cadastro.pesquisarAmbiente(new Ambiente(id, "")) != null)
                {
                    Console.WriteLine("Ambiente com esse ID já existe.");
                    return;
                }

                cadastro.adicionarAmbiente(new Ambiente(id, nome));
                Console.WriteLine("Ambiente cadastrado.");
            }

            static void ConsultarAmbiente()
            {
                int id = LerInt("ID ambiente: ");
                var a = cadastro.pesquisarAmbiente(new Ambiente(id, ""));
                if (a == null)
                {
                    Console.WriteLine("Ambiente não encontrado.");
                    return;
                }

                Console.WriteLine(a);
                Console.WriteLine("Últimos logs (até 100):");
                foreach (var log in a.Logs)
                {
                    Console.WriteLine(log);
                }
            }

            static void ExcluirAmbiente()
            {
                int id = LerInt("ID ambiente a excluir: ");
                var a = cadastro.pesquisarAmbiente(new Ambiente(id, ""));
                if (a == null)
                {
                    Console.WriteLine("Ambiente não encontrado.");
                    return;
                }

                bool sucesso = cadastro.removerAmbiente(a);
                Console.WriteLine(sucesso ? "Ambiente removido." : "Falha ao remover ambiente.");
            }

            static void CadastrarUsuario()
            {
                int id = LerInt("ID usuario: ");
                string nome = LerTexto("Nome usuario: ");

                if (cadastro.pesquisarUsuario(new Usuario(id, "")) != null)
                {
                    Console.WriteLine("Usuário com esse ID já existe.");
                    return;
                }

                cadastro.adicionarUsuario(new Usuario(id, nome));
                Console.WriteLine("Usuário cadastrado.");
            }

            static void ConsultarUsuario()
            {
                int id = LerInt("ID usuario: ");
                var u = cadastro.pesquisarUsuario(new Usuario(id, ""));
                if (u == null)
                {
                    Console.WriteLine("Usuário não encontrado.");
                    return;
                }

                Console.WriteLine(u);
                if (u.Ambientes.Count > 0)
                {
                    Console.WriteLine("Permissões:");
                    foreach (var amb in u.Ambientes)
                    {
                        Console.WriteLine($"- {amb.Id} - {amb.Nome}");
                    }
                }
                else
                {
                    Console.WriteLine("Este usuário não possui permissões.");
                }
            }

            static void ExcluirUsuario()
            {
                int id = LerInt("ID usuario a excluir: ");
                var u = cadastro.pesquisarUsuario(new Usuario(id, ""));
                if (u == null)
                {
                    Console.WriteLine("Usuário não encontrado.");
                    return;
                }

                bool sucesso = cadastro.removerUsuario(u);
                Console.WriteLine(sucesso ? "Usuário removido." : "Falha ao remover usuário. Verifique se o usuário possui permissões.");
            }

            static void ConcederPermissao()
            {
                int idUsuario = LerInt("ID usuario: ");
                int idAmbiente = LerInt("ID ambiente: ");

                var u = cadastro.pesquisarUsuario(new Usuario(idUsuario, ""));
                var a = cadastro.pesquisarAmbiente(new Ambiente(idAmbiente, ""));

                if (u == null)
                {
                    Console.WriteLine("Usuário não encontrado.");
                    return;
                }
                if (a == null)
                {
                    Console.WriteLine("Ambiente não encontrado.");
                    return;
                }

                bool ok = u.concederPermissao(a);
                Console.WriteLine(ok ? "Permissão concedida." : "Usuário já possui permissão para este ambiente.");
            }

            static void RevogarPermissao()
            {
                int idUsuario = LerInt("ID usuario: ");
                int idAmbiente = LerInt("ID ambiente: ");

                var u = cadastro.pesquisarUsuario(new Usuario(idUsuario, ""));
                var a = cadastro.pesquisarAmbiente(new Ambiente(idAmbiente, ""));

                if (u == null)
                {
                    Console.WriteLine("Usuário não encontrado.");
                    return;
                }
                if (a == null)
                {
                    Console.WriteLine("Ambiente não encontrado.");
                    return;
                }

                bool ok = u.revogarPermissao(a);
                Console.WriteLine(ok ? "Permissão revogada." : "Usuário não possuía permissão para este ambiente.");
            }

            static void RegistrarAcesso()
            {
                int idAmbiente = LerInt("ID ambiente: ");
                int idUsuario = LerInt("ID usuario: ");

                var a = cadastro.pesquisarAmbiente(new Ambiente(idAmbiente, ""));
                var u = cadastro.pesquisarUsuario(new Usuario(idUsuario, ""));

                if (a == null)
                {
                    Console.WriteLine("Ambiente não encontrado.");
                    return;
                }
                if (u == null)
                {
                    Console.WriteLine("Usuário não encontrado.");
                    return;
                }

                // Verifica se usuário possui permissão para o ambiente (por id)
                bool autorizado = u.Ambientes.Any(x => x.Id == a.Id);

                var log = new Log(DateTime.Now, u, autorizado);
                a.registrarLog(log);

                Console.WriteLine(autorizado ? "Acesso autorizado. Log registrado." : "Acesso negado. Tentativa registrada.");
            }

            static void ConsultarLogs()
            {
                int idAmbiente = LerInt("ID ambiente: ");
                var a = cadastro.pesquisarAmbiente(new Ambiente(idAmbiente, ""));
                if (a == null)
                {
                    Console.WriteLine("Ambiente não encontrado.");
                    return;
                }

                Console.WriteLine("Filtro de logs: 0 = Todos, 1 = Autorizados, 2 = Negados");
                int filtro = LerInt("Escolha filtro: ");
                IEnumerable<Log> selecionados = a.Logs;

                switch (filtro)
                {
                    case 1:
                        selecionados = selecionados.Where(l => l.TipoAcesso == true);
                        break;
                    case 2:
                        selecionados = selecionados.Where(l => l.TipoAcesso == false);
                        break;
                    default:
                        selecionados = selecionados;
                        break;
                }

                Console.WriteLine($"Logs do ambiente {a.Id} - {a.Nome}:");
                if (!selecionados.Any())
                {
                    Console.WriteLine("Nenhum log encontrado com o filtro selecionado.");
                    return;
                }

                foreach (var log in selecionados)
                {
                    Console.WriteLine(log);
                }
            }

            
            static void SeedSampleData()
            {
                
                if (cadastro.Ambientes.Count == 0 && cadastro.Usuarios.Count == 0)
                {
                    var amb1 = new Ambiente(1, "Recepção");
                    var amb2 = new Ambiente(2, "Sala de Servidores");
                    var amb3 = new Ambiente(3, "Diretoria");

                    cadastro.adicionarAmbiente(amb1);
                    cadastro.adicionarAmbiente(amb2);
                    cadastro.adicionarAmbiente(amb3);

                    var u1 = new Usuario(1, "Alice");
                    var u2 = new Usuario(2, "Bruno");
                    var u3 = new Usuario(3, "Carla");

                    cadastro.adicionarUsuario(u1);
                    cadastro.adicionarUsuario(u2);
                    cadastro.adicionarUsuario(u3);

                    u1.concederPermissao(amb1);
                    u2.concederPermissao(amb1);
                    u2.concederPermissao(amb2); 

                    // Registra alguns logs
                    amb1.registrarLog(new Log(DateTime.Now.AddMinutes(-30), u1, true));
                    amb1.registrarLog(new Log(DateTime.Now.AddMinutes(-20), u2, true));
                    amb2.registrarLog(new Log(DateTime.Now.AddMinutes(-10), u3, false));
                }
            }
    }
}
