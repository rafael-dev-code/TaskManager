# TaskManager

![C%23](https://img.shields.io/badge/C%23-12.0-239120)
![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![SQLite](https://img.shields.io/badge/SQLite-3-003B57?logo=sqlite&logoColor=white)
![Status](https://img.shields.io/badge/status-Concluído-brightgreen)
![License](https://img.shields.io/badge/license-MIT-green)

API REST em C# e .NET para gerenciamento de tarefas, com arquitetura em camadas, validação de regras de negócio e persistência em SQLite. Frontend para demonstração de consumo da API.

## 1) Visão geral

Objetivo do projeto:
- Fornecer um backend de tarefas com CRUD completo.
- Expor filtros, busca textual e paginação.
- Disponibilizar exportação em CSV, PDF e Excel (.xlsx).
- Priorizar o consumo da API via endpoints versionados e contrato padronizado de erros.

## 2) Pre-requisitos e versões

Obrigatório:
- .NET SDK 8.0.x

Verificar versão e se o computador tem .NET SDK 8.0.x:
1. Verifique a versão instalada:
  - dotnet --list-sdks
2. Se não houver nenhuma versão 8.0.x, instale o SDK 8:
  - Via instalador oficial do .NET SDK
3. Feche e abra o terminal novamente e valide:
  - dotnet --version
  - esperado: 8.0.x

Banco de dados:
- SQLite (via provider Microsoft.EntityFrameworkCore.Sqlite 8.0.11)

Ferramentas locais:
- dotnet-ef 8.0.11 (gerenciado por dotnet-tools.json)

Opcional (somente para demo visual de consumo da API):
- Python 3.x (servidor HTTP estático em http://localhost:4200)

Bibliotecas relevantes:
- EF Core 8.0.11
- FluentValidation
- CsvHelper 33.1.0
- ClosedXML 0.104.2
- QuestPDF 2024.12.1
- Swashbuckle.AspNetCore 6.6.2

## 3) Manual de instalação e execução

Antes de começar:
- Execute os comandos a partir da pasta raiz do projeto.
- Exemplo de caminho: `.../TaskManager`

### 3.1 Restaurar ferramentas e dependências

```powershell
dotnet tool restore
dotnet restore src/Api/Api.csproj
```

### 3.2 Compilar a solução

```powershell
dotnet build src/Api/Api.csproj
```

### 3.3 Aplicar migrations no banco SQLite

Opcional (recomendado apenas para limpar ambiente anterior). A API também aplica migrations automaticamente na inicialização.

```powershell
dotnet dotnet-ef database update --project src/Infra/Infra.csproj --startup-project src/Api/Api.csproj --context Infra.Persistence.ContextoBancoTarefas
```

### 3.4 Executar a API

```powershell
dotnet run --project src/Api/Api.csproj
```

URLs Swagger em Development (podem variar conforme perfil local):
- http://localhost:5299/swagger/index.html
- https://localhost:7132/swagger/index.html

### 3.5 Rodar testes (recomendado)

```powershell
dotnet test tests/Application.UnitTests/Application.UnitTests.csproj
dotnet test tests/Api.IntegrationTests/Api.IntegrationTests.csproj
```

### 3.6 Executar o frontend (opcional)

1) Em outro terminal, iniciar servidor estático na pasta frontend usando porta 4200:

```powershell
cd frontend
py -m http.server 4200
```

Alternativa:

```powershell
cd frontend
python -m http.server 4200
```

2) Abrir no navegador:

- http://localhost:4200/index.html

Observações importantes:
- A política de CORS da API permite o frontend local em http://localhost:4200.
- O core principal do projeto é o backend (API), o papel do frontend é apenas demonstrar que ela funciona.

### 3.7 Solução de problemas

- Se a API não subir na porta 5299, valide se já existe outro processo usando a porta.
- Se o frontend abrir mas não listar tarefas, confirme se a API está rodando em http://localhost:5299/api/v1/tasks.
- Se houver erro de certificado HTTPS em chamadas manuais, prefira usar os endpoints HTTP locais para desenvolvimento.
- Se o comando dotnet não for reconhecido, reinstale o SDK 8.0.x e reinicie o terminal.

## 4) Funcionalidades implementadas

### Tarefas
- Criação de tarefa com validação de entrada.
- Consulta por id.
- Atualização de tarefa existente.
- Exclusão de tarefa.
- Listagem paginada.
- Filtros por status e categoria.
- Busca textual por título.
- Regra de unicidade de título em criação e atualização.

### Exportação e apoio
- Exportação de tarefas em CSV, PDF e Excel (.xlsx)
- Listagem de categorias distintas.

### Frontend (apoio)
- Tela única em frontend/index.html.
- Cadastro de tarefa com validações de campos obrigatórios.
- Edição e exclusão de tarefas existentes.
- Filtros por status, categoria e busca por título.
- Paginação visual (anterior/próxima página).
- Exportações CSV, PDF e XLSX.

### Qualidade e contrato
- Validação com FluentValidation.
- Tratamento global de exceções com payload padronizado.
- CORS para frontend local em http://localhost:4200.
- Versionamento de API em /api/v1.

## 5) Decisões técnicas

- Clean Architecture para separar regras de negócio, aplicação, infraestrutura e API.
- DDD tático com entidade de domínio e value objects.
- EF Core com SQLite para setup simples e rápido em ambiente local.
- Repositórios por contrato para desacoplamento e testabilidade.
- Middleware único de exceção para resposta consistente de erro.

## 6) Contratos e endpoints principais

Base path:
- /api/v1

Recursos de tarefas:
- GET /api/v1/tasks?status=&category=&search=&page=
- GET /api/v1/tasks/{id}
- POST /api/v1/tasks
- PUT /api/v1/tasks/{id}
- DELETE /api/v1/tasks/{id}
- GET /api/v1/tasks/export/csv?status=&category=&search=
- GET /api/v1/tasks/export/pdf?status=&category=&search=
- GET /api/v1/tasks/export/xlsx?status=&category=&search=

Categorias:
- GET /api/v1/categories

Exemplo rápido de consumo (PowerShell):

```powershell
Invoke-RestMethod -Method GET -Uri "http://localhost:5299/api/v1/tasks?page=1"
```

```powershell
Invoke-RestMethod -Method POST -Uri "http://localhost:5299/api/v1/tasks" -ContentType "application/json" -Body '{"titulo":"Nova tarefa API","descricao":"Criada por consumo direto","status":"pendente","categoria":"Backlog","prioridade":"alta","dataVencimento":"30/04/2026"}'
```

Exemplo de criação:

```json
{
  "titulo": "Preparar reunião trimestral",
  "descricao": "Consolidar KPIs e roadmap",
  "status": "pendente",
  "categoria": "Planos",
  "prioridade": "alta",
  "dataVencimento": "30/04/2026"
}
```

Exemplo de erro padronizado:

```json
{
  "data": "18/04/2026",
  "idRastreio": "0HNKSTPG0VR4T",
  "status": 400,
  "codigo": "validation_error",
  "mensagem": "Falha de validação.",
  "detalhes": [
    {
      "campo": "Pagina",
      "erro": "'Pagina' deve ser superior a '0'."
    }
  ]
}
```

## 7) Testes

Executar todos os testes:

```powershell
dotnet test tests/Application.UnitTests/Application.UnitTests.csproj
dotnet test tests/Api.IntegrationTests/Api.IntegrationTests.csproj
```

Executar apenas integração da API:

```powershell
dotnet test tests/Api.IntegrationTests/Api.IntegrationTests.csproj
```

Executar apenas unitários de aplicação:

```powershell
dotnet test tests/Application.UnitTests/Application.UnitTests.csproj
```

## 8) Prints da aplicação

### API - Listagem de tarefas
![Listagem na API](midia/api_lista_tarefas.png)

### API - Criação de tarefa
![Criação na API](midia/api_criar_tarefas.png)

### API - Edição de tarefa
![Edição na API](midia/api_editar_tarefas.png)

### API - Exportação PDF
![Exportação PDF na API](midia/api_exportar_tarefas_pdf.png)

### UI (apoio) - Lista de tarefas
![Lista de tarefas na UI](midia/ui_lista_tarefas.png)

Observação:
- Existem prints complementares em /midia para fluxos alternativos (UI e API).

## 9) Entrega
- Repositório publicado no GitHub:
  - https://github.com/rafael-dev-code/TaskManager

## 10) Licença
Este projeto utiliza a licença MIT.