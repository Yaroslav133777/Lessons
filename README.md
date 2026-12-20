# LessonsProject

### Консольное приложение для управления учебными занятиями.

[![Последний релиз](https://img.shields.io/github/v/release/Yaroslav133777/Lessons?display_name=tag&sort=semver)](https://github.com/Yaroslav133777/Lessons/releases/latest)

## Установка

Готовые сборки лежат на странице [Releases](https://github.com/Yaroslav133777/Lessons/releases/latest). В каждом релизе 12 архивов: 6 платформ × 2 варианта. Скачайте только нужный.

### Без .NET — всё уже внутри

| Система | Архитектура | Файл |
| --- | --- | --- |
| Windows | x64 | `LessonsProject-v1.0.0-windows-x64-standalone.zip` |
| Windows | arm64 | `LessonsProject-v1.0.0-windows-arm64-standalone.zip` |
| Linux | x64 | `LessonsProject-v1.0.0-linux-x64-standalone.zip` |
| Linux | arm64 | `LessonsProject-v1.0.0-linux-arm64-standalone.zip` |
| macOS | Apple Silicon | `LessonsProject-v1.0.0-macos-apple-silicon-standalone.zip` |
| macOS | Intel | `LessonsProject-v1.0.0-macos-intel-standalone.zip` |

### С .NET Runtime 11

| Система | Архитектура | Файл |
| --- | --- | --- |
| Windows | x64 | `LessonsProject-v1.0.0-windows-x64-requires-dotnet.zip` |
| Windows | arm64 | `LessonsProject-v1.0.0-windows-arm64-requires-dotnet.zip` |
| Linux | x64 | `LessonsProject-v1.0.0-linux-x64-requires-dotnet.zip` |
| Linux | arm64 | `LessonsProject-v1.0.0-linux-arm64-requires-dotnet.zip` |
| macOS | Apple Silicon | `LessonsProject-v1.0.0-macos-apple-silicon-requires-dotnet.zip` |
| macOS | Intel | `LessonsProject-v1.0.0-macos-intel-requires-dotnet.zip` |

* **`standalone`** — ничего устанавливать не нужно, все зависимости уже в архиве.
* **`requires-dotnet`** — лёгкий вариант, требует установленный [.NET Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0).

### Запуск

1. Распакуйте архив.
2. Дважды кликните по `LessonsProject.exe` (Windows) или `LessonsProject` (macOS/Linux).

Если macOS блокирует запуск: откройте **Системные настройки → Конфиденциальность и безопасность** и нажмите **«Всё равно открыть»**.

Если Windows показывает предупреждение SmartScreen, нажмите «Подробнее» → «Выполнить в любом случае».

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

Релиз создаётся автоматически: workflow [`.github/workflows/release.yml`](.github/workflows/release.yml) собирает 12 архивов для Windows (x64/arm64), Linux (x64/arm64) и macOS Apple Silicon/Intel (с .NET внутри и без него) и публикует GitHub Release.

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
