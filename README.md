# Реверси (Отелло)

Игра «Реверси» для двух игроков (человек – человек) с подсказкой хода / игрой против компьютера.
Курсовой проект по ЭСКТ, НГТУ, ПМ-31.

## Технологии
C# + XAML, .NET 10, WPF, MVVM, ReactiveUI, xUnit.

## Структура
| Проект | Назначение |
|---|---|
| `src/Othello.Core` | Правила игры и ИИ, без зависимости от WPF |
| `src/Othello.App` | WPF-приложение (View, ViewModel) |
| `tests/Othello.Core.Tests` | Тесты логики |

## Запуск
```
dotnet build
dotnet run --project src/Othello.App
dotnet test
```

## Команда
- Родионов Кирилл — интерфейс (`Othello.App`)
- Палий Никита — ядро (`Othello.Core`, тесты)

## Правила работы
- В `main` напрямую не пушим: ветка `feature/...` → pull request → ревью второго участника.
- `src/Othello.Core/Contracts.cs` меняем только по договорённости.
