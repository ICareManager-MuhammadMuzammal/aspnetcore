# ASP.NET Core Framework Architecture ERD

This Entity Relationship Diagram shows the main components and their relationships within the ASP.NET Core framework.

## High-Level Architecture

```mermaid
graph TB
    %% Core Framework Components
    subgraph "ASP.NET Core Framework"
        Host[Host Builder]
        App[Application Builder]
        Services[Service Collection]
        Middleware[Middleware Pipeline]
        Configuration[Configuration System]
        Logging[Logging System]
        DependencyInjection[Dependency Injection Container]
    end

    %% Web Components
    subgraph "Web Components"
        Mvc[MVC Framework]
        Razor[Razor Engine]
        SignalR[SignalR]
        Identity[Identity System]
        DataProtection[Data Protection]
        HealthChecks[Health Checks]
        Caching[Caching System]
    end

    %% Infrastructure Components
    subgraph "Infrastructure"
        Http[HTTP Pipeline]
        Routing[Routing System]
        Authentication[Authentication]
        Authorization[Authorization]
        Session[Session Management]
        AntiForgery[Anti-Forgery]
    end

    %% Data & Storage
    subgraph "Data & Storage"
        EntityFramework[Entity Framework Core]
        DataProtectionKeys[Data Protection Keys]
        UserStore[User Store]
        RoleStore[Role Store]
        ClaimsStore[Claims Store]
    end

    %% External Integrations
    subgraph "External Integrations"
        Azure[Azure Services]
        Redis[Redis Cache]
        SqlServer[SQL Server]
        FileSystem[File System]
        Network[Network Services]
    end

    %% Relationships
    Host --> App
    App --> Services
    App --> Middleware
    App --> Configuration
    App --> Logging
    App --> DependencyInjection

    Services --> Mvc
    Services --> Razor
    Services --> SignalR
    Services --> Identity
    Services --> DataProtection
    Services --> HealthChecks
    Services --> Caching

    Middleware --> Http
    Middleware --> Routing
    Middleware --> Authentication
    Middleware --> Authorization
    Middleware --> Session
    Middleware --> AntiForgery

    Mvc --> Routing
    Mvc --> Authentication
    Mvc --> Authorization
    Mvc --> Session

    Identity --> UserStore
    Identity --> RoleStore
    Identity --> ClaimsStore
    Identity --> EntityFramework

    DataProtection --> DataProtectionKeys
    DataProtection --> EntityFramework

    Caching --> Redis
    Caching --> FileSystem

    EntityFramework --> SqlServer
    EntityFramework --> FileSystem

    Azure --> Redis
    Azure --> SqlServer
    Azure --> FileSystem
```

## Detailed Component Relationships

```mermaid
graph TB
    %% MVC Core Components
    subgraph "MVC Core"
        Controller[Controller]
        Action[Action Method]
        Model[Model]
        View[View]
        ViewComponent[View Component]
        TagHelper[Tag Helper]
        Filter[Filter]
        ModelBinder[Model Binder]
        Validator[Validator]
    end

    %% Identity Core Components
    subgraph "Identity Core"
        User[User]
        Role[Role]
        Claim[Claim]
        UserManager[User Manager]
        RoleManager[Role Manager]
        SignInManager[Sign In Manager]
        PasswordHasher[Password Hasher]
        TokenProvider[Token Provider]
    end

    %% Data Protection Components
    subgraph "Data Protection"
        KeyRing[Key Ring]
        Key[Key]
        Purpose[Purpose]
        Algorithm[Algorithm]
        Provider[Provider]
    end

    %% Relationships
    Controller --> Action
    Action --> Model
    Action --> View
    Action --> Filter
    Model --> ModelBinder
    Model --> Validator
    View --> ViewComponent
    View --> TagHelper

    User --> Role
    User --> Claim
    UserManager --> User
    RoleManager --> Role
    SignInManager --> User
    PasswordHasher --> User
    TokenProvider --> User

    KeyRing --> Key
    Key --> Algorithm
    Key --> Purpose
    Provider --> KeyRing
```

