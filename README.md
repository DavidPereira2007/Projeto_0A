# Projeto_0A

Aplicativo de linha de comando para organizar estudos e tópicos. Permite cadastrar, listar, editar e excluir estudos e seus tópicos.

## Baixar e executar

O pacote oficial para Windows 64 bits está na página de [Releases](https://github.com/DavidPereira2007/Projeto_0A/releases/latest). Baixe o arquivo `Projeto_0A-win-x64.zip` e:

1. Extraia o conteúdo do ZIP para uma pasta.
2. Abra o PowerShell ou o Prompt de Comando nessa pasta.
3. Execute os comandos usando `.\Projeto_0A.exe` no PowerShell ou `Projeto_0A.exe` no Prompt de Comando.

O pacote inclui o runtime do .NET e não requer uma instalação separada do .NET. Para ver todos os comandos e argumentos, execute:

```powershell
.\Projeto_0A.exe --help
```

### Comandos

Textos com espaços devem ficar entre aspas.

| Ação | Comando |
| --- | --- |
| Criar estudo | `.\Projeto_0A.exe studyadd "Nome do estudo" "Descrição"` |
| Listar estudos | `.\Projeto_0A.exe studylist` |
| Editar estudo (nome atual, novo nome e nova descrição) | `.\Projeto_0A.exe studyedit "Nome atual" "Novo nome" "Nova descrição"` |
| Excluir estudo | `.\Projeto_0A.exe studydel "Nome do estudo"` |
| Criar tópico (estudo, nome e descrição) | `.\Projeto_0A.exe topicadd "Nome do estudo" "Nome do tópico" "Descrição"` |
| Listar tópicos de um estudo | `.\Projeto_0A.exe topiclist "Nome do estudo"` |
| Editar tópico (estudo, nome atual, novo nome e descrição) | `.\Projeto_0A.exe topicedit "Nome do estudo" "Tópico atual" "Novo tópico" "Nova descrição"` |
| Excluir tópico (estudo e tópico) | `.\Projeto_0A.exe topicdel "Nome do estudo" "Nome do tópico"` |

Os dados são salvos automaticamente em `%LOCALAPPDATA%\Projeto_0A\studies.json` e permanecem disponíveis entre execuções.

## Tecnologias

- **C#** — linguagem usada para implementar o aplicativo.
- **.NET 10** — plataforma e runtime do projeto.
- **System.CommandLine 3.0.1** — definição e interpretação dos comandos e argumentos da CLI.
- **Microsoft.Extensions.DependencyInjection 10.0.13** — injeção de dependências e configuração dos serviços.
- **System.Text.Json** — serialização e leitura dos dados em JSON.
- **xUnit 2.9.3** — framework dos testes automatizados.
- **Microsoft.NET.Test.Sdk 17.14.1** — execução dos testes.
- **Coverlet Collector 6.0.4** — coleta de cobertura de código durante os testes.

## Desenvolvimento

Para compilar e executar a partir do código-fonte, instale o SDK do .NET 10 e rode na pasta do projeto:

```powershell
dotnet run --project .\Projeto_0A.csproj -- --help
```

Para executar os testes:

```powershell
dotnet test .\Test0A\Test0A.csproj
```

## Gerar o pacote de Release

Com o SDK do .NET 10 instalado, gere a publicação autocontida para Windows x64:

```powershell
dotnet publish .\Projeto_0A.csproj -c Release -r win-x64 --self-contained true -o .\publish\win-x64
Compress-Archive -Path .\publish\win-x64\* -DestinationPath .\publish\Projeto_0A-win-x64.zip -Force
```

Envie `publish\Projeto_0A-win-x64.zip` como asset ao criar uma Release no GitHub. O link de download no início deste README aponta para o asset com esse nome na Release mais recente.

---

## English

Command-line application for organizing studies and topics. It lets you create, list, edit, and delete studies and their topics.

## Download and run

The official package for 64-bit Windows is available on the [Releases](https://github.com/DavidPereira2007/Projeto_0A/releases/latest) page. Download `Projeto_0A-win-x64.zip`, then:

1. Extract the ZIP contents to a folder.
2. Open PowerShell or Command Prompt in that folder.
3. Run commands using `.\Projeto_0A.exe` in PowerShell or `Projeto_0A.exe` in Command Prompt.

The package includes the .NET runtime, so a separate .NET installation is not required. To see all commands and arguments, run:

```powershell
.\Projeto_0A.exe --help
```

### Commands

Put quotes around text that contains spaces.

| Action | Command |
| --- | --- |
| Create a study | `.\Projeto_0A.exe studyadd "Study name" "Description"` |
| List studies | `.\Projeto_0A.exe studylist` |
| Edit a study (current name, new name, and new description) | `.\Projeto_0A.exe studyedit "Current name" "New name" "New description"` |
| Delete a study | `.\Projeto_0A.exe studydel "Study name"` |
| Create a topic (study, name, and description) | `.\Projeto_0A.exe topicadd "Study name" "Topic name" "Description"` |
| List a study's topics | `.\Projeto_0A.exe topiclist "Study name"` |
| Edit a topic (study, current name, new name, and description) | `.\Projeto_0A.exe topicedit "Study name" "Current topic" "New topic" "New description"` |
| Delete a topic (study and topic) | `.\Projeto_0A.exe topicdel "Study name" "Topic name"` |

Data is automatically saved to `%LOCALAPPDATA%\Projeto_0A\studies.json` and remains available between runs.

## Technologies

- **C#** — programming language used to implement the application.
- **.NET 10** — project platform and runtime.
- **System.CommandLine 3.0.1** — defines and parses CLI commands and arguments.
- **Microsoft.Extensions.DependencyInjection 10.0.13** — dependency injection and service configuration.
- **System.Text.Json** — serializes and reads JSON data.
- **xUnit 2.9.3** — automated testing framework.
- **Microsoft.NET.Test.Sdk 17.14.1** — runs the tests.
- **Coverlet Collector 6.0.4** — collects code coverage during tests.

## Development

To build and run from source, install the .NET 10 SDK and run this command from the project folder:

```powershell
dotnet run --project .\Projeto_0A.csproj -- --help
```

To run the tests:

```powershell
dotnet test .\Test0A\Test0A.csproj
```

## Create a Release package

With the .NET 10 SDK installed, publish a self-contained package for Windows x64:

```powershell
dotnet publish .\Projeto_0A.csproj -c Release -r win-x64 --self-contained true -o .\publish\win-x64
Compress-Archive -Path .\publish\win-x64\* -DestinationPath .\publish\Projeto_0A-win-x64.zip -Force
```

Upload `publish\Projeto_0A-win-x64.zip` as an asset when creating a GitHub Release. The download link at the beginning of this README points to an asset with this name in the latest Release.
