# LessonsProject

### Консольное приложение для управления учебными занятиями.

## Требования

### .NET SDK 11.0+

## Сборка и запуск

```bash
dotnet build LessonsProject.sln -c Release
dotnet run --project LessonsProject/LessonsProject.csproj -c Release
```

### Запуск с логированием: добавьте `--log`.

## Тесты

```bash
dotnet test LessonsProject.sln -c Release
```

## Релиз

### Публикация:

```bash
dotnet publish LessonsProject/LessonsProject.csproj -c Release -o ./publish
```
