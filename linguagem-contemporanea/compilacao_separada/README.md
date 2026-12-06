# Instruções de execução — C# (Compilação Separada)

## 1. Pré-requisitos

- .NET SDK instalado.
- Terminal aberto na pasta `compilacao_separada`.

## 2. Estrutura do projeto

```text
compilacao_separada/
├── Aplicacao.csproj
├── Program.cs
└── Matematica/
    ├── Matematica.csproj
    └── Modulo.cs
```

## 3. Compilação

No terminal, execute:

```bash
dotnet build Aplicacao.csproj
```

Esse comando compila os dois projetos e gera a biblioteca `Matematica.dll`, que é referenciada pela aplicação principal.

## 4. Execução

Para executar o programa, utilize:

```bash
dotnet run --project Aplicacao.csproj
```

## 5. Resultado esperado

```text
15
```

O resultado corresponde à soma dos valores `10` e `5`, realizada pelo método `Somar`, definido no projeto `Matematica` e utilizado pela aplicação principal.