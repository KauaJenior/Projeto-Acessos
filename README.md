# 🔐 Sistema de Controle de Acessos (Projetos Acessos)

## 📌 Descrição Geral

Este projeto implementa um **sistema de controle de acessos** utilizando C# (Console Application).  
O sistema gerencia:

- **Ambientes** (salas, setores, áreas restritas)
- **Usuários**
- **Permissões de acesso**
- **Registro de logs de tentativas de acesso**

Cada ambiente possui um dispositivo lógico que **registra até 100 logs**, descartando os mais antigos (FIFO).

O sistema possui um menu interativo para manipulação de usuários, ambientes, permissões e logs.

---

## 🧩 Modelo do Sistema

### **Usuário**
- `id: int`
- `nome: string`
- `ambientes: List<Ambiente>`

Funções:

- `concederPermissao(Ambiente ambiente)`
- `revogarPermissao(Ambiente ambiente)`

> ✔️ Cada usuário só pode ter uma permissão por ambiente.

---

### **Ambiente**
- `id: int`
- `nome: string`
- `logs: Queue<Log>`

Função:

- `registrarLog(Log log)`

> ✔️ Armazena no máximo **100 logs**, removendo os mais antigos automaticamente.

---

### **Log**
- `dtAcesso: DateTime`
- `usuario: Usuario`
- `tipoAcesso: bool`  
  - `true` = acesso autorizado  
  - `false` = acesso negado

---

### **Cadastro**
- `usuarios: List<Usuario>`
- `ambientes: List<Ambiente>`

Funções:

- `adicionarUsuario()`
- `removerUsuario()`
- `pesquisarUsuario()`
- `adicionarAmbiente()`
- `removerAmbiente()`
- `pesquisarAmbiente()`


> ✔️ Um usuário só pode ser removido se não possuir permissões.  
> ✔️ Ao remover um ambiente, todas as permissões relacionadas são revogadas.


