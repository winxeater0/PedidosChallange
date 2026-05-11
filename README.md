# PedidosChallenge

## Perguntas técnicas

### Lógica / Arquitetura

#### 1. Você tem uma API lenta. Como investigaria o problema?

Eu começaria medindo onde está a lentidão antes de alterar o código. Verificaria logs, métricas de tempo de resposta, consumo de CPU/memória, traces distribuídos e tempo gasto em chamadas externas. Depois analisaria consultas SQL, índices, serialização de payloads, uso incorreto de `async/await`, gargalos de I/O e volume de dados retornado. Com a causa isolada, aplicaria a correção adequada: otimização de query, paginação, cache, ajuste de infraestrutura ou refatoração do fluxo.

#### 2. Tenho um endpoint muito chamado, sem parâmetros, que retorna o mesmo resultado, mas a query no banco é pesada. Como melhorar isso?

O melhor caminho é usar cache, porque a resposta é sempre a mesma. Pode ser cache em memória para um único nó ou cache distribuído, como Redis, quando existem múltiplas instâncias da aplicação. Também é importante definir uma política de expiração e invalidação quando os dados de origem mudarem. Se fizer sentido, também criaria uma visão materializada, tabela de leitura ou job de pré-processamento para evitar recalcular o resultado em toda requisição.

#### 3. Como garantir que uma operação crítica não seja executada duas vezes?

Usaria idempotência e controle transacional. Uma abordagem comum é receber uma chave idempotente da requisição e persistir essa chave com uma constraint única no banco. Se a mesma operação chegar novamente, a API retorna o resultado já processado em vez de executar de novo. Para operações financeiras ou críticas, também usaria transação, locks adequados e validações no banco para evitar duplicidade mesmo com concorrência.

#### 4. Como você lidaria com concorrência em atualização de dados?

Depende do caso. Para baixa contenção, usaria concorrência otimista com campo de versão, como `rowversion`, `xmin` ou coluna de versionamento, recusando atualizações quando o registro foi alterado por outro processo. Para operações críticas, usaria transação com isolamento adequado ou lock pessimista. Também manteria as regras importantes no domínio e no banco para evitar inconsistência caso duas requisições cheguem ao mesmo tempo.

#### 5. O que você faria se um endpoint começar a receber 10x mais tráfego?

Primeiro observaria métricas para entender o gargalo: aplicação, banco, rede ou serviço externo. Em seguida aplicaria medidas como cache, paginação, rate limiting, otimização de consultas, filas para processamento assíncrono, escalabilidade horizontal e ajuste de pool de conexões. Também verificaria se o endpoint é idempotente e se suporta retries sem efeitos colaterais indesejados.

#### 6. Tenho um endpoint dando erro de CORS no browser, mas funcionando pelo Postman. Qual o motivo?

CORS é uma política de segurança aplicada pelo navegador. O Postman não bloqueia chamadas por CORS, por isso a requisição funciona nele. O erro normalmente acontece porque a API não permite a origem, método ou headers enviados pelo frontend, ou porque a requisição `OPTIONS` de preflight não está configurada corretamente no backend.

### .NET / C#

#### 1. Qual a diferença entre Task, ValueTask e async void? Quando usar cada um?

`Task` representa uma operação assíncrona e é o tipo padrão para métodos `async`. `ValueTask` pode evitar alocação quando o resultado frequentemente já está disponível de forma síncrona, mas deve ser usado com cuidado porque tem mais restrições de consumo. `async void` não deve ser usado em código de aplicação comum, pois dificulta tratamento de exceções e composição assíncrona; seu uso aceitável é principalmente em event handlers.

#### 2. Explique Dependency Injection no .NET Core. O que são Transient, Scoped e Singleton?

Dependency Injection é o mecanismo em que as dependências de uma classe são fornecidas pelo contêiner do .NET, em vez de serem criadas manualmente dentro da própria classe. Isso reduz acoplamento e facilita testes.

- `Transient`: cria uma nova instância a cada resolução.
- `Scoped`: cria uma instância por escopo, normalmente uma por requisição HTTP.
- `Singleton`: cria uma única instância para toda a vida da aplicação.

