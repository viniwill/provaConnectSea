# Prova ConnectSea — Monolito (.NET Core + Angular)

Projeto exemplo solicitado: backend em .NET 8 (Web API) e frontend em Angular. Inclui modelos Manifesto e Escala com seed a partir dos arquivos JSON providos.

Estrutura:

- backend/: API .NET 8 (SQLite)
- frontend/: skeleton Angular (v16) — rodar `npm install` e `ng serve` para desenvolvimento
- docker-compose.yml: orquestra a API (opcional)

Como rodar (Backend)

1. Instale o .NET 8 SDK: https://dotnet.microsoft.com/en-us/download
2. Entre na pasta `backend` e execute:

```bash
dotnet restore
dotnet build
dotnet run --urls "http://0.0.0.0:5000"
```

A API ouvirá em http://localhost:5000 (se usar o comando acima). Endpoints expostos:

- GET /api/manifestos
- GET /api/manifestos/{id}
- GET /api/escalas
- GET /api/escalas/{id}
- GET /api/escalas/by-navio/{navio}

Swagger estará disponível em `/swagger` quando rodar em ambiente de desenvolvimento.

Como rodar (Frontend)

1. Entre em `frontend`.
2. Instale dependências:

```bash
npm install
```

3. Rode o app (requer Angular CLI):

```bash
npx ng serve --open
```

O app tenta consumir a API em `/api` (mesmo host). Se rodar a API em outra porta, ajuste o proxy ou altere as chamadas `fetch` no frontend.

Docker (opcional)

Para rodar a API com Docker Compose (requer Docker):

```bash
docker compose up --build
```

Observações e próximos passos

- O backend contém Swagger, CORS e seed automático via arquivos `backend/Data/seed/manifestos.json` e `escalas.json`.
- O frontend é um skeleton Angular; após `npm install` você poderá ajustar estilos e componentes.
- Melhorias (opcionais): criar repositórios/serviços bem tipados no frontend, adicionar testes unitários, biblioteca de componentes (Storybook / Material), e cobertura de integração no backend.


Boa sorte no dia da prova — se quiser, eu posso:
- executar `dotnet` e `npm` localmente aqui (se o ambiente tiver SDKs) para validar o build;
- ou completar o frontend com Angular CLI scaffolding e configurar proxy para a API.
