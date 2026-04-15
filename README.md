# BancoSimples

Sistema bancário desenvolvido com ASP.NET Core MVC, Oracle Database e PL/SQL.

O projeto simula operações bancárias reais, permitindo cadastro de clientes, abertura de contas, depósitos, saques, transferências e consulta de extrato.

---

# Tecnologias Utilizadas

* ASP.NET Core MVC
* C#
* Oracle Database XE
* PL/SQL
* Oracle SQL Developer
* Oracle.ManagedDataAccess.Core
* Bootstrap

---

# Funcionalidades

## Clientes

* Cadastrar cliente
* Listar clientes
* Editar cliente
* Excluir cliente
* Bloquear exclusão de cliente com contas vinculadas

## Contas

* Abrir conta
* Listar contas
* Editar conta
* Excluir conta
* Bloquear exclusão de conta com saldo maior que zero
* Bloquear exclusão de conta com movimentações

## Operações Bancárias

* Depósito
* Saque
* Transferência entre contas
* Consulta de extrato
* Histórico de movimentações

## Dashboard

* Total de clientes
* Total de contas
* Saldo total do sistema
* Total de movimentações

---

# Estrutura do Projeto

```text
BancoSimples.Web
 ┣ Controllers
 ┣ Models
 ┣ Views
 ┣ Services
 ┣ Data
 ┣ Scripts
 ┣ wwwroot
 ┣ Program.cs
 ┗ appsettings.json
```

## Controllers

Responsáveis por receber as requisições da interface e chamar os services.

## Models

Representam entidades e view models do sistema.

## Services

Contêm a lógica de acesso ao banco Oracle e execução das procedures.

## Data

Responsável pela conexão com o banco Oracle.

## Views

Páginas Razor utilizadas pela interface web.

---

# Banco de Dados

O projeto utiliza Oracle Database XE.

## Principais tabelas

* CLIENTES
* CONTAS
* MOVIMENTACOES

## Principais procedures

* PROC_CADASTRAR_CLIENTE
* PROC_ATUALIZAR_CLIENTE
* PROC_EXCLUIR_CLIENTE
* PROC_ABRIR_CONTA
* PROC_ATUALIZAR_CONTA
* PROC_EXCLUIR_CONTA
* PROC_DEPOSITAR
* PROC_SACAR
* PROC_TRANSFERIR

---

# Como Executar o Projeto

## 1. Clonar o repositório

```bash
git clone https://github.com/seu-usuario/BancoSimples.git
```

## 2. Entrar na pasta do projeto

```bash
cd BancoSimples.Web
```

## 3. Instalar dependências

```bash
dotnet restore
```

## 4. Configurar a connection string

No arquivo `appsettings.json`:

```json
"ConnectionStrings": {
  "OracleConnection": "User Id=SYSTEM;Password=SUA_SENHA;Data Source=localhost:1521/XEPDB1;"
}
```

## 5. Rodar o projeto

```bash
dotnet run
```

---

# Regras de Negócio

* Cliente não pode ser excluído se possuir contas vinculadas
* Conta não pode ser excluída se possuir saldo maior que zero
* Conta não pode ser excluída se possuir movimentações
* Saque não pode ser realizado com saldo insuficiente
* Transferência não pode ser realizada sem saldo suficiente
* CPF deve ser único
* Número da conta deve ser único

---

# Melhorias Futuras

* Login e autenticação
* Perfil administrador e cliente
* API REST
* Integração com frontend React
* Relatórios
* Exportação de extrato
* Dashboard mais completo
* Logs de auditoria
* Testes automatizados

---

# Autor

Desenvolvido por Rafael R. Oliveira.

* GitHub: https://github.com/RafaelROliveira
* LinkedIn: https://www.linkedin.com/in/rafaelrodriguesdeoliveira
