# VideoTV

Módulo **VideoTV** do FormaOS rodando como projeto independente: gerenciamento de vídeos e grupos de TVs, com exibição
em tempo real (SignalR). **Sem login por enquanto**; os dados ficam no PostgreSQL (Docker).

## Como rodar

Tudo roda no Docker: banco (`videotv.database`), API (`videotv.api`) e front (`videotv.web`, Blazor WASM servido pelo nginx).

### Visual Studio (como no FormaOS)

Abra `VideoTV.sln` e inicie o projeto `docker-compose` (já é o perfil de inicialização em `VideoTV.slnLaunch.user`).
O navegador abre em http://localhost:5172/gerenciamentoVideo.

### Linha de comando

```powershell
docker compose up -d --build
```

| Serviço | URL |
| --- | --- |
| Front | http://localhost:5172 (gerenciador em `/gerenciamentoVideo`, player em `/exibir/{grupo}`) |
| API (Swagger) | http://localhost:5000/swagger |
| PostgreSQL | `localhost:5432` (banco `videotv`, usuário/senha `postgres`) |

As migrations são aplicadas sozinhas quando a API sobe. Os dados ficam nos volumes `videotv_videotv-db` (banco) e
`videotv_videotv-videos` (arquivos de vídeo), com nome fixo: o Visual Studio e a linha de comando usam os mesmos dados.
O `docker-compose.dcproj` fixa `DockerComposeProjectName=videotv`, então o Visual Studio e o `docker compose` usam o mesmo projeto
(`videotv`) e os mesmos containers, em vez de o Visual Studio criar um `dockercompose<número>` à parte.
`docker compose down -v` apaga tudo.

Depois de mudar código, rode `docker compose up -d --build` para reconstruir as imagens.

### Sem rebuild de imagem (opcional)

Para depurar só a API ou o front fora do container, pare o serviço correspondente (`docker compose stop videotv.api`
ou `videotv.web`) e use `dotnet run --project src/Presentation/Api/FormaOS.Api` (porta 5000) ou
`dotnet run --project src/Presentation/App/Web/FormaOs.App.Web` (porta 5172). Em Development local os vídeos são
gravados em `./videos`.

## Configuração

| O quê | Onde |
| --- | --- |
| Connection string | `ConnectionStrings:Database` (`appsettings.Development.json` ou variável `ConnectionStrings__Database`) |
| Origens liberadas no CORS | `Cors:AllowedOrigins` na API (no compose: `Cors__AllowedOrigins__0`) |
| URL da API usada pelo front | `BackendUrl` em `src/Presentation/App/Web/FormaOs.App.Web/wwwroot/appsettings.json` (vazio = mesma origem do front) |
| Pasta, tamanho máximo e formatos dos vídeos | `modulos.videotv.json` (e `modulos.videotv.Development.json`) em `FormaOS.Modulo.VideoTV.Infrastructure` |
| Licença do Syncfusion | `Syncfusion:LicenseKey` no mesmo `appsettings.json` do front |

Se mudar a porta/host da API, ajuste `BackendUrl` (front) e `Cors:AllowedOrigins` (API) juntos.

## Estrutura

Mantém os nomes e namespaces `FormaOS.*` do projeto original para facilitar levar mudanças de volta.

```
src/
  Common/                    Domain, Application(.Contract), Infrastructure, Presentation, Presentation.UI
  Module/VideoTV/VideoTV/    Domain, Application(.Share), Infrastructure, Endpoints, Presentation(.UI)
  Presentation/Api/          FormaOS.Api       (host da API)
  Presentation/App/Web/      FormaOs.App.Web   (host do front Blazor WASM)
docker/web/                  Dockerfile e nginx.conf do front (ficam fora da pasta do projeto de propósito: se ficassem
                             dentro, o Visual Studio trataria o front como app .NET e trocaria o nginx pelo modo de depuração)
```

## O que mudou em relação ao FormaOS

- **Login removido:** a API autentica toda requisição como o "Usuário local" (papel `SuperUsuario`, que passa em qualquer
  permissão) e o front tem um usuário fixo. As políticas de permissão continuam nos endpoints, então reativar o login
  é trocar `SemLoginAuthenticationHandler` (Common.Infrastructure) por JWT e o `ApiAuthenticationStateProvider` (Common.Presentation.UI).
- **Fora do projeto:** módulos Usuarios/Ecalc, app MAUI, Keycloak, RabbitMQ/MassTransit, Redis, Seq/Jaeger e OpenTelemetry.
  As tabelas de Outbox/Inbox continuam no schema `videotv` (mesmas migrations), mas nada as processa, como no original
  (o Quartz nunca era iniciado lá).
- **URLs configuráveis:** o hub, o streaming e o import do JS do player não apontam mais para `localhost:5001` fixo.
- **Upload:** o timeout do `HttpClient` do front e o limite de corpo do Kestrel foram ampliados para aceitar arquivos de até
  `MaxVideoUploadSizeMB` (o vídeo viaja como JSON em base64).
