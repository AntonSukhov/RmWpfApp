# RmWpfApp

WPF-приложение (**.NET Framework 4.8**, C#), построенное по паттерну **MVVM** с внедрением зависимостей через **Microsoft.Extensions.DependencyInjection**, для просмотра и управления **справочниками**: единицы работ, виды работ и исполнители договоров. Для видов работ реализованы сценарии создания, редактирования и удаления записей; изменение выполняется через модальное диалоговое окно. Справочник исполнителей договоров пока реализует только отображение (чтение) списка.

---

## Содержание

1. [Общая архитектура](#общая-архитектура)
2. [Структура проекта](#структура-проекта)
3. [Диаграмма зависимостей](#диаграмма-зависимостей)
4. [Диаграмма классов домена](#диаграмма-классов-домена)
5. [Внедрение зависимостей (Microsoft.Extensions.DependencyInjection)](#внедрение-зависимостей-microsoftextensionsdependencyinjection)
6. [Сборка и запуск](#сборка-и-запуск)

---

## Общая архитектура

Проект реализует паттерн **MVVM** (Model – View – ViewModel) поверх WPF. Views знают только о своих ViewModels; ViewModels работают с сервисами и моделями исключительно через **абстракции** (интерфейсы). Конкретные реализации связываются только в точке композиции — `App.OnStartup` совместно с `ServiceCollectionExtensions`.

```mermaid
flowchart TB
    User["👤 Пользователь<br/>(мышь / клавиатура)"]

    subgraph Presentation ["Слой представления"]
        Views["Views<br/>(ApplicationWindow, WorkUnitsView,<br/>WorkTypesView, PerformersView,<br/>AboutWindow, EditWorkTypeWindow)"]
    end

    subgraph ViewModelLayer ["Слой ViewModel"]
        ViewModels["ViewModels<br/>(ApplicationWindowViewModel,<br/>WorkUnitsViewModel,<br/>WorkTypesViewModel,<br/>EditWorkTypeWindowViewModel,<br/>PerformersViewModel,<br/>AboutWindowViewModel)"]
        Commands["Commands<br/>(RelayCommand : ICommand)"]
    end

    subgraph Services ["Слой сервисов"]
        WindowService["WindowService : IWindowService"]
        RegionService["RegionService : IRegionService"]
        DialogService["DialogService : IDialogService"]
        NotificationService["NotificationService<br/>: INotificationService"]
        ApiServices["Api Services<br/>(IWorkUnitService,<br/>IWorkTypeService,<br/>IPerformerService)"]
    end

    subgraph Models ["Слой моделей"]
        ModelsLayer["Models<br/>(WorkUnit, WorkType, Performer)"]
    end

    subgraph Infrastructure ["Инфраструктура"]
        DI["ServiceCollectionExtensions<br/>(DI-контейнер)"]
        Factories["Factories<br/>(ViewModelFactory-и)"]
        Containers["Dependencies<br/>(WorkTypes, Performers:<br/>Container, Services,<br/>Factories, Mappers)"]
        Mapping["Mapping<br/>(WorkUnitMappingProfile,<br/>WorkTypeMappingProfile,<br/>PerformerMappingProfile)<br/>IMapper"]
        Common["Common<br/>(Infrastructure.MvvmBase,<br/>Infrastructure.Wpf,<br/>Infrastructure.Foundation)"]
    end

    User -->|взаимодействует с| Views
    Views -->|привязка данных| ViewModels
    ViewModels -->|выставляют| Commands
    ViewModels -->|вызов через интерфейсы| ApiServices
    ViewModels -->|уведомления через| NotificationService
    ViewModels -->|создание окон через| Factories
    ViewModels -->|открытие диалога через| DialogService
    ViewModels -->|получают зависимости из| Containers
    Containers -->|группируют| ApiServices
    Containers -->|группируют| Factories
    Factories -->|DI-разрешение| DI
    ApiServices -->|возвращает| ModelsLayer
    ViewModels -->|привязка к| ModelsLayer
    ViewModels -->|отображение через| RegionService
    RegionService -->|создаёт| Views
    DialogService -->|создаёт| Views
    Common --- ViewModels
    Common --- ModelsLayer
```

**Ключевые принципы:**

| Принцип | Реализация |
|---|---|
| Разделение ответственности | `View` (только UI) / `ViewModel` (презентационная логика) / `Model` (данные) / `Service` (API и UI-обёртки) |
| Инверсия зависимостей | ViewModels зависят от `IWindowService`, `IRegionService`, `IDialogService`, `INotificationService`, `IWorkUnitService` и др. — не от реализаций |
| Группировка зависимостей | ViewModel модуля, работающего с API-сервисом и маппером, получает `Container` (`Dependencies/<Модуль>/`) c `Services`, `Factories`, `Mappers` — примеры: `WorkTypesViewModel`, `PerformersViewModel` |
| Composition Root | Все привязки «интерфейс → реализация» в `Extensions/ServiceCollectionExtensions.cs` |
| Тестируемость | ViewModels не содержат прямых вызовов UI-типов WPF, что позволяет покрывать их юнит-тестами с моками |
| Наблюдаемые привязки | `NotifyPropertyChangedBase`, `NotifyPropertyChangedValueStoreBase` и `LoadingViewModelBase` генерируют `PropertyChanged` для data binding |

---

## Структура проекта

```
RmWpfApp/
├── RM.App.sln               # Решение (1 проект)
├── README.md
└── RM.App/
    ├── App.xaml             # Ресурсы приложения + точка входа (App.xaml.cs)
    ├── App.config           # Конфигурация (appSettings: RmWebApiBaseUrl)
    ├── RM.App.csproj        # Проект (net48, WPF, PackageReference)
    ├── Dependencies/
    │   ├── Performers/
    │   │   ├── Container.cs             # Контейнер зависимостей модуля
    │   │   ├── Services.cs              # Группа сервисов
    │   │   └── Mappers.cs               # Группа мапперов
    │   └── WorkTypes/
    │       ├── Container.cs             # Контейнер зависимостей модуля
    │       ├── Services.cs              # Группа сервисов
    │       ├── Factories.cs             # Группа фабрик
    │       └── Mappers.cs               # Группа мапперов
    ├── Enums/
    │   └── DialogMode.cs    # Create / Edit для диалогового окна
    ├── Extensions/
    │   └── ServiceCollectionExtensions.cs  # DI-регистрации
    ├── Factories/
    │   ├── IWorkUnitsViewModelFactory.cs
    │   ├── WorkUnitsViewModelFactory.cs
    │   ├── IWorkTypesViewModelFactory.cs
    │   ├── WorkTypesViewModelFactory.cs
    │   ├── IEditWorkTypeWindowViewModelFactory.cs
    │   ├── EditWorkTypeWindowViewModelFactory.cs
    │   ├── IPerformersViewModelFactory.cs
    │   ├── PerformersViewModelFactory.cs
    │   ├── ICreatePerformerWindowViewModelFactory.cs
    │   ├── CreatePerformerWindowViewModelFactory.cs
    │   ├── IEditPerformerWindowViewModelFactory.cs
    │   ├── EditPerformerWindowViewModelFactory.cs
    │   ├── IAboutWindowViewModelFactory.cs
    │   └── AboutWindowViewModelFactory.cs
    ├── Mapping/
    │   └── Profiles/
    │       ├── WorkUnitMappingProfile.cs  # AutoMapper
    │       ├── WorkTypeMappingProfile.cs  # AutoMapper
    │       └── PerformerMappingProfile.cs # AutoMapper
    ├── Models/
    │   ├── WorkUnit.cs
    │   ├── WorkType.cs
    │   └── Performer.cs
    ├── Resources/
    │   └── Converters.xaml               # ResourceDictionary конвертеров (подключён в App.xaml)


    ├── ViewModels/
    │   ├── ApplicationWindowViewModel.cs
    │   ├── WorkUnitsViewModel.cs
    │   ├── WorkTypesViewModel.cs
    │   ├── EditWorkTypeWindowViewModel.cs
    │   ├── CreatePerformerWindowViewModel.cs
    │   ├── EditPerformerWindowViewModel.cs
    │   ├── PerformersViewModel.cs
    │   └── AboutWindowViewModel.cs
    ├── Views/
    │   ├── ApplicationWindow.xaml / .xaml.cs
    │   ├── AboutWindow.xaml / .xaml.cs
    │   ├── EditWorkTypeWindow.xaml / .xaml.cs
    │   ├── CreatePerformerWindow.xaml / .xaml.cs
    │   ├── EditPerformerWindow.xaml / .xaml.cs
    │   ├── WorkUnitsView.xaml / .xaml.cs
    │   ├── WorkTypesView.xaml / .xaml.cs
    │   └── PerformersView.xaml / .xaml.cs
    └── Properties/          # AssemblyInfo, Resources, Settings
```

| Папка / Файл | Слой | Назначение |
|---|---|---|
| `App.xaml.cs` | Точка входа | Строит `IServiceCollection`, собирает `ServiceProvider`, создаёт главное окно и запускает приложение |
| `Views/` | View | WPF-окна и пользовательские элементы (`ApplicationWindow` — главное окно с Menu/ToolBar/TabControl, `WorkUnitsView`, `WorkTypesView`, `PerformersView` — UserControl для вкладок, `AboutWindow` — модальное окно «О программе», `EditWorkTypeWindow` — модальное окно создания/редактирования вида работ, `CreatePerformerWindow` — модальное окно создания исполнителя договоров, `EditPerformerWindow` — модальное окно просмотра/редактирования исполнителя договоров) |
| `ViewModels/` | ViewModel | Презентационная логика (`ApplicationWindowViewModel`, `WorkUnitsViewModel`, `WorkTypesViewModel`, `EditWorkTypeWindowViewModel`, `PerformersViewModel`, `AboutWindowViewModel`), выставляют `RelayCommand` |
| `Models/` | Model | Доменные данные (`WorkUnit`: Id, Name; `WorkType`: Id, Name, WorkUnit; `Performer`: Id, EntityId, Surname, Name, Patronymic, Gender, Snils, Inn, паспортные данные — PassportNumber, PassportSeries, PassportIssuePlace, PassportIssueDate, PassportDepartmentCode, PassportBirthPlace, PassportBirthDate, PassportRegistrationPlace; аудиторские — CreateDate, EditDate, Creator, Editor) |
| `Enums/` | Model | Вспомогательные перечисления (`DialogMode`: `Create` / `Edit`) |
| `Factories/` | Инфраструктура | `I*ViewModelFactory` / `*ViewModelFactory` — создают ViewModels из DI-scope |
| `Dependencies/` | Инфраструктура | Контейнеры зависимостей по модулям (`Dependencies/WorkTypes`, `Dependencies/Performers`): группируют `Services`, `Factories` и `Mappers`, чтобы передать ViewModel одним параметром |
| `Extensions/` | Инфраструктура | `ServiceCollectionExtensions` — DI-регистрации (API-клиенты, сервисы, UI-объекты, конфигурации, контейнеры зависимостей, ViewModel-фабрики, AutoMapper); `ApiExceptionExtensions` — распознавание ошибок валидации (HTTP 422) и разбор `ValidationProblemDetails` из тела ответа |
| `Mapping/` | Инфраструктура | AutoMapper-профили `WorkUnitMappingProfile` (`WorkUnitResponse` → `WorkUnit`), `WorkTypeMappingProfile` (`WorkTypeResponse` → `WorkType`) и `PerformerMappingProfile` (`PerformerResponse` → `Performer`, `Performer` → `PerformerCreationRequest` с явным правилом для nullable-дат) |
| `Resources/` | View | `ResourceDictionary`-и, подключаемые в `App.xaml`; конвертеры значений объявляются только здесь (`Resources/Converters.xaml`) |

### Базовые классы (Infrastructure.MvvmBase)

| Класс | Назначение |
|---|---|
| `NotifyPropertyChangedBase` | Абстрактный базовый класс: реализует `INotifyPropertyChanged`, методы `GetValue<T>()` / `SetValue<T>(value)` |
| `NotifyPropertyChangedValueStoreBase` | Наследник `NotifyPropertyChangedBase`: поддерживает strongly-typed свойства с ключами (именами), методы `GetValue<T>(propertyName)` / `SetValue(value, propertyName)` |
| `LoadingViewModelBase` | Базовый класс ViewModel (`Infrastructure.Mvvm.ViewModels`) со свойством `IsLoading` — используется для `LoadingAdornerHelper.IsLoading` в XAML |
| `RelayCommand` | `ICommand` с делегатами `execute`/`canExecute` |

---

## Диаграмма зависимостей

Направление стрелки означает «зависит от». ViewModels и Models зависят только от абстракций и `Common`; конкретные сервисы и DI-контейнер известны только `App.OnStartup` и `ServiceCollectionExtensions`.

```mermaid
flowchart TD
    App["App.xaml.cs<br/>(точка входа)"]
    Views["Views<br/>(ApplicationWindow,<br/>WorkUnitsView, WorkTypesView,<br/>PerformersView, AboutWindow,<br/>EditWorkTypeWindow)"]
    ViewModels["ViewModels<br/>(ApplicationWindowViewModel,<br/>WorkUnitsViewModel,<br/>WorkTypesViewModel,<br/>EditWorkTypeWindowViewModel,<br/>PerformersViewModel,<br/>AboutWindowViewModel)"]
    Models["Models<br/>(WorkUnit, WorkType, Performer)"]
    Factories["Factories<br/>(I*ViewModelFactory)"]
    Containers["Dependencies<br/>(WorkTypes, Performers:<br/>Container, Services,<br/>Factories, Mappers)"]
    Services["Services<br/>(реализации)"]
    ServiceAbstractions["Интерфейсы сервисов<br/>(IWindowService, IRegionService,<br/>IDialogService, INotificationService,<br/>IWorkUnitService,<br/>IWorkTypeService,<br/>IPerformerService)"]
    Common["Common<br/>(Infrastructure.MvvmBase,<br/>Infrastructure.Wpf,<br/>Infrastructure.Foundation)"]
    DI["Extensions<br/>(ServiceCollectionExtensions)"]

    App --> Views
    App --> ViewModels
    App --> Factories
    App --> Containers
    App --> DI
    Views --> ViewModels
    ViewModels --> ServiceAbstractions
    ViewModels --> Models
    ViewModels --> Common
    ViewModels --> Containers
    Models --> Common
    Factories --> ServiceAbstractions
    Factories --> ViewModels
    Containers --> Factories
    Containers --> ServiceAbstractions
    DI --> Services
    Services -.->|реализуют| ServiceAbstractions

    style App fill:#4472c4,color:#fff
    style ServiceAbstractions fill:#70ad47,color:#fff
    style Services fill:#ed7d31
    style DI fill:#ed7d31
```

---

## Диаграмма классов домена

Сквозной путь данных: `IWorkUnitService` / `IWorkTypeService` / `IPerformerService` (API) → `WorkUnit` / `WorkType` / `Performer` → `WorkUnitsViewModel` / `WorkTypesViewModel` / `PerformersViewModel` → привязка данных → `WorkUnitsView` / `WorkTypesView` / `PerformersView`. ViewModel не обращается к UI-типам WPF напрямую.

```mermaid
classDiagram
    direction TB

    class IWorkUnitService {
        <<interface>>
        +GetAllAsync() Task~IList~WorkUnitResponse~~
        +GetByIdAsync(short) Task~WorkUnitResponse~
    }
    class IWorkTypeService {
        <<interface>>
        +GetAllAsync(PageOptionsRequest) Task~IList~WorkTypeResponse~~
        +CreateAsync(WorkTypeCreationRequest) Task~Guid~
        +DeleteAsync(Guid) Task
    }
    class IPerformerService {
        <<interface>>
        +GetAllAsync(PageOptionsRequest) Task~IReadOnlyCollection~PerformerResponse~~
        +GetByIdAsync(Guid) Task~PerformerResponse~
        +CreateAsync(PerformerCreationRequest) Task~Guid~
        +DeleteAsync(Guid) Task
    }

    class INotificationService {
        <<interface>>
        +Show(message, title, buttons, icon) NotificationResult
    }
    class IDialogService {
        <<interface>>
        +Show~T~(viewModel) DialogResult
    }
    class IWindowService {
        <<interface>>
        +Show(viewModel)
    }
    class IRegionService {
        <<interface>>
        +Show(viewModel)
        +CloseAll()
    }
    class IMapper~TIn, TOut~ {
        <<interface>>
        +Map(source) TOut
    }

    class NotifyPropertyChangedBase {
        <<abstract>>
        +GetValue~T~() T
        +SetValue~T~(value)
    }
    class NotifyPropertyChangedValueStoreBase {
        <<abstract>>
        +GetValue~T~(propertyName) T
        +SetValue~T~(value, propertyName)
    }
    class LoadingViewModelBase {
        <<abstract>>
        +IsLoading : bool
    }

class WorkUnit {
        +Id : short
        +Name : string
    }
    class WorkType {
        +Id : Guid
        +Name : string
        +WorkUnit : WorkUnit
    }
    class Performer {
        +Id : Guid
        +EntityId : Guid
        +Surname : string
        +Name : string
        +Patronymic : string
        +Gender : GenderEnum
        +Snils : string
        +Inn : string
        +PassportNumber : string
        +PassportSeries : string
        +PassportIssuePlace : string
        +PassportIssueDate : DateTime?
        +PassportDepartmentCode : string
        +PassportBirthPlace : string
        +PassportBirthDate : DateTime?
        +PassportRegistrationPlace : string
        +CreateDate : DateTime
        +EditDate : DateTime?
        +Creator : string
        +Editor : string
    }

    class ApplicationWindowViewModel {
        -_windowService : IWindowService
        -_regionService : IRegionService
        -_workUnitsViewModelFactory : IWorkUnitsViewModelFactory
        -_workTypesViewModelFactory : IWorkTypesViewModelFactory
        -_performersViewModelFactory : IPerformersViewModelFactory
        -_aboutWindowViewModelFactory : IAboutWindowViewModelFactory
        +WindowTitle : string
        +ShowAboutCommand : RelayCommand
        +ShowWorkUnitsCommand : RelayCommand
        +ShowWorkTypesCommand : RelayCommand
        +ShowPerformersCommand : RelayCommand
        +CloseRegionItemsCommand : RelayCommand
    }

    class WorkUnitsViewModel {
        -_workUnitService : IWorkUnitService
        -_workUnitMapper : IMapper~WorkUnitResponse, WorkUnit~
        -_notificationService : INotificationService
        +WorkUnits : ObservableCollection~WorkUnit~
        +ReloadWorkUnitsCommand : RelayCommand
        -ExecuteReloadWorkUnits(obj)
    }

    class WorkTypesViewModel {
        -_container : Container
        +WorkTypes : ObservableCollection~WorkType~
        +SelectedWorkType : WorkType
        +ReloadWorkTypesCommand : RelayCommand
        +CreateWorkTypeCommand : RelayCommand
        +DeleteWorkTypeCommand : RelayCommand
        -ExecuteReloadWorkTypes(obj)
        -ExecuteCreateWorkType(obj)
        -ExecuteDeleteWorkType(obj)
        -CanExecuteDeleteWorkType(obj) bool
    }

    class EditWorkTypeWindowViewModel {
        -_workUnitService : IWorkUnitService
        -_notificationService : INotificationService
        -_workUnitMapper : IMapper~WorkUnitResponse, WorkUnit~
        -_emptyWorkUnit : WorkUnit
        +RequestClose : event
        +DialogMode : DialogMode
        +WindowTitle : string
        +WorkTypeName : string
        +WorkUnits : ObservableCollection~WorkUnit~
        +SelectedWorkUnit : WorkUnit
        +ResultWorkUnit : WorkUnit
        +ReloadWorkUnitsCommand : RelayCommand
        +SaveWorkTypeCommand : RelayCommand
    }

    class PerformersViewModel {
        -_container : Container
        +Performers : ObservableCollection~Performer~
        +ReloadPerformersCommand : RelayCommand
        +CreatePerformerCommand : RelayCommand
        +DeletePerformerCommand : RelayCommand
        -ExecuteReloadPerformers(obj)
        -ExecuteCreatePerformer(obj)
        -ExecuteDeletePerformer(obj)
    }

    class AboutWindowViewModel {
        +WindowTitle : string
    }

    class IWorkUnitsViewModelFactory {
        <<interface>>
        +Create() WorkUnitsViewModel
    }
    class WorkUnitsViewModelFactory {
        -_workUnitService : IWorkUnitService
        -_workUnitMapper : IMapper~WorkUnitResponse, WorkUnit~
        -_notificationService : INotificationService
        +Create() WorkUnitsViewModel
    }

    class IWorkTypesViewModelFactory {
        <<interface>>
        +Create() WorkTypesViewModel
    }
    class WorkTypesViewModelFactory {
        -_container : Container
        +Create() WorkTypesViewModel
    }

    class IEditWorkTypeWindowViewModelFactory {
        <<interface>>
        +Create(dialogMode) EditWorkTypeWindowViewModel
    }
    class EditWorkTypeWindowViewModelFactory {
        -_workUnitService : IWorkUnitService
        -_notificationService : INotificationService
        -_workUnitMapper : IMapper~WorkUnitResponse, WorkUnit~
        +Create(dialogMode) EditWorkTypeWindowViewModel
    }

    class IPerformersViewModelFactory {
        <<interface>>
        +Create() PerformersViewModel
    }
    class PerformersViewModelFactory {
        -_container : Container
        +Create() PerformersViewModel
    }

    class IAboutWindowViewModelFactory {
        <<interface>>
        +Create() AboutWindowViewModel
    }
    class AboutWindowViewModelFactory {
        +Create() AboutWindowViewModel
    }

    class Container {
        +Factories : Factories
        +Services : Services
        +Mappers : Mappers
    }
    class Factories {
        +EditWorkTypeWindowViewModelFactory : IEditWorkTypeWindowViewModelFactory
    }
    class Services {
        +WorkTypeService : IWorkTypeService
        +WorkUnitService : IWorkUnitService
        +NotificationService : INotificationService
        +DialogService : IDialogService
    }
    class Mappers {
        +WorkTypeMapper : IMapper~WorkTypeResponse, WorkType~
        +WorkUnitMapper : IMapper~WorkUnitResponse, WorkUnit~
    }

    class ApplicationWindow {
        <<Window>>
        +ContentTabs : TabControl
    }
    class WorkUnitsView {
        <<UserControl>>
        +OnLoaded()
    }
    class WorkTypesView {
        <<UserControl>>
        +OnLoaded()
    }
    class EditWorkTypeWindow {
        <<Window>>
        +OnLoaded()
        +OnDataContextChanged()
        +OnRequestClose()
    }
    class PerformersView {
        <<UserControl>>
        +OnLoaded()
    }
    class AboutWindow {
        <<Window>>
    }

    NotifyPropertyChangedBase <|-- NotifyPropertyChangedValueStoreBase
    NotifyPropertyChangedValueStoreBase <|-- WorkUnit
    NotifyPropertyChangedValueStoreBase <|-- WorkType
    NotifyPropertyChangedValueStoreBase <|-- Performer
    NotifyPropertyChangedValueStoreBase <|-- AboutWindowViewModel
    NotifyPropertyChangedValueStoreBase <|-- ApplicationWindowViewModel
    LoadingViewModelBase <|-- WorkUnitsViewModel
    LoadingViewModelBase <|-- WorkTypesViewModel
    LoadingViewModelBase <|-- EditWorkTypeWindowViewModel
    LoadingViewModelBase <|-- PerformersViewModel

    IWorkUnitService <|.. WorkUnitService
    IWorkTypeService <|.. WorkTypeService
    IPerformerService <|.. PerformerService
    INotificationService <|.. NotificationService
    IDialogService <|.. DialogService
    IWindowService <|.. WindowService
    IRegionService <|.. RegionService
    IWorkUnitsViewModelFactory <|.. WorkUnitsViewModelFactory
    IWorkTypesViewModelFactory <|.. WorkTypesViewModelFactory
    IEditWorkTypeWindowViewModelFactory <|.. EditWorkTypeWindowViewModelFactory
    IPerformersViewModelFactory <|.. PerformersViewModelFactory
    IAboutWindowViewModelFactory <|.. AboutWindowViewModelFactory

    WorkUnitsViewModelFactory --> WorkUnitService : внедряет
    WorkUnitsViewModelFactory --> IMapper : внедряет
    WorkUnitsViewModelFactory --> INotificationService : внедряет
    WorkTypesViewModelFactory --> Container : внедряет
    PerformersViewModelFactory --> Container : внедряет
    EditWorkTypeWindowViewModelFactory --> IWorkUnitService : внедряет
    EditWorkTypeWindowViewModelFactory --> INotificationService : внедряет

    WorkUnitsViewModel --> IWorkUnitService : зависит от
    WorkUnitsViewModel --> IMapper~WorkUnitResponse,WorkUnit~ : зависит от
    WorkUnitsViewModel --> INotificationService : зависит от
    WorkUnitsViewModel --> WorkUnit : ObservableCollection
    WorkTypesViewModel --> Container : зависит от
    WorkTypesViewModel --> WorkType : ObservableCollection
    PerformersViewModel --> Container : зависит от
    PerformersViewModel --> Performer : ObservableCollection
    EditWorkTypeWindowViewModel --> IWorkUnitService : зависит от
    EditWorkTypeWindowViewModel --> INotificationService : зависит от
    EditWorkTypeWindowViewModel --> IMapper~WorkUnitResponse,WorkUnit~ : зависит от
    EditWorkTypeWindowViewModel --> WorkUnit : ObservableCollection
    ApplicationWindowViewModel --> IWindowService : зависит от
    ApplicationWindowViewModel --> IRegionService : зависит от
    ApplicationWindowViewModel --> IWorkUnitsViewModelFactory : зависит от
    ApplicationWindowViewModel --> IWorkTypesViewModelFactory : зависит от
    ApplicationWindowViewModel --> IPerformersViewModelFactory : зависит от
    ApplicationWindowViewModel --> IAboutWindowViewModelFactory : зависит от

    WorkTypesViewModelFactory --> WorkTypesViewModel : создаёт
    PerformersViewModelFactory --> PerformersViewModel : создаёт
    EditWorkTypeWindowViewModelFactory --> EditWorkTypeWindowViewModel : создаёт

    Container --> Factories : содержит
    Container --> Services : содержит
    Container --> Mappers : содержит

    WorkUnitsView --> WorkUnitsViewModel : привязка данных
    WorkTypesView --> WorkTypesViewModel : привязка данных
    PerformersView --> PerformersViewModel : привязка данных
    EditWorkTypeWindow --> EditWorkTypeWindowViewModel : привязка данных
    ApplicationWindow --> ApplicationWindowViewModel : привязка данных
    AboutWindow --> AboutWindowViewModel : привязка данных

    style IWorkUnitService fill:#70ad47,color:#fff
    style IWorkTypeService fill:#70ad47,color:#fff
    style IPerformerService fill:#70ad47,color:#fff
    style INotificationService fill:#70ad47,color:#fff
    style IDialogService fill:#70ad47,color:#fff
    style IWindowService fill:#70ad47,color:#fff
    style IRegionService fill:#70ad47,color:#fff
    style IWorkUnitsViewModelFactory fill:#70ad47,color:#fff
    style IWorkTypesViewModelFactory fill:#70ad47,color:#fff
    style IEditWorkTypeWindowViewModelFactory fill:#70ad47,color:#fff
    style IPerformersViewModelFactory fill:#70ad47,color:#fff
    style IAboutWindowViewModelFactory fill:#70ad47,color:#fff
    style WorkUnit fill:#ed7d31
    style WorkType fill:#ed7d31
    style Performer fill:#ed7d31
    style ApplicationWindowViewModel fill:#ed7d31
    style WorkUnitsViewModel fill:#ed7d31
    style WorkTypesViewModel fill:#ed7d31
    style EditWorkTypeWindowViewModel fill:#ed7d31
    style PerformersViewModel fill:#ed7d31
```

---

## Внедрение зависимостей (Microsoft.Extensions.DependencyInjection)

Контейнер строится при запуске приложения в `App.OnStartup()`. Сервисы регистрируются через методы-расширения `IServiceCollection` в `ServiceCollectionExtensions`.

```mermaid
flowchart LR
    Start["App.OnStartup"] --> Services["ServiceCollectionExtensions"]
    Services --> Http["RegisterHttpClients<br/>(HttpClient с BaseAddress)"]
    Services --> RegServices["RegisterServices<br/>(WindowService, RegionService,<br/>NotificationService, DialogService,<br/>API-сервисы)"]
    Services --> RegUi["RegisterUiObjects<br/>(ApplicationWindow, Views)"]
    Services --> RegConfig["RegisterUiConfigurations<br/>(WindowConfiguration,<br/>RegionItemConfiguration,<br/>DialogConfiguration)"]
    Services --> RegContainers["RegisterDependencyContainers<br/>(Container, Services,<br/>Factories, Mappers)"]
    Services --> RegFactories["RegisterFactories<br/>(*ViewModelFactory)"]
    Services --> RegVM["RegisterViewModels<br/>(ApplicationWindowViewModel,<br/>AboutWindowViewModel)"]
    Services --> RegMapping["RegisterAutoMapperProfiles<br/>(WorkUnitMappingProfile,<br/>WorkTypeMappingProfile,<br/>PerformerMappingProfile,<br/>IMapper)"]
    RegFactories --> Resolve["Resolve все зависимости<br/>из контейнера"]
    Resolve --> MainWindow["ApplicationWindow +<br/>ApplicationWindowViewModel"]
```

### Регистрации (`ServiceCollectionExtensions.cs`)

| Метод | Регистрация | Lifetime |
|---|---|---|
| `RegisterHttpClients` | HttpClient `"RmWebApi"` с `BaseAddress` из `App.config` (ключ `RmWebApiBaseUrl`) и `Timeout` 30 сек | Transient (через `AddHttpClient`) |
| `RegisterServices` | `IWorkTypeService → WorkTypeService`, `IWorkUnitService → WorkUnitService`, `IPerformerService → PerformerService`, `INotificationService → MessageBoxNotificationService`, `IDialogService → DialogService`, `IWindowService → WindowService`, `IRegionService → RegionService` | Transient / Singleton |
| `RegisterUiObjects` | `ApplicationWindow`, `AboutWindow`, `EditWorkTypeWindow`, `WorkUnitsView`, `WorkTypesView`, `PerformersView`, `EditPerformerWindow`, `CreatePerformerWindow` | Singleton / Transient |
| `RegisterUiConfigurations` | `Dictionary<Type, WindowConfiguration>`, `Dictionary<Type, RegionItemConfiguration>`, `Dictionary<Type, DialogConfiguration>` (включая `EditPerformerWindowViewModel` и `CreatePerformerWindowViewModel`) | Singleton |
| `RegisterDependencyContainers` | `WorkTypes.Services`, `WorkTypes.Factories`, `WorkTypes.Mappers`, `WorkTypes.Container`, `Performers.Services`, `Performers.Mappers`, `Performers.Container` | Singleton |
| `RegisterViewModels` | `ApplicationWindowViewModel`, `AboutWindowViewModel` | Singleton / Transient |
| `RegisterFactories` | `IWorkUnitsViewModelFactory → WorkUnitsViewModelFactory`, `IWorkTypesViewModelFactory → WorkTypesViewModelFactory`, `IEditWorkTypeWindowViewModelFactory → EditWorkTypeWindowViewModelFactory`, `IPerformersViewModelFactory → PerformersViewModelFactory`, `ICreatePerformerWindowViewModelFactory → CreatePerformerWindowViewModelFactory`, `IEditPerformerWindowViewModelFactory → EditPerformerWindowViewModelFactory`, `IAboutWindowViewModelFactory → AboutWindowViewModelFactory` | Singleton |
| `RegisterAutoMapperProfiles` | `WorkUnitMappingProfile`, `WorkTypeMappingProfile`, `PerformerMappingProfile`, `IMapper<,> → Mapper<,>` | Singleton |

### Соглашение по добавлению нового ViewModel-модуля

1. Создать `ViewModel` (наследник `LoadingViewModelBase` или `NotifyPropertyChangedBase`) и `UserControl` (View).
2. Если число внедряемых зависимостей превышает 5, создать контейнер зависимостей: `Dependencies/<Модуль>/Services`, `Dependencies/<Модуль>/Factories`, `Dependencies/<Модуль>/Mappers`, `Dependencies/<Модуль>/Container`.
3. Зарегистрировать контейнер в `RegisterDependencyContainers()`.
4. Добавить метод `Create()` в интерфейс `I*ViewModelFactory` и реализацию `*ViewModelFactory`.
5. Зарегистрировать фабрику в `RegisterFactories()`.
6. Зарегистрировать ViewModel и View в `RegisterViewModels()` / `RegisterUiObjects()`.
7. Добавить `RegionItemConfiguration` в `RegisterUiConfigurations()` (для отображения во вкладках).
8. Добавить `RelayCommand` и пункт меню в `ApplicationWindowViewModel` и `ApplicationWindow.xaml`.

### Соглашение по добавлению конвертера значений

1. Сначала искать готовый конвертер в WPF (`System.Windows.Controls.BooleanToVisibilityConverter`, `System.Windows.Controls.AlternationConverter` и др.) и использовать его — собственный класс не создаётся.
2. Экземпляр объявлять **только** в `Resources/Converters.xaml` — словарь уже подключён в `App.xaml`, поэтому конвертер доступен из любого View по `StaticResource` без повторных объявлений в `Window.Resources` / `UserControl.Resources`.
3. Собственный `IValueConverter` создавать в `Converters/` с XML-документацией, только если библиотечного аналога нет или он отличается по поведению (обратное преобразование, явная обработка `null`, поддержка `ConverterParameter`).
4. Новый файл XAML регистрировать в `RM.App.csproj` элементом `<Page>` (проект старого формата), C#-файл — элементом `<Compile>`.



---

## Сборка и запуск

```bash
```bash
# Сборка через MSBuild (проект старого формата, требует .NET Framework 4.8 targeting pack)
msbuild RM.App.sln /p:Configuration=Debug

# Либо сборка в Visual Studio (Ctrl+Shift+B)

# Запуск собранного исполняемого файла
RM.App\bin\Debug\RM.App.exe
```

> **ВАЖНО — ЗАПРЕЩЕНО:** `dotnet build` / `dotnet restore` / `dotnet msbuild` для этого проекта использовать нельзя **ни при каких условиях**, включая «проверить ошибку» или «посмотреть вывод». SDK-восстановление создаёт `project.assets.json` в формате, нечитаемом классическим MSBuild, из-за чего сборка падает с ложными ошибками об отсутствующих ссылках и требует нескольких минут на восстановление. Восстановление и сборку выполняй только полным MSBuild из Visual Studio (обёртка `.vscode/msbuild.ps1`, задачи VS Code `Restore NuGet` / `Build Debug`). Подробности — в `AGENTS.md`.
```

Приложение открывает главное окно **«Рабочее место сотрудника»** (`ApplicationWindow`). Пункты меню **«Модули → Модуль работы с ГПД → Справочник единиц работ / Справочник видов работ / Справочник исполнителей»**, а также соответствующие кнопки на панели инструментов открывают справочники во вкладках `TabControl` (заголовки вкладок задаются в `RegionItemConfiguration`: «Единицы работ», «Виды работ», «Исполнители договоров»). Выбор вкладки загружает данные из REST API (базовый URL задаётся в `App.config` как `RmWebApiBaseUrl`). Кнопка **«Закрыть»** закрывает все открытые вкладки. Пункт меню **«Справка → О программе»** открывает модальное окно «О программе». В справочнике видов работ команды **«Создать вид работ»**, **«Редактировать вид работ»** и **«Удалить вид работ»** (меню «Действия», панель инструментов и контекстное меню таблицы) открывают модальное окно `EditWorkTypeWindow` или запрашивают подтверждение; после сохранения запись добавляется/обновляется в таблице. Справочник исполнителей договоров пока реализует только отображение (чтение) списка: команда **«Обновить список исполнителей»** перезагружает данные из API.

### NuGet-пакеты

| Пакет | Версия | Назначение |
|---|---|---|
| `Infrastructure.Foundation` | 1.0.0 | Базовые утилиты (bindings, команды) |
| `Infrastructure.Mapping.AutoMapper` | 2.0.0 | Обёртка AutoMapper для DI |
| `Infrastructure.MvvmBase` | 1.0.0 | Базовые классы MVVM (NotifyPropertyChangedBase, LoadingViewModelBase, RelayCommand) |
| `Infrastructure.Wpf` | 1.1.0 | WPF-сервисы (IWindowService, IRegionService, INotificationService) |
| `RM.Api` | 2.3.0 | API-клиенты, DTO и сервисы |

---

## Известные особенности

- `WorkTypesViewModel`, `WorkUnitsViewModel` и `PerformersViewModel` используют AutoMapper; профили `WorkTypeMappingProfile`, `WorkUnitMappingProfile` и `PerformerMappingProfile` зарегистрированы в `RegisterAutoMapperProfiles()`.
- `WorkTypesViewModel` и `PerformersViewModel` получают зависимости одним параметром — `Container` (`Dependencies.WorkTypes.Container` и `Dependencies.Performers.Container` соответственно), так как число внедряемых объектов больше пяти. `WorkUnitsViewModel` принимает зависимости напрямую (их три).
- `EditWorkTypeWindowViewModel` уведомляет View о закрытии через событие `RequestClose`. Подписка выполняется в `EditWorkTypeWindow.OnDataContextChanged`, а не в конструкторе, потому что `DialogService` присваивает `DataContext` уже после создания окна.
- `EditWorkTypeWindowViewModel` добавляет в список единиц работ служебный элемент `_emptyWorkUnit` («не указана»), а наружу отдаёт `ResultWorkUnit` — `null`, если выбрана именно эта заглушка.
- `EditWorkTypeWindowViewModel.ExecuteSaveWorkType` при пустом названии показывает уведомление и завершается без закрытия окна.
- `WorkTypesViewModel.ExecuteCreateWorkType` после подтверждения диалога вызывает `IWorkTypeService.CreateAsync`, затем `IWorkUnitService.GetByIdAsync` (если единица выбрана), получает `WorkUnit` через `_container.Mappers.WorkUnitMapper` и добавляет новую запись в `WorkTypes` локально, без перезагрузки списка.
- `WorkTypesViewModel.ExecuteDeleteWorkType` перед удалением запрашивает подтверждение через `INotificationService.Show(..., NotificationButton.YesNo, NotificationIcon.Question)`, затем вызывает `IWorkTypeService.DeleteAsync(SelectedWorkType.Id)` и удаляет строку из `WorkTypes` локально. Команда недоступна, когда `SelectedWorkType == null` (`CanExecuteDeleteWorkType`), а `SelectedWorkType` вызывает `RaiseCanExecuteChanged()` при каждом изменении.
- `WorkTypesViewModel.ExecuteEditWorkType` открывает `EditWorkTypeWindow` в режиме `DialogMode.Edit`, заполняет поля `WorkTypeName` и `SelectedWorkUnit` текущими значениями, после сохранения обновляет имя и единицу работ в коллекции `WorkTypes` локально.
- `DialogMode.Edit` объявлен в перечислении и поддержан заголовком окна; сценарий редактирования вызывается из `WorkTypesViewModel.ExecuteEditWorkType`.
- `PerformersViewModel` — наследник `LoadingViewModelBase`, получает зависимости через `Dependencies.Performers.Container`, загружает список через `IPerformerService.GetAllAsync`, отображает в `DataGrid` (Фамилия, Имя, Отчество, Пол, СНИЛС, ИНН, Номер паспорта); реализованы создание (через `CreatePerformerWindow`) и удаление.
- `PerformersViewModelFactory` внедряет `Container` и передаёт его в конструктор `PerformersViewModel`.
- Базовый URL API (`RmWebApiBaseUrl`) задаётся в `App.config` и жёстко привязан к `https://192.168.122.1:5001/`; `HttpClient` создаётся с таймаутом 30 секунд, при отсутствии ключа бросается `InvalidOperationException`.
- Тестовый проект отсутствует.
- `WorkTypesView`, `WorkUnitsView`, `PerformersView` и `EditWorkTypeWindow` загружают данные автоматически при событии `Loaded` (`OnLoaded`).
- `EditPerformerWindow` и `CreatePerformerWindow` — раздельные окна для просмотра/редактирования и создания исполнителя договоров: у создания своя входная модель (`PerformerCreationRequest` из API) и своя логика сохранения (вызов API внутри окна), поэтому одно окно с режимами не используется. Оба окна привязаны к свойству `Performer` соответствующей ViewModel, которое инициализируется в конструкторе. Пол связывается через `GenderToBooleanConverter` (`ConverterParameter=Male` / `Female`, снятие переключателя не изменяет модель), даты — через `DatePicker.SelectedDate`; `PassportIssueDate` и `PassportBirthDate` объявлены как `DateTime?`, чтобы корректно отражать очистку значения. В окне создания блок «Список договоров» отсутствует (связанных договоров у нового исполнителя нет); в окне редактирования он отображается всегда.
- `CreatePerformerWindowViewModel` получает `IPerformerService`, `INotificationService` и `IMapper<Performer, PerformerCreationRequest>` через конструктор; их внедряет `CreatePerformerWindowViewModelFactory`, которая регистрируется в `RegisterFactories()` и получает зависимости автоматически. В окне создания поле `Creator` автоматически заполняется именем текущего пользователя Windows (`WindowsIdentity.GetCurrent().Name`, формат `DOMAIN\username`), чтобы пройти серверную валидацию `PerformerCreationModelValidator`.
- Сохранение исполнителя: `CreatePerformerWindowViewModel.ExecuteSavePerformer` проверяет обязательность дат (`PassportIssueDate`/`PassportBirthDate` не могут быть `null`), затем маппит `Performer` → `PerformerCreationRequest` через `IMapper<Performer, PerformerCreationRequest>` (правило в `PerformerMappingProfile`; `null`-даты заменяются на `default`, но до маппера они уже проверены) и вызывает `IPerformerService.CreateAsync` **непосредственно в окне**: при успехе присваивается `Performer.Id`, выставляется признак `IsCreated` и окно закрывается через `RequestClose`; при ошибке окно остаётся открытым, а введенные данные сохраняются в форме. `PerformersViewModel.ExecuteCreatePerformer` после закрытия диалога при `IsCreated == true` добавляет в коллекцию `Performers` тот же экземпляр `Performer`, что был введён в окне, — повторный запрос к API не выполняется (аналогично `WorkTypesViewModel.ExecuteCreateWorkType`).
- `EditPerformerWindowViewModel` поддерживает только режимы `DialogMode.Edit` / `DialogMode.View` (заголовок окна). В режиме `View` сохранение просто закрывает окно; в режиме `Edit` — заглушка: метод обновления исполнителя договоров в API (`RM.Api`) пока не реализован, поэтому показывается уведомление «Обновление исполнителя договоров пока не реализовано», окно не закрывается. После появления метода в API заглушка заменяется вызовом обновления.
- Ошибки создания исполнителя разделяются в `CreatePerformerWindowViewModel`: при HTTP 422 (`ApiExceptionExtensions.IsValidationError`) пользователю показываются конкретные сообщения сервера по полям из `ValidationProblemDetails` (`GetValidationErrorsText`), остальные ошибки — общим сообщением «Попробуйте повторить позже». На время запроса окно блокируется индикатором `LoadingAdornerHelper.IsLoading`.