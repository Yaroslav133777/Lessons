## Установка

Выберите архив для своей системы:

- **Без .NET** — файл `*-self-contained.zip`: все зависимости уже внутри, ничего устанавливать не нужно.
- **С .NET Runtime 11** — файл `*-dotnet.zip`: лёгкий вариант, требует установленный [.NET Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0).

| Система | Архитектура | Без .NET | С .NET |
| --- | --- | --- | --- |
| Windows | x64 | `win-x64-self-contained.zip` | `win-x64-dotnet.zip` |
| Linux | x64 | `linux-x64-self-contained.zip` | `linux-x64-dotnet.zip` |
| macOS | Apple Silicon | `osx-arm64-self-contained.zip` | `osx-arm64-dotnet.zip` |
| macOS | Intel | `osx-x64-self-contained.zip` | `osx-x64-dotnet.zip` |

После распаковки запустите `LessonsProject.exe` (Windows) или `./LessonsProject` (macOS/Linux). На macOS может понадобиться `xattr -d com.apple.quarantine ./LessonsProject`.

Подробная инструкция — в [README](https://github.com/Yaroslav133777/Lessons/blob/main/README.md#установка).
