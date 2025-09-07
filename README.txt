ProjetoEM - solução gerada automaticamente

Como abrir:
 - Extraia ProjetoEM.zip
 - Abra ProjetoEM.sln no Visual Studio 2022 Community
 - Restaure pacotes NuGet
 - Execute o projeto EM.Web como aplicação inicial (IIS Express ou Kestrel)

Observações:
 - A camada de persistência usa SQLite via Microsoft.Data.Sqlite (pacote NuGet).
 - Repositório utiliza DbConnection/DbCommand internamente e implementa os métodos solicitados.
 - CPF validado tanto no cliente (JS) quanto no servidor (C#).
 - Campo Sexo exibido como somente leitura (select disabled) conforme solicitado.
 - Não foi usado nenhum ORM.

Se desejar, posso ajustar para usar SQL Server em vez de SQLite ou preparar um script para popular a tabela com dados de exemplo.
