# LessonsProject

### Консольное приложение для управления учебными занятиями.

[![Последний релиз](https://img.shields.io/github/v/release/Yaroslav133777/Lessons?display_name=tag&sort=semver)](https://github.com/Yaroslav133777/Lessons/releases/latest)

## Установка

Готовые сборки лежат на странице [Releases](https://github.com/Yaroslav133777/Lessons/releases/latest). В каждом релизе 8 архивов: 4 платформы × 2 варианта. Скачайте только нужный.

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

* **`standalone`** — ничего устанавливать не нужно, все зависимости уже в архиве.
* **`requires-dotnet`** — лёгкий вариант, требует установленный [.NET Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0).

### Запуск

1. Распакуйте архив.
2. Запустите приложение:
   * **Windows:** двойной клик по `LessonsProject.exe` (или `LessonsProject.exe` в терминале).
   * **macOS / Linux:**
     ```bash
     chmod +x LessonsProject
     ./LessonsProject
     ```
3. Если macOS блокирует запуск неподписанного приложения:
   ```bash
   xattr -d com.apple.quarantine ./LessonsProject
   ```
   Если Windows показывает предупреждение SmartScreen, нажмите «Подробнее» → «Выполнить в любом случае».

Контрольные суммы архивов лежат в `SHA256SUMS.txt` на странице релиза:

```bash
shasum -a 256 -c SHA256SUMS.txt
```

Для варианта **`requires-dotnet`** приложение также можно запустить явно через рантайм:

```bash
dotnet LessonsProject.dll
```

### Логирование

Добавьте флаг `--log`, чтобы включить логирование:

```bash
./LessonsProject --log
```

## Сборка и запуск из исходников

### Требования

* .NET SDK 11.0+

```bash
dotnet build LessonsProject/LessonsProject.csproj -c Release
dotnet run --project LessonsProject/LessonsProject.csproj -c Release
```

## Тесты

```bash
dotnet test UnitTests/UnitTests.csproj -c Release
```

## Релиз

Релиз создаётся автоматически: workflow [`.github/workflows/release.yml`](.github/workflows/release.yml) собирает архивы для Windows, Linux и macOS (с .NET внутри и без него), считает контрольные суммы и публикует GitHub Release.

Чтобы выпустить новую версию, поставьте тег и отправьте его на GitHub:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Ручная публикация одного архива:

```bash
dotnet publish LessonsProject/LessonsProject.csproj -c Release -r osx-arm64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish
```