#### 3. O que é Middleware no ASP.NET Core?

Middleware é um componente do pipeline HTTP do ASP.NET Core. Cada middleware pode processar a requisição, chamar o próximo componente e também tratar a resposta. Exemplos comuns são autenticação, autorização, logging, tratamento global de exceções, CORS e Swagger.

### Dapper

#### 1. Quando você escolheria Dapper em vez de EF Core?

Eu escolheria Dapper quando preciso de maior controle sobre SQL, melhor performance em leituras específicas, queries complexas ou projeções otimizadas. EF Core é mais produtivo para escrita, tracking de entidades e modelagem relacional. Uma estratégia comum é usar EF Core para comandos e Dapper para consultas, como foi feito neste projeto.

#### 2. Como evitar SQL Injection no Dapper?

Usando parâmetros, nunca concatenando valores recebidos do usuário diretamente no SQL. No Dapper, isso é feito com objetos anônimos ou parâmetros nomeados, por exemplo `WHERE Id = @Id`. Para filtros dinâmicos, a montagem do SQL deve controlar apenas trechos conhecidos pela aplicação e manter os valores sempre parametrizados.

### REST API

#### 1. Diferença entre PUT e PATCH.

`PUT` normalmente substitui ou atualiza um recurso de forma completa e deve ser idempotente. `PATCH` aplica uma alteração parcial no recurso, enviando apenas os campos que devem mudar. Na prática, `PUT` é usado para atualização total ou ações idempotentes específicas, enquanto `PATCH` é melhor para alterações parciais.

#### 2. Como versionar uma API?

As formas mais comuns são versionamento por URL (`/v1/pedidos`), por header, por query string ou por media type. A opção por URL é simples e clara para consumidores externos. Também é importante documentar versões, manter compatibilidade quando possível e definir política de depreciação.

#### 3. Cite códigos HTTP comuns e seus usos.

- `200 OK`: requisição processada com sucesso.
- `201 Created`: recurso criado com sucesso.
- `400 Bad Request`: dados inválidos enviados pelo cliente.
- `401 Unauthorized`: autenticação ausente ou inválida.
- `403 Forbidden`: usuário autenticado, mas sem permissão.
- `404 Not Found`: recurso não encontrado.
- `500 Internal Server Error`: erro inesperado no servidor.

### Banco de dados

#### 1. Diferença entre INNER JOIN e LEFT JOIN.

`INNER JOIN` retorna apenas registros que possuem correspondência nas duas tabelas. `LEFT JOIN` retorna todos os registros da tabela da esquerda e, quando não há correspondência na tabela da direita, retorna `NULL` nos campos da direita.

#### 2. O que é índice? Quando pode piorar a performance?

Índice é uma estrutura que melhora a busca e ordenação de dados, evitando varreduras completas em muitos cenários. Porém, pode piorar performance em operações de escrita, porque cada `INSERT`, `UPDATE` ou `DELETE` precisa atualizar os índices. Índices demais também consomem espaço e podem atrapalhar o otimizador se forem mal planejados ou pouco seletivos.

#### 3. Diferença entre banco relacional e não relacional.

Banco relacional organiza dados em tabelas, linhas, colunas e relacionamentos, usando SQL e normalmente garantindo transações ACID. Banco não relacional pode usar modelos como documento, chave-valor, coluna larga ou grafo, sendo útil quando a estrutura dos dados é mais flexível, quando há grande escala horizontal ou padrões de acesso específicos.

## Sobre o projeto

Este projeto é uma API REST em .NET 8 para gerenciamento de pedidos, construída para o case técnico de backend .NET.

A solução segue uma separação em camadas:

- `PedidosChallenge.Api`: controllers, Swagger, pipeline HTTP e middleware de exceções.
- `PedidosChallenge.Application`: DTOs, validações, interfaces, serviços de caso de uso e mapeamentos.
- `PedidosChallenge.Domain`: entidades, enum de status e regras de negócio.
- `PedidosChallenge.Infrastructure`: persistência, DbContext, configurações, repositórios EF Core e consultas com Dapper.
- `PedidosChallenge.UnitTests`: testes unitários de domínio e validação.
- `PedidosChallenge.IntegrationTests`: testes integrados dos endpoints.

