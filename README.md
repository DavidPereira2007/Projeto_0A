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
