# LP_trabalho1

Repositório do trabalho prático de **Linguagens de Programação (CCF 340 — UFV Campus Florestal)**, comparando uma linguagem histórica (**Lua 5.4**) e uma linguagem contemporânea (**C# 14 / .NET 10**).

---

## Identificação

- **Disciplina:** CCF 340 — Linguagens de Programação (Ciência da Computação — UFV Campus Florestal, 2026)
- **Professor:** Lucas Bragança da Silva
- **Linguagem histórica:** **Lua 5.4**
- **Linguagem contemporânea:** **C# 14 / .NET 10**
- **Integrantes do grupo:**
  - Beatriz Queiroz Cruz Silva `[5890]`
  - Érick Vinícius Issa Silva `[5936]`
  - Heitor Porto Jardim de Oliveira `[5895]`
  - Júlio César de Souza Oliveira `[5903]`
  - Pâmela Lúcia Lara Diniz `[5898]`

---

## Motivação

As linguagens de programação evoluem ao longo do tempo para atender a diferentes demandas do desenvolvimento de software, mas decisões tomadas na criação de uma linguagem mais antiga não se tornam automaticamente ultrapassadas diante de alternativas recentes. Comparar **Lua** (historicamente voltada a *scripting*, leveza, flexibilidade e incorporação em sistemas hospedeiros) com **C#** (uma linguagem contemporânea multiparadigma, fortemente tipada, estruturada e integrada ao ecossistema .NET) permite analisar como contextos e objetivos distintos produzem soluções e *trade-offs* diferentes — em tipagem, gerenciamento de memória, subprogramas e abstração — demonstrando que a evolução das linguagens reflete adequação a propósitos específicos, e não simples substituição.

---

## Contexto Histórico

- **Lua (linguagem histórica):** Projetada, implementada e desenvolvida no Brasil em **1993**, no Tecgraf (Grupo de Tecnologia em Computação Gráfica) da **PUC-Rio** — atualmente mantida no laboratório LabLua — por **Roberto Ierusalimschy**, **Waldemar Celes** e **Luiz Henrique de Figueiredo**. Foi concebida como uma linguagem de *scripting* leve, eficiente, extensível e facilmente embutível em aplicações (especialmente em C/C++), com amplo uso industrial em sistemas embarcados, ferramentas como Adobe Photoshop Lightroom e jogos como *World of Warcraft* e *Angry Birds*.
- **C# (linguagem contemporânea):** Lançada em **2002** (versão 1.0) pela **Microsoft** como parte do .NET Framework 1.0, sob liderança de **Anders Hejlsberg**. Projetada para combinar o poder do C++ com a produtividade de linguagens gerenciadas em um modelo seguro, fortemente tipado e orientado a objetos, evoluiu para uma linguagem multiparadigma de propósito geral no ecossistema multiplataforma .NET (aplicações desktop, serviços em nuvem, jogos e sistemas corporativos).

---

## Como Compilar e Executar

### Ambiente e Pré-requisitos (Reprodutibilidade)

- **C# (Linguagem Contemporânea):** **C# 14** com SDK do **.NET 10** (`net10.0`, compilador Roslyn gerando CIL executado pelo CLR com compilação JIT). Oferece suporte à compilação e execução direta de arquivos `.cs` individuais (*file-based apps*) além de projetos `.csproj`.
- **Lua (Linguagem Histórica):** **Lua 5.4** executada pelo interpretador oficial **`lua`** (VM própria baseada em registradores) — e opcionalmente **`luac`** para pré-compilação em bytecode.
- **Dependências:** Os exemplos utilizam exclusivamente a biblioteca padrão de Lua 5.4 e as bibliotecas base do .NET 10 (`net10.0`), sem pacotes externos de terceiros. Apenas o exemplo em `linguagem-contemporanea/compilacao_separada/` possui uma dependência interna entre projetos (`Aplicacao.csproj` referencia `Matematica/Matematica.csproj`).
- **Observações do ambiente e execução online:** Em C#, os projetos de `GerenciamentoDeMemoria` e `PonteirosEReferencia` habilitam `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`. Em Lua, caminhos que contêm espaços devem ser passados entre aspas no terminal. Caso não deseje instalar os ambientes localmente, os exemplos também podem ser testados em compiladores online compatíveis: [OneCompiler (Lua)](https://onecompiler.com/lua) e [OnlineCompiler.io (C#)](https://onlinecompiler.io/csharp-online-compiler).

---

### Executando os códigos em C# (`linguagem-contemporanea/`)

O código em C# foi padronizado para .NET 10. Há duas formas de compilação e execução conforme a organização da pasta:

#### 1. Pastas com arquivo `.cs` único (sem `.csproj`)

Aplica-se às pastas: `Indentificadores_amarração/`, `escopo/`, `tipos_primitivos/`, `Representação_Tipos/`, `tipos_compostos/`, `String/`, `Subprogramas/`, `parametros/`, `Passagem_parametros/`, `Funcoes-como-valores/`, `abstracao/`, `TAD/`, `encapsulamento/`, `polimorfismo/`, `programacao_generica/`, `sobrecarga/` e `excecoes/`.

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
- `linguagem-contemporanea/modularizacao/` (`modularizacao.csproj`)
- `linguagem-contemporanea/compilacao_separada/` (`Aplicacao.csproj`, com `<ProjectReference Include="Matematica/Matematica.csproj" />` — veja também [`linguagem-contemporanea/compilacao_separada/README.md`](linguagem-contemporanea/compilacao_separada/README.md))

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

## Correção de erro CS0579 – Atributos duplicados no .NET

Este erro ocorre quando o compilador encontra atributos de Assembly duplicados durante a compilação de um projeto C#. Geralmente, isso acontece quando existem arquivos gerados automaticamente pelo .NET em pastas internas que acabam sendo incluídos indevidamente na compilação.

### 1. Identifique o erro

Ao executar:

```bash
dotnet run
```

Pode aparecer uma mensagem semelhante a:

```text
error CS0579: Duplicate 'System.Reflection.AssemblyCompanyAttribute'
error CS0579: Duplicate 'System.Reflection.AssemblyVersionAttribute'
error CS0579: Duplicate 'global::System.Runtime.Versioning.TargetFrameworkAttribute'
```

Esses erros indicam que atributos utilizados para identificar e configurar o Assembly estão sendo declarados mais de uma vez.

### 2. Verifique a estrutura do projeto

Acesse a pasta raiz do projeto e execute:

```bash
ls -la
```

Em seguida, procure arquivos C# existentes:

```bash
find . -name "*.cs"
```

Verifique se existem pastas internas contendo arquivos gerados pelo .NET, principalmente:

- `obj/`
- `bin/`
- Arquivos `AssemblyInfo.cs`
- Arquivos `AssemblyAttributes.cs`
- Arquivos `GlobalUsings.g.cs`

**Atenção:** se houver uma pasta com o nome do projeto dentro da pasta raiz, verifique se ela contém arquivos de compilação de uma execução anterior ou de outro projeto.

### 3. Identifique possíveis arquivos duplicados

Uma estrutura problemática pode ser semelhante a esta:

```text
Projeto/
│
├── Projeto.csproj
├── Program.cs
├── Classes.cs
│
└── OutraPasta/
    └── obj/
        └── Debug/
            └── net10.0/
                ├── Projeto.AssemblyInfo.cs
                └── .NETCoreApp,Version=v10.0.AssemblyAttributes.cs
```

O SDK do .NET pode incluir arquivos `.cs` encontrados em subpastas do projeto. Caso esses arquivos gerados estejam em uma pasta não excluída da compilação, podem provocar duplicação de atributos.

### 4. Remova os arquivos gerados indevidamente

Se confirmar que existe uma pasta interna contendo arquivos de compilação antigos e que ela não pertence a outro projeto necessário, remova-a.

Exemplo:

```bash
rm -rf OutraPasta
```

Se a pasta contiver apenas arquivos de compilação gerados, também é possível remover somente as pastas `bin` e `obj` correspondentes:

```bash
rm -rf OutraPasta/bin OutraPasta/obj
```

**Importante:** não remova pastas de outros projetos sem verificar seu conteúdo.

### 5. Limpe e compile novamente

Na pasta onde está localizado o arquivo `.csproj` principal, execute:

```bash
dotnet clean
```

Depois, remova os arquivos temporários de compilação:

```bash
rm -rf bin obj
```

Por fim, execute:

```bash
dotnet run
```

O .NET irá gerar novamente os arquivos necessários para a compilação.

**Resultado esperado:** após a remoção dos arquivos gerados indevidamente e a limpeza do projeto, o comando `dotnet run` deve conseguir compilar e executar a aplicação normalmente.

---

## Análise Comparativa dos Tópicos Obrigatórios

A discussão completa (mecanismo → decisão de projeto → vantagem → desvantagem → *trade-off*) dos 29 tópicos obrigatórios encontra-se documentada no relatório [`docs/LP - Trabalho Pratico 1.pdf`](docs/LP%20-%20Trabalho%20Pratico%201.pdf), acompanhada pelos slides em [`docs/apresentacaoLuaVSC#.pdf`](docs/apresentacaoLuaVSC%23.pdf). Os tópicos 1 a 4 são de caráter conceitual/histórico no relatório, enquanto os tópicos 5 a 29 contam também com experimentos práticos em código:

| # | Tópico obrigatório | Análise no relatório | Exemplos em Lua 5.4 | Exemplos em C# 14 (.NET 10) |
|---|---|---|---|---|
| 1 | Contexto histórico | [Relatório (p. 5)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | — | — |
| 2 | Paradigmas | [Relatório (p. 5–6)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | — | — |
| 3 | Implementação | [Relatório (p. 6–7)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | — | — |
| 4 | Propriedades desejáveis | [Relatório (p. 7–8)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | — | — |
| 5 | Identificadores e amarrações | [Relatório (p. 8–9)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Indentificadores_Amarração/`](linguagem-historica/Indentificadores_Amarração/) | [`Indentificadores_amarração/`](linguagem-contemporanea/Indentificadores_amarração/) |
| 6 | Escopo | [Relatório (p. 9–10)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`escopo/`](linguagem-historica/escopo/) | [`escopo/`](linguagem-contemporanea/escopo/) |
| 7 | Tipos primitivos | [Relatório (p. 10–11)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`tipos_primitivos/`](linguagem-historica/tipos_primitivos/) | [`tipos_primitivos/`](linguagem-contemporanea/tipos_primitivos/) |
| 8 | Representação dos tipos | [Relatório (p. 11–12)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Representação_Tipos/`](linguagem-historica/Representação_Tipos/) | [`Representação_Tipos/`](linguagem-contemporanea/Representação_Tipos/) |
| 9 | Tipos compostos | [Relatório (p. 13)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`tipos_compostos/`](linguagem-historica/tipos_compostos/) | [`tipos_compostos/`](linguagem-contemporanea/tipos_compostos/) |
| 10 | Strings | [Relatório (p. 14)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`String/`](linguagem-historica/String/) | [`String/`](linguagem-contemporanea/String/) |
| 11 | Ponteiros e referências | [Relatório (p. 15–16)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`PonteirosEReferencia.lua`](linguagem-historica/memoria/PonteirosEReferencia.lua) | [`PonteirosEReferencia/`](linguagem-contemporanea/memoria/PonteirosEReferencia/) |
| 12 | Variáveis e constantes | [Relatório (p. 16–17)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`VariaveisEConstantes.lua`](linguagem-historica/memoria/VariaveisEConstantes.lua) | [`VariaveisEConstantes/`](linguagem-contemporanea/memoria/VariaveisEConstantes/) |
| 13 | Gerenciamento de memória | [Relatório (p. 18–19)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`GerenciamentoDeMemoria.lua`](linguagem-historica/memoria/GerenciamentoDeMemoria.lua) | [`GerenciamentoDeMemoria/`](linguagem-contemporanea/memoria/GerenciamentoDeMemoria/) |
| 14 | Expressões | [Relatório (p. 19–20)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`expressoes/`](linguagem-historica/expressoes/) | [`expressoes/`](linguagem-contemporanea/expressoes/) |
| 15 | Comandos | [Relatório (p. 20–21)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Comandos/`](linguagem-historica/Comandos/) | [`Comandos/`](linguagem-contemporanea/Comandos/) |
| 16 | Expressões × comandos | [Relatório (p. 21–22)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`expressoes/`](linguagem-historica/expressoes/) e [`Comandos/`](linguagem-historica/Comandos/) | [`expressoes/`](linguagem-contemporanea/expressoes/) e [`Comandos/`](linguagem-contemporanea/Comandos/) |
| 17 | Subprogramas | [Relatório (p. 22–23)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Subprogramas/`](linguagem-historica/Subprogramas/) | [`Subprogramas/`](linguagem-contemporanea/Subprogramas/) |
| 18 | Parâmetros | [Relatório (p. 23–24)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Parâmetros/`](linguagem-historica/Parâmetros/) | [`parametros/`](linguagem-contemporanea/parametros/) |
| 19 | Passagem de parâmetros | [Relatório (p. 24–25)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Passagem de parâmetros/`](linguagem-historica/Passagem%20de%20parâmetros/) | [`Passagem_parametros/`](linguagem-contemporanea/Passagem_parametros/) |
| 20 | Funções como valores | [Relatório (p. 25–26)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Funções como valores/`](linguagem-historica/Funções%20como%20valores/) | [`Funcoes-como-valores/`](linguagem-contemporanea/Funcoes-como-valores/) |
| 21 | Abstração | [Relatório (p. 26–27)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`abstracao/`](linguagem-historica/abstracao/) | [`abstracao/`](linguagem-contemporanea/abstracao/) |
| 22 | TADs | [Relatório (p. 27–28)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`TADs/`](linguagem-historica/TADs/) | [`TAD/`](linguagem-contemporanea/TAD/) |
| 23 | Encapsulamento | [Relatório (p. 28–29)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`Encapsulamento/`](linguagem-historica/Encapsulamento/) | [`encapsulamento/`](linguagem-contemporanea/encapsulamento/) |
| 24 | Modularização | [Relatório (p. 29–30)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`modularizacao/`](linguagem-historica/modularizacao/) | [`modularizacao/`](linguagem-contemporanea/modularizacao/) |
| 25 | Compilação separada | [Relatório (p. 31–32)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`compilacao_separada/`](linguagem-historica/compilacao_separada/) | [`compilacao_separada/`](linguagem-contemporanea/compilacao_separada/) |
| 26 | Polimorfismo | [Relatório (p. 32–33)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`polimorfismo/`](linguagem-historica/polimorfismo/) | [`polimorfismo/`](linguagem-contemporanea/polimorfismo/) |
| 27 | Programação genérica | [Relatório (p. 33–35)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`programacao_generica/`](linguagem-historica/programacao_generica/) | [`programacao_generica/`](linguagem-contemporanea/programacao_generica/) |
| 28 | Sobrecarga | [Relatório (p. 35–36)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`sobrecarga/`](linguagem-historica/sobrecarga/) | [`sobrecarga/`](linguagem-contemporanea/sobrecarga/) |
| 29 | Tratamento de exceções | [Relatório (p. 36–37)](docs/LP%20-%20Trabalho%20Pratico%201.pdf) | [`excecoes/`](linguagem-historica/excecoes/) | [`excecoes/`](linguagem-contemporanea/excecoes/) |

---

## Estrutura do Repositório e Conteúdo das Pastas

```text
.
├── README.md
├── LICENSE
├── docs/
│   ├── apresentacaoLuaVSC#.pdf
│   ├── EspecificacaoTrabalhoPratico1.pdf
│   ├── LP - Trabalho Pratico 1.pdf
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
│   ├── modularizacao/
│   ├── compilacao_separada/
│   ├── polimorfismo/
│   ├── programacao_generica/
│   ├── sobrecarga/
│   └── excecoes/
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
    ├── modularizacao/
    ├── compilacao_separada/
    ├── polimorfismo/
    ├── programacao_generica/
    ├── sobrecarga/
    └── excecoes/
```

---

## Síntese Comparativa

Três diferenças centrais resumem o contraste histórico e arquitetural entre **Lua 5.4** e **C# 14**:

1. **Sistema de tipagem (dinâmica vs. estática e forte):** Lua utiliza tipagem dinâmica, permitindo que variáveis recebam valores de diferentes tipos sem declarações prévias — o que aumenta a agilidade e a concisão, ao custo de erros de tipo só serem descobertos em tempo de execução. C# adota tipagem predominantemente estática e forte (com inferência via `var` e escape controlado com `dynamic`), capturando incompatibilidades ainda na compilação e facilitando a manutenção em larga escala, com o *trade-off* de exigir mais declarações e conversões explícitas.
2. **Suporte a paradigmas e abstrações (tabelas/metatables vs. POO estruturada):** Lua adota uma base minimalista em que `table` e `metatable` sustentam arrays, registros, módulos e mecanismos semelhantes à orientação a objetos, oferecendo alta liberdade e baixo custo conceitual para scripts e projetos menores. C# fornece construções nativas especializadas (`class`, `struct`, `record`, `interface`, herança, encapsulamento, polimorfismo, `generics` e sobrecarga), favorecendo padronização e segurança em sistemas complexos ao custo de maior verbosidade e curva de aprendizado.
3. **Execução e integração (VM leve e embutível vs. ecossistema completo .NET):** Lua executa bytecode em uma máquina virtual compacta escrita em C, projetada para ser facilmente incorporada a aplicações em C/C++, jogos e sistemas embarcados com mínimo *overhead*. C# compila para CIL e executa sobre o CLR com compilação JIT (e suporte a Native AOT), oferecendo um ecossistema amplo e produtivo na plataforma .NET, ao custo de maior complexidade de infraestrutura e abstração.

---

## Conclusão

1. **Quais decisões de projeto da linguagem histórica ainda são interessantes atualmente?**
   A tipagem dinâmica, a execução via máquina virtual compacta e, sobretudo, a facilidade de incorporação e extensão com aplicações escritas em outras linguagens (como C/C++) continuam extremamente relevantes em linguagens e sistemas modernos, permitindo adicionar *scripting* sem reescrever a aplicação hospedeira.

2. **Quais problemas ou limitações são tratados de maneira diferente pela linguagem contemporânea?**
   Enquanto a tipagem dinâmica e a ausência de estruturas formais nativas de POO em Lua fazem com que erros de tipo ou de acesso a campos surjam apenas em execução e dificultem a organização de bases grandes, C# resolve esses pontos na compilação por meio de tipagem estática e forte, verificação de contratos, modificadores de acesso, herança, interfaces, *generics* e tratamento estruturado de exceções.

3. **Se uma nova linguagem fosse projetada hoje para um domínio semelhante, quais características de cada uma das duas linguagens o grupo escolheria preservar? Por quê?**
   De **C#**, seriam preservadas a tipagem estática (para detectar erros cedo) e o suporte nativo à orientação a objetos (classes, interfaces, herança e polimorfismo), por facilitarem organização, reutilização e manutenção em projetos complexos. De **Lua**, preservaria-se principalmente a facilidade de integração bidirecional com outras linguagens — permitindo incorporar a linguagem em aplicações hospedeiras e estendê-la por bibliotecas nativas — para unir flexibilidade e integração entre ecossistemas em um mesmo projeto.

---

## Referências

- Documentação do trabalho no repositório: [`docs/LP - Trabalho Pratico 1.pdf`](docs/LP%20-%20Trabalho%20Pratico%201.pdf), [`docs/apresentacaoLuaVSC#.pdf`](docs/apresentacaoLuaVSC%23.pdf) e [`docs/referencias.md`](docs/referencias.md)
- **Lua 5.4:**
  - [Lua 5.4 Reference Manual (oficial)](https://www.lua.org/manual/5.4/)
  - [Lua em Português (PUC-Rio)](https://www.lua.org/portugues.html)
  - [Lua — Logical Operators (TutorialsPoint)](https://www.tutorialspoint.com/lua/lua_logical_operators.htm)
  - [LWN — Lua 5.4 / contexto de versão](https://lwn.net/Articles/826134/)
- **C# / .NET:**
  - [Documentação oficial da linguagem C# (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/)
  - [Operadores e expressões em C# (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/)
  - [Reference types — C# reference (Microsoft Learn)](https://learn.microsoft.com/pt-br/dotnet/csharp/language-reference/keywords/reference-types)
  - [Conditional operator `?:` — C# reference (Microsoft Learn)](https://learn.microsoft.com/pt-br/dotnet/csharp/language-reference/operators/conditional-operator)
  - [A história do C# (DEV Community)](https://dev.to/daniloopinheiro/a-historia-do-c-versao-10-1841)
- **Fundamentos e ambientes utilizados:**
  - [Introdução a Variáveis e Expressões (PUC-Rio / INF1002)](https://www.inf.puc-rio.br/~iue1002/material/basico/03_intro_var_expr.pdf)
  - [OneCompiler — Compilador online de Lua](https://onecompiler.com/lua)
  - [OnlineCompiler.io — Compilador online de C#](https://onlinecompiler.io/csharp-online-compiler)

---

## Uso de Inteligência Artificial

Durante o desenvolvimento deste trabalho, foram utilizadas ferramentas de Inteligência Artificial exclusivamente para auxiliar nas seguintes atividades:

- **Geração de código:** auxílio na criação dos exemplos e implementações nas linguagens Lua e C#.
- **Criação do README:** auxílio na elaboração e organização deste arquivo, incluindo as instruções de compilação e execução dos programas.
- **Revisão textual:** correção de erros ortográficos e gramaticais na documentação do trabalho, preservando o conteúdo e as ideias desenvolvidas pelo grupo.

A Inteligência Artificial foi utilizada apenas como ferramenta de apoio nessas atividades, não sendo empregada para outras etapas do trabalho.

