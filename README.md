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

## Uso de Inteligência Artificial

Durante o desenvolvimento deste trabalho, foram utilizadas ferramentas de Inteligência Artificial exclusivamente para auxiliar nas seguintes atividades:

- **Geração de código:** auxílio na criação dos exemplos e implementações nas linguagens Lua e C#.
- **Criação do README:** auxílio na elaboração e organização deste arquivo, incluindo as instruções de compilação e execução dos programas.
- **Revisão textual:** correção de erros ortográficos e gramaticais na documentação do trabalho, preservando o conteúdo e as ideias desenvolvidas pelo grupo.

A Inteligência Artificial foi utilizada apenas como ferramenta de apoio nessas atividades, não sendo empregada para outras etapas do trabalho.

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
