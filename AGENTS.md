# AGENTS.md

Инструкции для AI-агентов (Koda AI и др.) при работе с этим репозиторием.

## Перед выполнением любой задачи

1. Прочитай **этот файл** (`AGENTS.md`) целиком.
2. Прочитай **`README.md`** — это основной источник правды по архитектуре (MVVM), слоям, DI, структуре проекта и соглашениям. Действуй в соответствии с ним.
3. Если меняешь архитектуру, структуру папок, DI-регистрации, версии пакетов или соглашения — **обнови `README.md`** в том же изменении.

## Сборка и восстановление пакетов

> ### ⛔ ЗАПРЕЩЕНО: `dotnet build` / `dotnet restore` / `dotnet msbuild`
>
> **Запрет абсолютный и не снимается.** Никаких исключений, в том числе:
> - «для диагностики» — проверить, что именно падает;
> - «один раз, посмотрю на ошибку»;
> - после изменения кода, если уже собирал полным MSBuild.
>
> Любой запуск команды ломает сборку проекта и требует восстановления полным MSBuild
> (а это несколько минут ожидания). Это правило установлено владельцем репозитория.
>
> **Единственный допустимый способ сборки — полный MSBuild из Visual Studio** (см. ниже).

Проект — WPF на **.NET Framework 4.8** в **старом формате** (`Microsoft.CSharp.targets`, `ToolsVersion=15.0`). Поэтому:

- **НЕ используй `dotnet build` / `dotnet restore`.**
  SDK-восстановление кладёт `project.assets.json` в NuGet-формате, который классический MSBuild не читает. В результате появляются ложные ошибки `CS0234` / `CS0246` об отсутствующих ссылках (`Infrastructure.*`, `RM.Api`, `AutoMapper` и т. п.), хотя пакеты на месте.
- Если такие ошибки уже появились,原因是 — почти наверняка кто-то запустил `dotnet`; лечится только полным MSBuild restore:
  ```powershell
  & "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" RM.App.sln -t:Restore,Build -p:Configuration=Debug -v:m
  ```
- Используй **полный MSBuild из Visual Studio**:
  - скрипт-обёртка `.vscode/msbuild.ps1` (находит MSBuild через `vswhere`);
  - готовые задачи VS Code: `Restore NuGet`, `Build Debug`, `Build Release`, `Clean`;
  - либо напрямую:
    ```powershell
    & "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" RM.App.sln -t:Restore,Build -p:Configuration=Debug -v:m
    ```
- Если restore падает по сети (`NU1301`, `NU1900`, ошибка SSL к `api.nuget.org`) — просто повтори; скачанные пакеты кэшируются в `%USERPROFILE%\.nuget\packages`. Предупреждение `NU1900` (не удалось получить данные об уязвимостях) на сборку не влияет.
- Результат сборки: `RM.App\bin\Debug\RM.App.exe` (или `bin\Release\...`).

## Пакеты

- Версии пакетов задаются в `RM.App.csproj` (`<PackageReference>`).
- После изменения версии любого пакета (например, `RM.Api`) обязательно выполни restore **полным MSBuild** перед сборкой — иначе MSBuild будет ссылаться на старую версию из `obj`.

## Стиль

- Комментарии и документация — **на русском** (как в `README.md`).
- Новые файлы XAML/C# регистрируй в `RM.App.csproj` (проект старого формата): `<Page>` для `.xaml`, `<Compile>` для `.cs`.
