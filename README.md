# UnifeiLinkedList (Console App – .NET 8 / C# 12)

Aplicação de console interativa que demonstra operações fundamentais sobre uma lista encadeada simples: inserções (início, fim e posição N), remoções (por valor e por índice), busca por valor e impressão formatada da lista.  
Interface (menus e prompts) em Português.
Código em Inglês.

## Funcionalidades
- AddFirst / AddLast: Operações em O(1)
- InsertAt, RemoveAt, Remove(valor): Operações em O(n)
- IndexOf (retorna índice ou -1): Operação em O(n)
- Impressão COmpleta da Lista: [e1, e2, e3]: Operação em O(n)
- Menu interativo via biblioteca ConsoleTools (biblioteca NuGet)

## Pré-requisitos
- .NET SDK 8.0+: https://dotnet.microsoft.com/download
- Windows (opcional): Visual Studio 2022 Community (workload ".NET desktop development")
- Linux/macOS (opcional): Visual Studio Code + extensões:
  - C# Dev Kit (ou C# oficial)

### Verifique a instalação do .NET
```
dotnet --version
```

## Clonar o Repositório
```
git clone https://github.com/paulostradioti/Unifei.PCO001.git Unifei.PCO001.paulostradioti
cd Unifei.PCO001.paulostradioti
```


## Executar (CLI – Todos os Sistemas Operacionais)
Build:
```
dotnet build
```

Executar (Debug):
```
dotnet run --project UnifeiLinkedList
```

## Comandos Úteis
| Ação | Comando |
|------|---------|
| Listar SDKs | `dotnet --list-sdks` |
| Limpar build | `dotnet clean` |
| Testar publicação rápida | `dotnet publish UnifeiLinkedList -c Release -r linux-x64` |
| Ver help geral | `dotnet --help` |

## Problemas Comuns
| Problema | Solução |
|----------|---------|
| dotnet: command not found | Reabra terminal / ajuste PATH |
| Acentos errados (Windows) | `chcp 65001` ou usar Windows Terminal |
| VS Code não depura | Gere assets (.vscode/launch.json) |
| SDK incorreto | Instalar .NET 8 (ver `dotnet --list-sdks`) |
| Permissão binário (Linux/macOS) | `chmod +x <arquivo>` |