Principais decisões técnicas:

- .NET 8 com ASP.NET Core Web API.
- SQLite em memória como banco relacional.
- EF Core para escrita e persistência das entidades.
- Dapper para consultas de leitura.
- FluentValidation para validações de entrada.
- Middleware global para converter exceções conhecidas em respostas HTTP.
- Swagger habilitado em ambiente de desenvolvimento.
- Testes com xUnit e FluentAssertions.

Como o banco é SQLite em memória, os dados são mantidos apenas enquanto a aplicação está em execução. Ao reiniciar a API, o banco é recriado vazio.

## Regras atendidas

- Criar pedido com itens.
- Não permitir pedido sem itens.
- Não permitir quantidade menor ou igual a zero.
- Calcular `ValorTotal` automaticamente a partir dos itens.
- Criar pedido com status inicial `Novo`.
- Consultar pedido por `id` retornando itens.
- Listar pedidos com filtro opcional por status.
- Paginar listagem de pedidos.
- Cancelar pedido.
- Impedir cancelamento de pedido com status `Pago`.

## Endpoints

### Criar pedido

```http
POST /pedidos
```

Exemplo de body:

```json
{
  "clienteNome": "Maria Silva",
  "itens": [
    {
      "produtoNome": "Produto A",
      "quantidade": 2,
      "precoUnitario": 10.5
    },
    {
      "produtoNome": "Produto B",
      "quantidade": 1,
      "precoUnitario": 5
    }
  ]
}
```

Resposta esperada: `201 Created`.

### Obter pedido por id

```http
GET /pedidos/{id}
```

Resposta esperada: `200 OK` quando encontrado ou `404 Not Found` quando não existir.

### Listar pedidos

```http
GET /pedidos
GET /pedidos?status=Novo
GET /pedidos?status=Pago&page=1&pageSize=20
```

Status aceitos:

- `Novo`
- `Pago`
- `Cancelado`

Resposta esperada: `200 OK` com resultado paginado.

### Cancelar pedido

```http
PUT /pedidos/{id}/cancelar
```

Resposta esperada:

- `200 OK` quando o pedido é cancelado.
- `404 Not Found` quando o pedido não existe.
- `409 Conflict` quando a regra de negócio impede o cancelamento, por exemplo pedido já pago.

## Como executar

Pré-requisito:

- .NET SDK 8 instalado.

A partir da raiz do projeto:

```bash
dotnet restore
```

```bash
dotnet build
```

```bash
dotnet run --project src/PedidosChallenge.Api/PedidosChallenge.Api.csproj
```

Com o perfil HTTP do projeto, a API sobe em:

```text
http://localhost:5280
```

Swagger:

```text
http://localhost:5280/swagger
```

Também existe perfil HTTPS configurado em:

```text
https://localhost:7146
```

## Como testar

Executar todos os testes:

```bash
dotnet test
```

Executar apenas testes unitários:

```bash
dotnet test tests/PedidosChallenge.UnitTests/PedidosChallenge.UnitTests.csproj
```

Executar apenas testes de integração:

```bash
dotnet test tests/PedidosChallenge.IntegrationTests/PedidosChallenge.IntegrationTests.csproj
```

## Exemplos de uso com curl

### Criar pedido

```bash
curl -X POST http://localhost:5280/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "clienteNome": "Maria Silva",
    "itens": [
      {
        "produtoNome": "Produto A",
        "quantidade": 2,
        "precoUnitario": 10.5
      }
    ]
  }'
```

### Listar pedidos

```bash
curl http://localhost:5280/pedidos
```

### Filtrar por status

```bash
curl "http://localhost:5280/pedidos?status=Novo&page=1&pageSize=20"
```

### Obter por id

```bash
curl http://localhost:5280/pedidos/{id}
```

### Cancelar pedido

```bash
curl -X PUT http://localhost:5280/pedidos/{id}/cancelar
```
