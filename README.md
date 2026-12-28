# Alfacoop — novo site (Blazor, .NET 10)

Site renderizado no servidor, com os mesmos endereços e conteúdos do site atual.
O backoffice atual continua a ser o sítio onde se edita: este projeto só lê a API pública.

## Correr

```bash
dotnet run
```

## Configuração (`appsettings.json` ou variáveis de ambiente)

| Variável | Omissão | Para quê |
|---|---|---|
| `Cms__BaseUrl` | `https://www.alfacoop.pt/` | Origem da API, das imagens (`/assets/images`) e dos documentos (`/files`) |
| `Cms__CacheMinutes` | `5` | Tempo até voltar a ler a API |
| `Cms__Live` | `true` | `false` usa só a cópia em `Data/` |
| `Preview` | `false` | `true` mostra o aviso de demonstração e pede aos motores de busca para não indexar |
| `Forms__Enabled` | `false` | `true` envia contactos, visitas e newsletter para a API. Ligar só em produção |

Se a API falhar, o site usa a última resposta boa ou a cópia em `Data/`.

## Antes de substituir o site atual

- **Domínio.** Se o novo site passar a ocupar `www.alfacoop.pt`, a API, o backoffice (`/admin`),
  `/assets/images` e `/files` têm de continuar acessíveis: ou o proxy encaminha esses caminhos para o
  servidor atual, ou o servidor atual passa para outro endereço e `Cms__BaseUrl` aponta para ele.
- **Certificado.** O certificado atual cobre `www.alfacoop.pt` mas não `alfacoop.pt`.
- **Formulários.** Foram testados contra um servidor local, não contra a API real. Fazer um envio de teste.
- **Vídeos.** Os vídeos do YouTube não foram testados (o YouTube não estava acessível no ambiente de desenvolvimento).
- **Textos legais.** `Data/politica-*.txt` e `Data/termos-*.txt` são uma cópia do site atual (lá estão fixos no código).

## Publicar

```bash
docker build -t alfacoop-web .
```

```bash
docker run -p 8080:8080 -e Forms__Enabled=true alfacoop-web
```
