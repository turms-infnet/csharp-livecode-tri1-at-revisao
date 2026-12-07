# Livecode de prática do AT de C# — Ludoteca

13 exercícios do **mesmo tipo dos 13 do AT**, com outro assunto: uma **ludoteca** que empresta jogos. Cada exercício tem o enunciado e a **solução passo a passo explicada** (código anotado com bolinhas coloridas).

- 🌐 Manual interativo: https://turms-infnet.github.io/csharp-livecode-tri1-at-revisao/
- 📄 PDF do manual: [docs/livecode-at-revisao-tri1.pdf](docs/livecode-at-revisao-tri1.pdf)

> Este **não é** o AT. O AT tem outro domínio. Aqui você treina as mesmas habilidades com outra história: faça os exercícios, tente sozinho e só depois confira a solução.

## Os 13 exercícios

| # | Tema |
|---|------|
| 1 | Ambiente: SDK, CLR, BCL, `Environment`, `dotnet run` |
| 2 | Tipos primitivos, operadores aritméticos e relacionais |
| 3 | Operadores, `if/else` e laço com sentinela (multa por atraso) |
| 4 | Leitura de texto com `Split(';')` e interpolação |
| 5 | Métodos reutilizáveis: tupla, sobrecarga |
| 6 | Classe com campos privados, propriedade com validação, construtor e `ToString()` |
| 7 | Classe abstrata, dois subtipos, interface, `is` com padrão e `as` |
| 8 | Polimorfismo e evento com `Action<T>` |
| 9 | Exceção personalizada, `try/catch/finally` e o padrão `TryXxx` |
| 10 | Array bidimensional e busca |
| 11 | `Dictionary`, JSON, `record` com `switch` de pattern matching e lambdas |
| 12 | Refatoração com os pilares de OOP |
| 13 | Capstone: menu, evento `ItemProcessado` com `EventArgs` e dois handlers |

## Estrutura do projeto

O projeto segue o mesmo formato exigido no AT: um `Program.cs` e uma pasta por exercício dentro de `Resolucoes`.

```
Program.cs
Resolucoes
├── Exe01
├── Exe02
├── ...
└── Exe13
```

Cada pasta tem uma classe `ExercicioNN` com o método `Executar()`, que o `Program.cs` chama dentro do método `ExeNN()`. Os exercícios que pedem digitação (3, 4 e 13) ficam **comentados** no `Main`: descomente **um por vez** para testar.

Classes que nascem em um exercício e são usadas em outro ficam na pasta onde nasceram e entram com `using` (por exemplo, a hierarquia `Jogo` fica em `Exe07`).

## Como rodar

Requer o [.NET SDK 10](https://dotnet.microsoft.com/download).

```
dotnet run
```

Os arquivos gerados pelos exercícios 11 e 13 (`jogos.json`, `ludoteca.json` e `log.txt`) ficam na pasta `arquivos` ao lado do executável (`bin/Debug/net10.0/arquivos`).

## Observações

- O projeto usa `ImplicitUsings` ligado e `Nullable` desligado, para o código não gerar avisos de `null` que a turma ainda não estudou.
- Os namespaces seguem o que o Visual Studio escreve a partir das pastas, por exemplo `CsharpLivecodeTri1AtRevisao.Resolucoes.Exe06`.
