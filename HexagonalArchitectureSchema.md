# Hexagonal Architecture (Ports and Adapters) Şeması

## Mimari Genel Bakış

Hexagonal Architecture, uygulamanın merkezinde (Core) bulunan iş mantığını, dış dünyadan (Infrastructure, Presentation) izole eden bir mimari desendir. Bu mimari, Ports ve Adapters kavramları üzerine kurulmuştur.

## Katmanlar ve Sorumlulukları

```
┌─────────────────────────────────────────────────────────────────┐
│                         HOST LAYER                               │
│              (HexagonalProject.ApiHost)                          │
│  • Composition Root (DI Container Configuration)                │
│  • Application Entry Point                                      │
│  • Middleware Configuration                                     │
└─────────────────────────────────────────────────────────────────┘
                              │
                              │ References
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                            │
│              (HexagonalSample.WebApi)                            │
│  • Controllers (API Endpoints)                                  │
│  • Request/Response Models                                      │
│  • HTTP-specific Logic                                          │
└─────────────────────────────────────────────────────────────────┘
                              │
                              │ Uses
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      CORE - APPLICATION LAYER                    │
│            (HexagonalSample.Application)                         │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │            PRIMARY PORTS (Driving Ports)                │    │
│  │  • ICreateCategoryUseCase                              │    │
│  │  • ICreateProductUseCase                               │    │
│  │  • (CQRS: Commands implement IRequest)                 │    │
│  └────────────────────────────────────────────────────────┘    │
│                              │                                  │
│                              │ Uses                              │
│                              ▼                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │              USE CASES (Business Logic)                 │    │
│  │  • CreateCategoryUseCase (IRequestHandler)             │    │
│  │  • CreateProductUseCase (IRequestHandler)              │    │
│  │  • MediatR Pattern Implementation                      │    │
│  └────────────────────────────────────────────────────────┘    │
│                              │                                  │
│                              │ Uses                              │
│                              ▼                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │          DTOs (Commands & Queries - CQRS)               │    │
│  │  • CreateCategoryCommand : IRequest                    │    │
│  │  • CreateProductCommand : IRequest                     │    │
│  └────────────────────────────────────────────────────────┘    │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │        DEPENDENCY RESOLVERS                             │    │
│  │  • UseCaseResolver (MediatR Registration)              │    │
│  └────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────┘
                              │
                              │ Uses
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                         CORE - DOMAIN LAYER                      │
│              (HexagonalSample.Domain)                            │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │              ENTITIES (Domain Models)                   │    │
│  │  • Category : BaseEntity                               │    │
│  │  • Product : BaseEntity                                │    │
│  │  • BaseEntity (Id, CreatedDate, etc.)                  │    │
│  └────────────────────────────────────────────────────────┘    │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │         SECONDARY PORTS (Driven Ports)                  │    │
│  │  • ICategoryRepository                                 │    │
│  │  • IProductRepository                                  │    │
│  │  (Repository Interfaces - Abstraction)                 │    │
│  └────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────┘
                              ▲
                              │ Implements
                              │
┌─────────────────────────────────────────────────────────────────┐
│                    INFRASTRUCTURE LAYER                          │
│            (HexagonalSample.Persistence)                         │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │          ADAPTERS (Repository Implementations)          │    │
│  │  • CategoryRepository : ICategoryRepository            │    │
│  │  • ProductRepository : IProductRepository              │    │
│  └────────────────────────────────────────────────────────┘    │
│                              │                                  │
│                              │ Uses                              │
│                              ▼                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │           DATA ACCESS (Entity Framework)                │    │
│  │  • MyContext : DbContext                               │    │
│  │  • DbSet<Category>                                     │    │
│  │  • DbSet<Product>                                      │    │
│  └────────────────────────────────────────────────────────┘    │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │        DEPENDENCY RESOLVERS                             │    │
│  │  • RepositoryResolver (Repository Registration)        │    │
│  │  • DbContextResolver (DbContext Registration)          │    │
│  └────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────┘
```

## Detaylı Katman Açıklamaları

### 1. Host Layer (Composition Root)
**Proje:** `HexagonalProject.ApiHost`

**Sorumluluklar:**
- Dependency Injection container'ın yapılandırılması
- Middleware pipeline'ının oluşturulması
- Uygulamanın giriş noktası (Entry Point)
- Servislerin kayıt edilmesi ve yönetimi

**İçerik:**
- `Program.cs` - Composition Root
- Servis kayıtları: Repository, DbContext, UseCase (MediatR)

### 2. Presentation Layer
**Proje:** `HexagonalSample.WebApi`

**Sorumluluklar:**
- HTTP isteklerini karşılama
- Request/Response modelleri
- Controller'lar (API endpoints)
- Core katmanına sadece Primary Port'lar üzerinden erişim

**İçerik:**
- `CategoryController` - HTTP endpoint'leri
- IMediator kullanarak Commands/Queries gönderme

### 3. Core - Application Layer
**Proje:** `HexagonalSample.Application`

**Sorumluluklar:**
- İş mantığının (Use Cases) uygulanması
- CQRS pattern implementasyonu (MediatR)
- Commands ve Queries tanımları
- Primary Port'lar (UseCase interface'leri)

