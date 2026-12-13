# Convenções e rotas da API

## JSON

Usar camelCase nos nomes das propriedades, seguindo o padrão
do ASP.NET Core. Exemplo: clienteId, dataHora e nomeCompleto.

## Datas e horários

Usar ISO 8601 para datas e horários.

Os horários de atendimento seguem o fuso de São Paulo
(America/Sao_Paulo). Nos campos que representam data e hora
de um agendamento, informar também o deslocamento UTC.

Exemplo fictício:
2026-11-20T14:00:00-03:00

Para campos que representam apenas uma data, usar YYYY-MM-DD.
Exemplo: 2026-11-20.

## Autenticação

Todas as rotas exigem um JWT, exceto cadastro e login. Envie o token no
cabeçalho `Authorization: Bearer <token>`.

No Swagger, use **Authorize** para informar o token. Cadastro e login estão
disponíveis sem autenticação.

## Rotas

### Autenticação

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/auth/cadastro` | Público |
| POST | `/api/auth/login` | Público |
| GET | `/api/auth/profissional-autenticada` | JWT |

### Clientes

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/clientes` | JWT |
| GET | `/api/clientes` | JWT |
| PUT | `/api/clientes/{id}` | JWT |
| DELETE | `/api/clientes/{id}` | JWT |

### Serviços

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/servicos` | JWT |
| GET | `/api/servicos` | JWT |
| PUT | `/api/servicos/{id}` | JWT |
| DELETE | `/api/servicos/{id}` | JWT |

### Expediente

| Método | Rota | Acesso |
|---|---|---|
| GET | `/api/expediente` | JWT |
| PUT | `/api/expediente/{dia}` | JWT |
| DELETE | `/api/expediente/{dia}` | JWT |

`dia` segue `DayOfWeek`: 0 = domingo até 6 = sábado.

### Agendamentos

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/agendamentos` | JWT |
| GET | `/api/agendamentos?data=YYYY-MM-DD` | JWT |
| PATCH | `/api/agendamentos/{id}/status` | JWT |
| GET | `/api/agendamentos/{id}/whatsapp` | JWT |

## Respostas de erro

Os erros seguem `Problem Details` (`application/problem+json`):

- `400 Bad Request`: dados de entrada inválidos.
- `401 Unauthorized`: autenticação ausente ou inválida, ou credenciais inválidas.
- `404 Not Found`: recurso inexistente ou que não pertence à profissional autenticada.
- `409 Conflict`: conflito de agendamento, transição inválida ou e-mail já cadastrado.
- `500 Internal Server Error`: erro inesperado; detalhes ficam somente nos logs.

## Organização do código

- Controllers: receber requisições e retornar respostas HTTP.
- Services: implementar regras de negócio.
- Repositories: acessar o banco de dados.
- Features: agrupar controllers, DTOs, services e repositories por funcionalidade.

## Tratamento de erros

O middleware centraliza o tratamento de exceções e retorna
erros no formato Problem Details (application/problem+json).

Erros inesperados retornam HTTP 500 com uma mensagem genérica.
Os detalhes da exceção ficam somente nos logs da aplicação.