## Service Registration Flow

```mermaid
graph LR
    %% Service Registration Process
    subgraph "Service Registration"
        Startup[Startup.cs]
        ConfigureServices[ConfigureServices]
        Configure[Configure]
        ServiceCollection[Service Collection]
        ServiceProvider[Service Provider]
    end

    %% Middleware Registration
    subgraph "Middleware Pipeline"
        UseRouting[UseRouting]
        UseAuthentication[UseAuthentication]
        UseAuthorization[UseAuthorization]
        UseEndpoints[UseEndpoints]
        UseMvc[UseMvc]
    end

    %% Flow
    Startup --> ConfigureServices
    ConfigureServices --> ServiceCollection
    ServiceCollection --> ServiceProvider
    Startup --> Configure
    Configure --> UseRouting
    Configure --> UseAuthentication
    Configure --> UseAuthorization
    Configure --> UseEndpoints
    Configure --> UseMvc
```

## Configuration Hierarchy

```mermaid
graph TB
    %% Configuration Sources
    subgraph "Configuration Sources"
        AppSettings[appsettings.json]
        Environment[Environment Variables]
        CommandLine[Command Line Args]
        UserSecrets[User Secrets]
        AzureKeyVault[Azure Key Vault]
    end

    %% Configuration Builders
    subgraph "Configuration Builders"
        ConfigBuilder[Configuration Builder]
        ConfigRoot[Configuration Root]
        ConfigSection[Configuration Section]
    end

    %% Options Pattern
    subgraph "Options Pattern"
        IOptions[IOptions<T>]
        IOptionsSnapshot[IOptionsSnapshot<T>]
        IOptionsMonitor[IOptionsMonitor<T>]
        OptionsManager[Options Manager]
    end

    %% Relationships
    AppSettings --> ConfigBuilder
    Environment --> ConfigBuilder
    CommandLine --> ConfigBuilder
    UserSecrets --> ConfigBuilder
    AzureKeyVault --> ConfigBuilder

    ConfigBuilder --> ConfigRoot
    ConfigRoot --> ConfigSection

    ConfigSection --> IOptions
    ConfigSection --> IOptionsSnapshot
    ConfigSection --> IOptionsMonitor
    IOptions --> OptionsManager
```

## Authentication & Authorization Flow

```mermaid
graph TB
    %% Authentication Components
    subgraph "Authentication"
        AuthScheme[Authentication Scheme]
        AuthHandler[Authentication Handler]
        ClaimsPrincipal[Claims Principal]
        ClaimsIdentity[Claims Identity]
        AuthenticationTicket[Authentication Ticket]
    end

    %% Authorization Components
    subgraph "Authorization"
        Policy[Authorization Policy]
        Requirement[Authorization Requirement]
        Handler[Authorization Handler]
        Resource[Resource]
        User[User]
    end

    %% Flow
    AuthScheme --> AuthHandler
    AuthHandler --> ClaimsPrincipal
    ClaimsPrincipal --> ClaimsIdentity
    AuthHandler --> AuthenticationTicket

    Policy --> Requirement
    Requirement --> Handler
    Handler --> Resource
    Handler --> User
    ClaimsPrincipal --> User
```

## Notes

This ERD represents the ASP.NET Core framework architecture, not a specific application. The relationships shown are:

1. **Dependency Relationships**: How components depend on each other
2. **Service Registration**: How services are configured and registered
3. **Middleware Pipeline**: How HTTP requests flow through the framework
4. **Configuration Flow**: How configuration is built and consumed
5. **Authentication/Authorization**: How security is implemented

The framework is designed with:
- **Modularity**: Components can be added/removed as needed
- **Dependency Injection**: Services are loosely coupled
- **Middleware Pipeline**: Request processing is configurable
- **Configuration**: Multiple sources can be combined
- **Extensibility**: Custom components can be added

This architecture allows developers to build web applications with only the components they need while maintaining a consistent and extensible framework.