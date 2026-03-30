# Sprint 1

## Origem dos requisitos

Documento de referencia:

- `/Users/bm/Downloads/BSI-Especificação do Projeto - Template (1)(1).docx`

Fonte considerada para o escopo:

- secao `Relacao de Requisitos Funcionais`

## Requisitos contemplados

### RF01 - Manter Cadastro de Clientes

Usado apenas como base de modelagem do esqueleto.

Campos usados:

- `name`
- `email`
- `password`

Validacoes:

- nome obrigatorio
- e-mail obrigatorio e unico
- senha obrigatoria no cadastro
- senha minima de 6 caracteres

### RF02 - Manter Cadastro de Servicos

Usado apenas como base de modelagem do esqueleto.

Campos usados:

- `name`
- `description`
- `price`
- `durationMinutes`

Validacoes:

- nome obrigatorio e unico
- preco nao negativo
- duracao entre 1 e 720 minutos

### RF03 - Manter Cadastro de Horarios Disponiveis

Usado apenas como base de modelagem do esqueleto.

Campos usados:

- `dayOfWeek`
- `startTime`
- `endTime`

## Fora do escopo desta entrega

Nesta versao, os requisitos acima nao foram implementados ponta a ponta.

O foco ficou em:

- estrutura do projeto
- entidades principais
- controllers base
- preparacao do Entity Framework Core
- preparacao para migrations futuras
