ApiVeiculos - Teste Prático .NET
Este projeto consiste em uma API REST para cadastro e consulta de veículos, desenvolvida para demonstrar o domínio em padrões de arquitetura, organização de código e tecnologias modernas do ecossistema .NET.

🛠️ Tecnologias e Padrões Utilizados
O projeto foi desenvolvido obrigatoriamente utilizando as seguintes tecnologias: 

.NET 8: Framework principal da aplicação.
ASP.NET Core Web API: Implementada utilizando Controllers.
OpenApi (Swagger): Para documentação e testes da API.
Entity Framework Core: Utilizando o Provider InMemory para persistência de dados.
MediatR: Implementação dos padrões Commands, Queries e Handlers.
FluentValidation: Aplicado para garantir a integridade das regras de negócio e retorno de erros adequados.

🏗️ Arquitetura Obrigatória
A solução segue uma organização em camadas para garantir o desacoplamento e a clareza de responsabilidades: 

WebApi: Camada de entrada contendo os Controllers e configuração do Swagger.
Application: Onde reside a lógica de negócio, incluindo o VeiculoService, Commands, Queries e Validators.
Domain: O núcleo do sistema, contendo as Entidades, Enumeradores e as Interfaces de Repositório.
Infra: Responsável pela implementação do DbContext e dos Repositories.

🚀 Como Executar o Projeto
Certifique-se de ter o SDK do .NET 8 instalado em sua máquina.

Navegue até a pasta raiz da solução via terminal.
Execute o seguinte comando para iniciar a API: 

Bash
dotnet run --project ApiVeiculos.WebApi
O Swagger será aberto automaticamente no seu navegador (geralmente em https://localhost:7XXX/swagger).

📖 Exemplos de Uso
A API disponibiliza operações para cadastrar, atualizar, listar, consultar por Id e remover veículos.

Exemplo de Cadastro (POST)
JSON

{
  "descricao": "Sedan completo com revisões em dia",
  "marca": 3,
  "modelo": "Corolla XEi",
  "opcionais": "Bancos de couro, Câmera de ré",
  "valor": 115000.00
}

Validação e Erros
Caso campos obrigatórios (Id, Descrição, Marca ou Modelo) não sejam enviados corretamente, a API retornará um status HTTP 400 (Bad Request) com as mensagens detalhadas geradas pelo FluentValidation.