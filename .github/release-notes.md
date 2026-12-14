## Установка

В релизе 8 архивов: по два на каждую платформу. Скачайте только нужный.

### Без .NET — всё уже внутри

| Система | Архитектура | Файл |
| --- | --- | --- |
| Windows | x64 | `LessonsProject-vX.Y.Z-windows-x64-standalone.zip` |
| Linux | x64 | `LessonsProject-vX.Y.Z-linux-x64-standalone.zip` |
| macOS | Apple Silicon (M1/M2/M3/M4) | `LessonsProject-vX.Y.Z-macos-apple-silicon-standalone.zip` |
| macOS | Intel | `LessonsProject-vX.Y.Z-macos-intel-standalone.zip` |

### С .NET Runtime 11

| Система | Архитектура | Файл |
| --- | --- | --- |
| Windows | x64 | `LessonsProject-vX.Y.Z-windows-x64-requires-dotnet.zip` |
| Linux | x64 | `LessonsProject-vX.Y.Z-linux-x64-requires-dotnet.zip` |
| macOS | Apple Silicon (M1/M2/M3/M4) | `LessonsProject-vX.Y.Z-macos-apple-silicon-requires-dotnet.zip` |
| macOS | Intel | `LessonsProject-vX.Y.Z-macos-intel-requires-dotnet.zip` |

Для варианта `requires-dotnet` нужен [.NET Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0).

### Запуск

1. Распакуйте архив.
2. Запустите `LessonsProject.exe` (Windows) или `./LessonsProject` (macOS/Linux).
3. На macOS при блокировке неподписанного приложения выполните:
   ```bash
   xattr -d com.apple.quarantine ./LessonsProject
   ```

Контрольные суммы всех архивов — в `SHA256SUMS.txt`.

Подробная инструкция — в [README](https://github.com/Yaroslav133777/Lessons/blob/main/README.md#установка).
