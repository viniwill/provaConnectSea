# TODO - Melhorias do Projeto

## 🔴 Prioridade Alta - Segurança

### SQL Injection
- [x] Implementar validação de entrada nos controllers (Manifestos e Escalas)
- [x] Usar parâmetros seguros nas consultas LINQ (Manifestos e Escalas)
- [x] Adicionar sanitização de dados de entrada (Manifestos e Escalas)

### Tratamento de Erros
- [x] Criar responses padronizados para erros (Manifestos e Escalas)
- [ ] Implementar middleware global de tratamento de exceções
- [ ] Adicionar logging estruturado

## 🟡 Prioridade Média - Arquitetura

### Repository Pattern
- [x] Criar interfaces IManifestoRepository e IEscalaRepository
- [x] Implementar repositories concretos
- [x] Remover acesso direto ao DbContext dos controllers

### Services Layer
- [x] Criar ManifestoService e EscalaService
- [x] Mover lógica de negócio dos controllers para services
- [x] Implementar interfaces para os services

### Paginação
- [ ] Implementar paginação nos endpoints GET
- [ ] Criar classe PagedResult<T>
- [ ] Adicionar parâmetros page e pageSize

### Performance
- [ ] Otimizar queries no SeedData
- [ ] Implementar cache quando apropriado
- [ ] Usar async/await consistentemente

## 🟢 Prioridade Baixa - Qualidade

### Validação
- [x] Adicionar Data Annotations nos models Manifesto e Escala
- [ ] Implementar FluentValidation
- [ ] Validar dados antes de salvar no banco

### Testes
- [ ] Criar testes unitários para controllers
- [ ] Criar testes unitários para services
- [ ] Implementar testes de integração

### Documentação
- [ ] Melhorar documentação XML dos métodos
- [ ] Adicionar exemplos no Swagger
- [ ] Documentar DTOs e responses

## 📋 Refatorações Específicas

### Controllers
- [x] Remover dependência direta do DbContext dos controllers
- [x] Implementar tratamento de erros nos controllers
- [x] Adicionar validação de parâmetros de entrada nos controllers

### Models
- [x] Adicionar validações nos models Manifesto e Escala
- [ ] Criar DTOs para requests/responses
- [ ] Implementar AutoMapper para conversões

### Data Layer
- [ ] Refatorar SeedData para usar padrão mais limpo
- [ ] Separar lógica de leitura de arquivos
- [ ] Implementar transações para operações de seed

### Configuration
- [ ] Mover configurações para appsettings.json
- [ ] Implementar Options pattern
- [ ] Configurar ambientes (Dev, Staging, Prod)

## 🏗️ Melhorias de Arquitetura

### Princípios SOLID
- [x] **SRP**: Separar responsabilidades em classes menores
- [x] **ISP**: Criar interfaces específicas e coesas
- [x] **DIP**: Inverter dependências usando abstrações
- [ ] **OCP**: Tornar código extensível sem modificação
- [ ] **LSP**: Garantir substituibilidade de implementações

### Clean Architecture
- [x] Organizar em camadas (Domain, Application, Infrastructure, Presentation)
- [ ] Implementar CQRS se necessário
- [ ] Adicionar MediatR para desacoplamento

## 📊 Monitoramento
- [ ] Implementar health checks
- [ ] Adicionar métricas de performance
- [ ] Configurar logging para produção