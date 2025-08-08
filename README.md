---

# API de Tarefas (ToDo) em .NET
Uma API REST simples, construída com .NET e C#, para gerenciar uma lista de tarefas (To-Do). Este projeto foi desenvolvido como um exercício prático para solidificar os conceitos fundamentais de desenvolvimento de APIs, incluindo operações de CRUD, interação com banco de dados e estrutura de projetos ASP.NET Core.

## Objetivo do Projeto

O principal objetivo deste repositório é documentar o aprendizado na criação de uma API do zero, abordando:
*   A estrutura de um projeto ASP.NET Core Web API.
*   A implementação completa das operações **CRUD** (Create, Read, Update, Delete).
*   A interação com um banco de dados relacional usando Entity Framework Core.
*   O uso do SQLite como um banco de dados leve e baseado em arquivo, ideal para desenvolvimento e pequenos projetos.

## Funcionalidades

A API permite realizar as seguintes operações em uma lista de tarefas:

*   ✅ Listar todas as tarefas existentes.
*   ✅ Obter uma tarefa específica pelo seu ID.
*   ✅ Criar uma nova tarefa.
*   ✅ Atualizar o título de uma tarefa existente.
*   ✅ Deletar uma tarefa.

## Tecnologias Utilizadas

*   **C#**: Linguagem de programação principal.
*   **.NET**: Plataforma de desenvolvimento.
*   **ASP.NET Core**: Framework para construção de aplicações web e APIs.
*   **Entity Framework Core**: ORM (Mapeador Objeto-Relacional) para facilitar a comunicação com o banco de dados.
*   **SQLite**: Banco de dados SQL embutido, que armazena os dados em um único arquivo (`meubanco.db`) no próprio projeto.

## Como Executar o Projeto

Siga os passos abaixo para rodar a aplicação em seu ambiente local.

### Pré-requisitos

*   .NET SDK (versão 6.0 ou superior).
*   Um cliente de API como [Postman](https://www.postman.com/) ou [Insomnia](https://insomnia.rest/) para testar os endpoints.

### Passos

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/RaulOliveiraG/ToDo-CRUD.git
    ```

2.  **Navegue até a pasta do projeto:**
    ```bash
    cd ToDo-CRUD
    ```

3.  **Crie o banco de dados com Entity Framework Core Migrations:**
    *Este passo é crucial!* Ele lê o código e cria o arquivo de banco de dados `meubanco.db` com a tabela `ToDos`.
    ```bash
    # Adiciona a primeira migração (cria as "instruções")
    dotnet ef migrations add InitialCreate

    # Aplica as instruções ao banco de dados (cria o arquivo e a tabela)
    dotnet ef database update
    ```

4.  **Execute a aplicação:**
    Use o comando `watch` para que o servidor reinicie automaticamente a cada alteração no código.
    ```bash
    dotnet watch run
    ```

5.  **Pronto!** A API estará rodando, geralmente no endereço `http://localhost:5126`. Agora você pode usar seu cliente de API para fazer requisições.

## Endpoints da API

A rota base para todos os endpoints é `/v1`.

| Funcionalidade | Verbo HTTP | Rota | Corpo da Requisição (Exemplo) | Resposta de Sucesso |
| :--- | :--- | :--- | :--- | :--- |
| **Listar todas as tarefas** | `GET` | `/v1/todos` | (Nenhum) | `200 OK` com uma lista de tarefas. |
| **Obter tarefa por ID** | `GET` | `/v1/todos/{id}` | (Nenhum) | `200 OK` com a tarefa encontrada. |
| **Criar nova tarefa** | `POST` | `/v1/todos` | `{ "title": "Estudar .NET" }` | `201 Created` com a tarefa recém-criada. |
| **Atualizar tarefa** | `PUT` | `/v1/todos/{id}` | `{ "title": "Estudar .NET e EF Core" }` | `200 OK` com a tarefa atualizada. |
| **Deletar tarefa** | `DELETE` | `/v1/todos/{id}` | (Nenhum) | `200 OK` com uma mensagem de sucesso. |