**İçerik:**
- **PrimaryPorts/**: UseCase interface'leri (artık MediatR kullanılıyor)
- **UseCases/**: IRequestHandler implementasyonları
- **DtoClasses/**: Commands ve Queries (IRequest implementasyonları)
- **DependencyResolvers/**: UseCaseResolver (MediatR kaydı)

**CQRS Pattern:**
- Commands: `CreateCategoryCommand`, `CreateProductCommand` (IRequest)
- Handlers: `CreateCategoryUseCase`, `CreateProductUseCase` (IRequestHandler)
- MediatR: Request/Response akışını yönetir

### 4. Core - Domain Layer
**Proje:** `HexagonalSample.Domain`

**Sorumluluklar:**
- Domain entity'leri (iş nesneleri)
- Domain kuralları
- Secondary Port'lar (Repository interface'leri)
- Hiçbir dış bağımlılık yok (Pure Domain)

**İçerik:**
- **Entities/**: Category, Product, BaseEntity
- **SecondaryPorts/**: ICategoryRepository, IProductRepository

### 5. Infrastructure Layer
**Proje:** `HexagonalSample.Persistence`

**Sorumluluklar:**
- Veri erişim implementasyonları
- Entity Framework yapılandırması
- Repository pattern implementasyonları
- Database bağlantı yönetimi

**İçerik:**
- **EFRepositories/**: CategoryRepository, ProductRepository
- **EFData/**: MyContext (DbContext)
- **DependencyResolvers/**: RepositoryResolver, DbContextResolver

## Dependency Flow (Bağımlılık Akışı)

```
Host Layer
    │
    ├─► Presentation Layer
    │       │
    │       └─► Application Layer
    │               │
    │               └─► Domain Layer
    │
    ├─► Infrastructure Layer
    │       │
    │       └─► Application Layer (for Repository interfaces)
    │               │
    │               └─► Domain Layer
```

**Önemli Notlar:**
- Domain Layer hiçbir dış bağımlılığa sahip değildir
- Infrastructure Layer, Domain Layer'ı kullanır (Secondary Port'ları implement eder)
- Application Layer, Domain Layer'ı kullanır (Entity'leri ve Repository interface'lerini)
- Presentation Layer, Application Layer'ı kullanır (Use Cases)
- Host Layer, tüm katmanları birleştirir (Composition Root)

## Ports and Adapters Kavramı

### Primary Ports (Driving Ports)
- Core'un dış dünyaya açılan kapıları
- UseCase interface'leri (artık MediatR Commands/Queries)
- Örnek: `CreateCategoryCommand` (IRequest)

### Primary Adapters (Driving Adapters)
- Primary Port'ları kullanan dış katmanlar
- Controllers, API endpoints
- Örnek: `CategoryController`

### Secondary Ports (Driven Ports)
- Core'un dış dünyadan bir şey istediği interface'ler
- Repository interface'leri
- Örnek: `ICategoryRepository`

### Secondary Adapters (Driven Adapters)
- Secondary Port'ları implement eden katmanlar
- Repository implementasyonları
- Örnek: `CategoryRepository`

## Design Principles Uygulanan Prensipler

### Single Responsibility Principle (SRP)
- ✅ UseCase Resolving → Application Layer (UseCaseResolver)
- ✅ DbContext Resolving → Infrastructure Layer (DbContextResolver)
- ✅ Her katman kendi sorumluluğuna odaklanır

### Dependency Inversion Principle (DIP)
- ✅ Core katmanı interface'lere bağımlı (Secondary Ports)
- ✅ Infrastructure, Core'un interface'lerini implement eder
- ✅ Core, Infrastructure'dan bağımsızdır

### CQRS Pattern
- ✅ Commands ve Queries ayrımı
- ✅ MediatR ile merkezi iletişim
- ✅ IRequest/IRequestHandler pattern

### Dependency Injection
- ✅ Tüm bağımlılıklar constructor injection ile sağlanır
- ✅ Composition Root pattern (Host Layer)

## Onion Architecture ile Karşılaştırma

### Benzerlikler:
- Domain katmanı en içte, bağımlılığı yok
- Infrastructure ve Presentation dış katmanlar
- Dependency Inversion Principle
- Layered architecture

### Farklılıklar:
- Hexagonal Architecture'da Ports and Adapters terminolojisi kullanılır
- Hexagonal'da Core (Application + Domain) merkezdedir
- Hexagonal'da daha esnek adapter yapısı vardır
- Onion'da Infrastructure ve Presentation aynı seviyede, Hexagonal'da Primary/Secondary ayrımı vardır

## Akış Diyagramı (Request Flow)

```
1. HTTP Request
   │
   ▼
2. Controller (Presentation Layer)
   │  Uses IMediator
   ▼
3. MediatR Pipeline
   │  Routes to appropriate Handler
   ▼
4. UseCase Handler (Application Layer)
   │  Uses IRepository (Secondary Port)
   ▼
5. Repository Implementation (Infrastructure Layer)
   │  Uses DbContext
   ▼
6. Database (SQL Server)
```

## Sonuç

Bu Hexagonal Architecture implementasyonu:
- ✅ Clean Architecture prensiplerini takip eder
- ✅ Test edilebilirlik sağlar (interface'ler sayesinde)
- ✅ Bağımlılıkları minimize eder
- ✅ CQRS ve MediatR pattern'lerini uygular
- ✅ Single Responsibility Principle'a uygundur
- ✅ Dependency Inversion Principle'a uygundur
