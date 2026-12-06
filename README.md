# LP_trabalho1

Repositório do trabalho prático de **Linguagens de Programação (CCF 340 — UFV Campus Florestal)**, comparando uma linguagem histórica (**Lua 5.4**) e uma linguagem contemporânea (**C# 14 / .NET 10**).

---

## Como Compilar e Executar

### Pré-requisitos

- **C# (Linguagem Contemporânea):** SDK do **.NET 10** (`net10.0` / C# 14), que oferece suporte à compilação e execução direta de arquivos `.cs` individuais (*file-based apps*) além de projetos `.csproj`.
- **Lua (Linguagem Histórica):** Interpretador **Lua 5.4** (`lua`) — e opcionalmente `luac` caso deseje pré-compilar para bytecode.

---

### Executando os códigos em C# (`linguagem-contemporanea/`)

O código em C# foi padronizado para .NET 10. Há duas formas de compilação e execução conforme a organização da pasta:

#### 1. Pastas com arquivo `.cs` único (sem `.csproj`)

Aplica-se às pastas: `Indentificadores_amarração/`, `escopo/`, `tipos_primitivos/`, `Representação_Tipos/`, `tipos_compostos/`, `String/`, `Subprogramas/`, `parametros/`, `Passagem_parametros/`, `Funcoes-como-valores/`, `abstracao/`, `TAD/` e `encapsulamento/`.

Entre na pasta do tópico e compile/execute o arquivo diretamente:

```bash
dotnet build nomedoarquivo.cs
dotnet run nomedoarquivo.cs
```

Ou compile e execute em um único comando:

```bash
dotnet run nomedoarquivo.cs
```

Exemplo (a partir da raiz do repositório):

```bash
dotnet run linguagem-contemporanea/TAD/TAD_C#.cs
```

> **Observação:** Alguns exemplos utilizam recursos recentes do **C# 14 / .NET 10** (como a palavra-chave `field` em `TAD/TAD_C#.cs`), exigindo o SDK do .NET 10.

#### 2. Pastas com projeto `.csproj` (múltiplos arquivos `.cs` ou código `unsafe`)

Aplica-se às pastas:
- `linguagem-contemporanea/Comandos/` (`Comandos.csproj`)
- `linguagem-contemporanea/expressoes/` (`Expressoes.csproj`)
- `linguagem-contemporanea/memoria/GerenciamentoDeMemoria/` (`GerenciamentoDeMemoria.csproj`, com `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`)
- `linguagem-contemporanea/memoria/PonteirosEReferencia/` (`PonteirosEReferencia.csproj`, com `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`)
- `linguagem-contemporanea/memoria/VariaveisEConstantes/` (`VariaveisEConstantes.csproj`)

Como esses exemplos dividem o código em vários arquivos `.cs` (chamados a partir de `Program.cs`) ou habilitam blocos `unsafe`, entre na respectiva pasta e execute via projeto:

```bash
dotnet build
dotnet run
```

Ou diretamente a partir da raiz informando o projeto:

```bash
dotnet run --project linguagem-contemporanea/Comandos/Comandos.csproj
```

---

### Executando os códigos em Lua (`linguagem-historica/`)

Por ser uma linguagem interpretada, execute diretamente com o interpretador Lua 5.4:

```bash
lua nomedoarquivo.lua
```

Exemplo a partir da raiz (use aspas em caminhos com espaços):

```bash
lua "linguagem-historica/Funções como valores/Func_como_val_Lua.lua"
```

Opcionalmente, para testar pré-compilação separada em bytecode:

```bash
luac -o saida.luac nomedoarquivo.lua
lua saida.luac
```

---

## Estrutura do Repositório e Conteúdo das Pastas

```text
.
├── README.md
├── LICENSE
├── docs/
│   ├── EspecificacaoTrabalhoPratico1.pdf
│   ├── LP - Trabalho Pratico 1.pdf
│   ├── apresentacao.txt
│   └── referencias.md
├── comparacoes/
│   └── experimentos/
├── linguagem-historica/                  # Exemplos em Lua 5.4
│   ├── Indentificadores_Amarração/
│   ├── escopo/
│   ├── tipos_primitivos/
│   ├── Representação_Tipos/
│   ├── tipos_compostos/
│   ├── String/
│   ├── memoria/
│   ├── expressoes/
│   ├── Comandos/
│   ├── Subprogramas/
│   ├── Parâmetros/
│   ├── Passagem de parâmetros/
│   ├── Funções como valores/
│   ├── abstracao/
│   ├── TADs/
│   ├── Encapsulamento/
│   └── modularizacao/
└── linguagem-contemporanea/              # Exemplos em C# 14 (.NET 10)
    ├── Indentificadores_amarração/
    ├── escopo/
    ├── tipos_primitivos/
    ├── Representação_Tipos/
    ├── tipos_compostos/
    ├── String/
    ├── memoria/
    │   ├── PonteirosEReferencia/
    │   ├── VariaveisEConstantes/
    │   └── GerenciamentoDeMemoria/
    ├── expressoes/
    ├── Comandos/
    ├── Subprogramas/
    ├── parametros/
    ├── Passagem_parametros/
    ├── Funcoes-como-valores/
    ├── abstracao/
    ├── TAD/
    ├── encapsulamento/
    └── modularizacao/
```

### Descrição detalhada por pasta

#### Raiz e Documentação
- **`docs/`**:
  - `EspecificacaoTrabalhoPratico1.pdf`: enunciado oficial com os requisitos, 29 temas obrigatórios, diretrizes de comparação e checklist de entrega.
  - `LP - Trabalho Pratico 1.pdf`: documento/relatório comparativo produzido pelo grupo (com capa, sumário, contexto histórico, conclusão e análises dos tópicos).
  - `referencias.md`: arquivo destinado às referências bibliográficas (atualmente apenas com texto modelo).
  - `apresentacao.txt`: rascunho/marcador da apresentação (ainda sem os slides em PDF).
- **`comparacoes/experimentos/`**: pasta destinada aos experimentos e resultados comparativos entre as linguagens (atualmente contém apenas `.gitkeep`).

#### `linguagem-historica/` (Lua 5.4)
- `Indentificadores_Amarração/teste.lua`: regras de identificadores, variáveis globais implícitas vs. `local` e tipagem dinâmica (Tema 5).
- `escopo/teste.lua`: escopo estático/léxico de bloco, `_ENV` e *shadowing* (`local x = x`) (Tema 6).
- `tipos_primitivos/teste.lua`: tipos básicos escalares (`nil`, `boolean`, `number` com subtipos `integer` e `float`) (Tema 7).
- `Representação_Tipos/Program.lua`: limites e representação de `integer` (`math.maxinteger`, *wrap around* silencioso) e `float` (Tema 8).
- `tipos_compostos/teste.lua`: uso de `table` como sequência (índice inicial 1), dicionário, registro e estrutura recursiva (Tema 9).
- `String/teste.lua`: imutabilidade, concatenação (`..`), comprimento em bytes (`#`) e manipulação via `string.sub` / `utf8` (Tema 10).
- `memoria/`:
  - `PonteirosEReferencia.lua`: manipulação de tabelas e funções por referência gerenciada (Tema 11).
  - `VariaveisEConstantes.lua`: variáveis locais/globais, tipagem dinâmica e constantes locais com `<const>` (Tema 12).
  - `GerenciamentoDeMemoria.lua`: pilha, *heap* e controle do *Garbage Collector* (`collectgarbage`) (Tema 13).
- `expressoes/Expressoes.lua`: categorias de expressões aritméticas, relacionais, lógicas (`and`/`or` retornando operandos) e comparação com comandos (Temas 14 e 16).
- `Comandos/Comandos.lua`: declaração/atribuição, condicionais, laços (`for`, `while`, `repeat..until`), blocos, chamadas de função e comparação entre expressões e comandos (Temas 15 e 16).
- `Subprogramas/Func_div_Lua.lua`: função `dividir(a, b)` com retorno múltiplo nativo (Tema 17).
- `Parâmetros/Parametro_usuario_Lua.lua`: simulação de valores *default* e parâmetros nomeados via tabela e operador `or` (Tema 18).
- `Passagem de parâmetros/Passagem_param_Lua.lua`: passagem por cópia de valor (primitivos) vs. cópia de referência (tabelas) (Tema 19).
- `Funções como valores/Func_como_val_Lua.lua`: funções de primeira classe, função anônima e *closure* (`criarContador`) (Tema 20).
- `abstracao/abstracao_Lua.lua`: abstração de dados construída com tabelas e metatabelas (`__index`) (Tema 21).
- `TADs/TAD_conta_Lua.lua`: proteção de invariantes via *closures* (`criarConta`) (Tema 22).
- `Encapsulamento/encapsulamento_Lua.lua`: ocultamento de representação via escopo local de bloco/módulo (Tema 23).
- `modularizacao/`: contém apenas `.gitkeep` (sem exemplo implementado ainda — Tema 24).

#### `linguagem-contemporanea/` (C# 14 / .NET 10)
- `Indentificadores_amarração/Program.cs`: declaração explícita, inferência estática (`var`) e escape de palavra reservada com `@` (Tema 5).
- `escopo/Program.cs`: escopo léxico de bloco, *shadowing* de campo de classe vs. proibição em blocos aninhados (Tema 6).
- `tipos_primitivos/Program.cs`: tipos de valor numéricos, `bool` estrito, `char` e `decimal` (Tema 7).
- `Representação_Tipos/Program.cs`: representação fixa de `int` (`System.Int32`), contexto `checked` e precisão decimal de `decimal` (Tema 8).
- `tipos_compostos/Program.cs`: `Array`, `List<T>`, `Dictionary<TKey, TValue>`, `struct`/`record`/`class` e tipos recursivos (Tema 9).
- `String/Program.cs`: `string` UTF-16 imutável, igualdade por valor (`==`), indexação (`[]`), `.Length` e concatenação (Tema 10).
- `memoria/`:
  - `PonteirosEReferencia/` (`PonteirosEReferencia.csproj`, `Program.cs`, `Referencia.cs`, `Ponteiro.cs`): tipos de referência, tipos de valor e ponteiros explícitos em bloco `unsafe` (Tema 11).
  - `VariaveisEConstantes/` (`VariaveisEConstantes.csproj`, `Program.cs`, `Variaveis.cs`): variáveis, `const`, `readonly` e tempo de vida (Tema 12).
  - `GerenciamentoDeMemoria/` (`GerenciamentoDeMemoria.csproj`, `Program.cs`, `GerenciamentoDeMemoria.cs`): *stack*, *heap*, *Garbage Collector* generacional, `IDisposable`/`using` e alocação manual (Tema 13).
- `expressoes/` (`Expressoes.csproj`, `Program.cs`, `Expressoes.cs`): expressões aritméticas, relacionais, lógicas, atribuição, operador ternário (`?:`), *bit-a-bit*, concatenação, curto-circuito, precedência/coerção e expressões × comandos (Temas 14 e 16).
- `Comandos/` (`Comandos.csproj`, `Program.cs`, `Comandos.cs`): declaração/atribuição, condicionais (`if`/`switch`), laços (`for`, `foreach`, `while`, `do-while`), `break`/`continue`, `using`/`lock` e expressões × comandos (Temas 15 e 16).
- `Subprogramas/Subprogramas.cs`: método tipado estaticamente retornando tupla nomeada `(double? Resultado, string? Erro)` (Tema 17).
- `parametros/parametros_C#.cs`: parâmetros com valores *default* e passagem nomeada nativa (Tema 18).
- `Passagem_parametros/passagem_param_C#.cs`: passagem por valor, cópia de referência e referência explícita com `ref` (Tema 19).
- `Funcoes-como-valores/Func_como_valor_C#.cs`: *delegates* (`Func<int>`), expressão lambda e *closure* (Tema 20).
- `abstracao/abstracao_C#.cs`: separação explícita entre contrato (`interface IForma`) e implementação (`class Retangulo`) (Tema 21).
- `TAD/TAD_C#.cs`: classe `Conta` protegendo invariantes com propriedade (`private set`) e palavra-chave `field` do C# 14 (Tema 22).
- `encapsulamento/Encapsulamento_C#.cs`: modificadores de acesso (`private readonly`, `public`) verificados pelo compilador (Tema 23).
- `modularizacao/`: contém apenas `.gitkeep` (sem exemplo implementado ainda — Tema 24).

---

## O que está faltando conforme a especificação

Comparando o estado atual do repositório com os requisitos de `docs/EspecificacaoTrabalhoPratico1.pdf`, os seguintes itens ainda precisam ser concluídos:

### 1. Exemplos de código pendentes (`linguagem-historica/` e `linguagem-contemporanea/`)
Dos **29 temas obrigatórios** (Seção 4 da especificação), os temas **1 a 4** são puramente conceituais/históricos e os temas **5 a 23** já possuem código nas duas linguagens (com o Tema **16 — Expressões × comandos** coberto dentro de `Comandos/` e `expressoes/`). Ainda faltam exemplos de código para:
- [ ] **Tema 24 — Modularização:** as pastas `linguagem-historica/modularizacao/` e `linguagem-contemporanea/modularizacao/` possuem apenas `.gitkeep`.
- [ ] **Tema 25 — Compilação separada:** criar exemplos demonstrando múltiplas unidades de código/módulos (ex.: `require` / `luac` em Lua e múltiplos projetos/assemblies referenciados em C#).
- [ ] **Tema 26 — Polimorfismo:** criar exemplos nas duas linguagens.
- [ ] **Tema 27 — Programação genérica:** criar exemplos em C# (`generics`) e demonstrar/justificar a ausência nativa em Lua.
- [ ] **Tema 28 — Sobrecarga:** criar exemplos de sobrecarga de métodos/operadores em C# e metamétodos/alternativas em Lua.
- [ ] **Tema 29 — Tratamento de exceções:** criar exemplos (`try/catch/finally` em C# e `pcall`/`xpcall`/`error` em Lua).

### 2. Conteúdo faltante no relatório (`docs/LP - Trabalho Pratico 1.pdf`)
- [ ] **Introdução:** atualmente contém texto provisório (`"Blabal bala scascasc"`).
- [ ] **Seções apenas com título (sem texto comparativo):**
  - [ ] Tema 2 — **Paradigmas**
  - [ ] Tema 3 — **Implementação**
  - [ ] Tema 4 — **Propriedades desejáveis**
  - [ ] Tema 26 — **Polimorfismo**
  - [ ] Tema 27 — **Programação genérica**
  - [ ] Tema 28 — **Sobrecarga**
  - [ ] Tema 29 — **Tratamento de exceções**
- [ ] **Ajustes de formatação/sumário no PDF:** corrigir títulos dos itens 11–15 no Sumário (estão em branco no índice), incluir o item 23 (*Encapsulamento*) no Sumário, remover eventual erro de digitação (ex.: `"Lula"` na seção 17) e substituir referências genéricas no final do PDF (`"Compilador de Lua usado"`, `"Compilador de C# usado"`).
- [ ] **Comparação histórica obrigatória (Seção 6):** garantir que o texto destaque explicitamente pelo menos três diferenças significativas com foco histórico, situações em que a solução histórica (Lua) traz vantagens e os *trade-offs* envolvidos.

### 3. Pastas e documentos de entrega pendentes
- [ ] **`comparacoes/experimentos/`:** adicionar os experimentos comparativos e resultados observados documentados (atualmente contém apenas `.gitkeep`).
- [ ] **`docs/referencias.md`:** preencher com as fontes oficiais e bibliográficas consultadas (atualmente contém apenas o texto modelo).
- [ ] **`docs/apresentacao.pdf`:** adicionar os slides finais da apresentação em PDF (atualmente existe apenas o rascunho `docs/apresentacao.txt`), garantindo que contenham o link do repositório público no GitHub e sejam entregues também no PVANet/Moodle.

### 4. Seções obrigatórias ainda ausentes no `README.md` (Seções 9, 10, 12.1 e 16 da especificação)
Para atender integralmente ao **README obrigatório** da especificação, ainda é necessário adicionar/completar neste arquivo:
- [ ] **Identificação:** nomes completos dos integrantes do grupo e confirmação das linguagens escolhidas (Lua e C#).
- [ ] **Motivação:** justificativa para a escolha do par Lua + C#.
- [ ] **Contexto histórico:** breve apresentação das duas linguagens.
- [ ] **Ambiente e Reprodutibilidade:** versões exatas do compilador/SDK .NET (`dotnet --version`), do interpretador Lua (`lua -v`), dependências e eventuais observações de ambiente.
- [ ] **Análise:** links diretos ou seções com a comparação dos 29 tópicos obrigatórios.
- [ ] **Síntese comparativa:** principais diferenças e *trade-offs* identificados.
- [ ] **Conclusão:** resposta argumentada às três questões obrigatórias da Seção 14 da especificação.
- [ ] **Referências:** lista ou link para `docs/referencias.md`.
- [ ] **Uso de Inteligência Artificial (obrigatório pela Seção 12.1):** declaração informando quais ferramentas de IA foram utilizadas e para quais finalidades.
