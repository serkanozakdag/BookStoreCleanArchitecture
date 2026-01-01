# Bookstore API

Bookstore, **ASP.NET Core Web API** kullanılarak geliştirilmiş,  
**Clean Architecture** prensiplerine uygun, container-based bir backend projesidir.

Bu proje bir **test / prototip çalışmasıdır** ve amacı; backend geliştirme sürecinde
sıklıkla karşılaşılan kavramları **gerçekçi bir senaryoda** göstermektir.

------------------------------------------------------------------------------------

##  Project Scope & Features

###  Architecture & Design
- Clean Architecture
- Persistence Layer (EF Core)
- Dependency Injection
- AutoMapper

### Infrastructure
- Docker & Docker Compose	
- Container Orchestration
- Nginx Reverse Proxy

### Validation & Error Handling
- Fluent Validation
- Global Exception Handling
- Action Filters

### Query Features
- Pagination
- Filtering
- Searching
- Sorting
- Data Shaping

### REST & API Design
- HATEOAS
- OPTIONS & HEAD support
- Root API Documentation
- API Versioning
- Content Negotiation (JSON / XML/ CSV)

### Security
- Authentication & Authorization
- JWT
- Refresh Token

### File Management
- File Upload
- File Download
- Streaming-based file handling

### Performance & Scalability
- In-Memory / Distributed Caching
- Redis-based Rate Limiting

### Logging & Monitoring
- NLog integration

### API Documentation
- Scalar UI API Documentation

-----------------------------------------------------------------------------------------

##  Architecture Overview

Proje **Clean Architecture** yaklaşımı ile tasarlanmıştır.

- İş kuralları **Domain** katmanında izole edilmiştir
- Uygulama akışı **Application** katmanında yönetilir
- Dış bağımlılıklar (**EF Core, Redis, Nginx, Logging**)  
  **Infrastructure** katmanında konumlandırılmıştır
- Bağımlılıklar **içeri doğru akar**, iç katmanlar dış katmanları tanımaz

Bu yapı sayesinde:
- Test edilebilirlik artar
- Bağımlılıklar kontrol altına alınır
- Uygulama ölçeklenebilir hale gelir
