
# Application Security Lab

## Ponto de Conhecimento Tecnológico | Tecnologia na Prática

### Série 3 — Segurança Aplicacional

**HANDS-ON #14, #15 e #16**

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![CSharp](https://img.shields.io/badge/C%23-ASP.NET%20Core-512BD4)
![Tests](https://img.shields.io/badge/Tests-23%2F23-success)
![Coverage](https://img.shields.io/badge/Sequence%20Coverage-100%25-success)
![Branches](https://img.shields.io/badge/Branch%20Coverage-100%25-success)
![DAST](https://img.shields.io/badge/DAST-ZAP-blue)
![SCA](https://img.shields.io/badge/SCA-NuGet-blue)
[![CI](https://github.com/FgAraujo-web/HandsOn14-ApplicationSecurity/actions/workflows/security.yml/badge.svg)](https://github.com/FgAraujo-web/HandsOn14-ApplicationSecurity/actions/workflows/security.yml)

---

## 1. Apresentação

O Application Security Lab é um laboratório prático dedicado à segurança aplicacional, desenvolvido no âmbito da Série 3 do Ponto de Conhecimento Tecnológico.

O projeto consolida três HANDS-ON numa única solução tecnológica:

| HANDS-ON | Tema |
|---|---|
| #14 | Dynamic Application Security Testing — DAST |
| #15 | Software Composition Analysis — SCA |
| #16 | Segurança Aplicacional — Testes Integrados |

Pretende demonstrar a integração de diferentes mecanismos de análise, prevenção, validação e monitorização da segurança ao longo do ciclo de vida de uma aplicação.

## 2. Objetivos

- Explorar a análise dinâmica de segurança aplicacional.
- Identificar configurações de segurança HTTP inadequadas.
- Implementar medidas de proteção.
- Comparar os resultados BEFORE e AFTER.
- Analisar dependências diretas e transitivas.
- Configurar a auditoria automática de vulnerabilidades.
- Implementar testes automatizados de segurança.
- Avaliar a cobertura de código.
- Integrar controlos de segurança numa pipeline CI.
- Automatizar a identificação de atualizações de dependências.
- Documentar resultados e riscos residuais.

## 3. Tecnologias e ferramentas

| Tecnologia | Finalidade |
|---|---|
| Visual Studio 2026 | Ambiente de desenvolvimento |
| .NET 10 | Plataforma aplicacional |
| C# | Linguagem de programação |
| ASP.NET Core Minimal API | Desenvolvimento da API |
| SQLite | Persistência de dados em memória |
| ZAP 2.17.1 | Análise dinâmica DAST |
| NuGet Audit | Análise de vulnerabilidades |
| xUnit | Testes automatizados |
| WebApplicationFactory | Testes de integração |
| Coverlet | Cobertura de código |
| OpenCover | Formato do relatório de cobertura |
| GitHub Actions | Integração contínua |
| Dependabot | Gestão contínua de dependências |
| Git | Controlo de versões |

## 4. Arquitetura da solução

```mermaid
flowchart TD
    A[Application Security Lab] --> B[ASP.NET Core Minimal API]
    B --> C[Endpoints REST e HTML]
    B --> D[SQLite em memória]

    E[HANDS-ON 14 - DAST] --> F[ZAP]
    F --> B
    F --> G[Relatórios BEFORE e AFTER]

    H[HANDS-ON 15 - SCA] --> I[NuGet Audit]
    H --> J[Dependabot]

    K[HANDS-ON 16 - Testes Integrados] --> L[xUnit]
    L --> B
    L --> M[Coverlet / OpenCover]

    N[GitHub Actions] --> I
    N --> O[Build]
    N --> L
    M --> P[Artefactos CI]
    G --> Q[Evidências e documentação]
    P --> Q
```

## 5. Organização do repositório

```text
HandsOn14.ApplicationSecurity/
├── .github/
│   ├── workflows/
│   │   └── security.yml
│   └── dependabot.yml
├── HandsOn14.Api/
│   ├── Program.cs
│   ├── appsettings.json
│   └── HandsOn14.Api.csproj
├── HandsOn14.Tests/
│   ├── Integration/
│   │   ├── HealthEndpointTests.cs
│   │   └── SecurityValidationTests.cs
│   └── HandsOn14.Tests.csproj
├── docs/
│   ├── analysis/
│   │   ├── dast/
│   │   │   ├── before/
│   │   │   └── after/
│   │   ├── sca/
│   │   │   ├── before/
│   │   │   └── after/
│   │   └── integrated/
│   ├── architecture/
│   ├── remediation/
│   ├── reports/
│   └── tests/
├── scripts/
├── security/
├── Directory.Build.props
├── HandsOn14.ApplicationSecurity.slnx
└── README.md
```

## 6. Configuração e execução local

### Pré-requisitos

- SDK .NET 10
- Git
- PowerShell
- Visual Studio 2026 (opcional)
- ZAP para reprodução da análise DAST

### Obter o projeto

```powershell
git clone https://github.com/FgAraujo-web/HandsOn14-ApplicationSecurity.git
cd HandsOn14-ApplicationSecurity
```

### Restaurar dependências

```powershell
dotnet restore HandsOn14.ApplicationSecurity.slnx
```

### Compilar

```powershell
dotnet build HandsOn14.ApplicationSecurity.slnx --no-restore
```

### Executar a API

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Lab__Before = "false"
dotnet run --project .\HandsOn14.Api --no-launch-profile --urls "http://127.0.0.1:5214"
```

Endpoint de verificação:

```text
http://127.0.0.1:5214/api/health
```

O laboratório destina-se exclusivamente a ambientes locais e controlados.

## 7. Endpoints disponibilizados

| Método | Endpoint | Finalidade |
|---|---|---|
| GET | / | Página inicial |
| GET | /api/health | Estado da aplicação |
| GET | /api/products | Consulta de produtos |
| GET | /preview | Apresentação de texto com codificação HTML |
| GET | /api/private | Simulação de resposta HTTP 401 |
| GET | /openapi/v1.json | Especificação OpenAPI em Development |

O endpoint `/api/private` simula uma resposta de acesso não autorizado, não constituindo uma implementação completa de autenticação ou autorização.

## 8. HANDS-ON #14 — DAST

### Dynamic Application Security Testing

O DAST permite analisar uma aplicação em execução, avaliando o seu comportamento através de pedidos HTTP e identificando potenciais problemas de segurança.

Neste laboratório foi utilizado o ZAP.

### 8.1. Cenário BEFORE

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Lab__Before = "true"
dotnet run --project .\HandsOn14.Api --no-launch-profile --urls "http://127.0.0.1:5214"
```

O cenário BEFORE permite reproduzir a ausência de determinados cabeçalhos de segurança HTTP.

Este modo apenas pode ser ativado em Development.

### 8.2. Resultados iniciais

| Alerta | Severidade | Ocorrências |
|---|---|---:|
| Content Security Policy Header Not Set | Média | 2 |
| Missing Anti-clickjacking Header | Média | 2 |
| X-Content-Type-Options Header Missing | Baixa | 4 |
| Total | | 8 |

### 8.3. Medidas de proteção

Foram configurados os seguintes cabeçalhos:

| Cabeçalho | Valor |
|---|---|
| X-Content-Type-Options | nosniff |
| X-Frame-Options | DENY |
| Content-Security-Policy | default-src 'none'; frame-ancestors 'none'; form-action 'none'; base-uri 'none' |
| Cache-Control | no-store |

Durante a análise intermédia foi identificado um alerta residual relacionado com diretivas CSP sem fallback.

A política foi complementada com as diretivas `form-action` e `base-uri`, seguindo-se uma nova análise numa sessão independente do ZAP.

### 8.4. Cenário AFTER

Após terminar a execução anterior da API:

```powershell
$env:Lab__Before = "false"
dotnet run --project .\HandsOn14.Api --no-launch-profile --urls "http://127.0.0.1:5214"
```

### 8.5. Comparação dos resultados

| Indicador | BEFORE | AFTER |
|---|---:|---:|
| Tipos de alertas | 3 | 0 |
| Ocorrências de severidade média | 4 | 0 |
| Ocorrências de severidade baixa | 4 | 0 |
| Total de ocorrências | 8 | 0 |

Redução de ocorrências de alertas no âmbito analisado: **100%**.

Na análise final:

- Spider concluído a 100%.
- Active Scan concluído a 100%.
- 6 URLs descobertos.
- 284 pedidos efetuados durante a análise ativa.
- Nenhum alerta reportado.

### 8.6. Evidências

- [Evidências BEFORE](docs/analysis/dast/before/)
- [Relatório BEFORE](docs/analysis/dast/before/DAST_BEFORE_Report.html)
- [Evidências AFTER](docs/analysis/dast/after/)
- [Relatório AFTER](docs/analysis/dast/after/DAST_AFTER_Report.html)

Os relatórios HTML devem ser consultados juntamente com as respetivas pastas de recursos.

## 9. HANDS-ON #15 — SCA

### Software Composition Analysis

O SCA permite identificar e analisar componentes de software de terceiros, incluindo dependências diretas e transitivas.

### 9.1. Inventário de dependências

```powershell
dotnet list HandsOn14.ApplicationSecurity.slnx package --include-transitive
```

### 9.2. Pesquisa de vulnerabilidades conhecidas

```powershell
dotnet list HandsOn14.ApplicationSecurity.slnx package --vulnerable --include-transitive
```

Resultado da análise local: nenhuma vulnerabilidade conhecida reportada nas dependências analisadas.

### 9.3. Identificação de atualizações

```powershell
dotnet list HandsOn14.ApplicationSecurity.slnx package --outdated --include-transitive
```

A existência de versões mais recentes não implica necessariamente a existência de vulnerabilidades nas versões instaladas.

### 9.4. Auditoria automática

A configuração centralizada encontra-se no ficheiro `Directory.Build.props`.

```xml
<Project>
  <PropertyGroup>
    <NuGetAudit>true</NuGetAudit>
    <NuGetAuditMode>all</NuGetAuditMode>
    <NuGetAuditLevel>low</NuGetAuditLevel>
    <WarningsAsErrors>$(WarningsAsErrors);NU1903;NU1904</WarningsAsErrors>
  </PropertyGroup>
</Project>
```

| Configuração | Finalidade |
|---|---|
| NuGetAudit | Ativar a auditoria |
| NuGetAuditMode | Analisar dependências diretas e transitivas |
| NuGetAuditLevel | Reportar vulnerabilidades a partir da severidade baixa |
| NU1903 | Tratar vulnerabilidades altas como erros |
| NU1904 | Tratar vulnerabilidades críticas como erros |

### 9.5. Dependabot

O ficheiro `.github/dependabot.yml` configura a verificação semanal de atualizações.

```yaml
version: 2
updates:
  - package-ecosystem: nuget
    directory: /
    schedule:
      interval: weekly
  - package-ecosystem: github-actions
    directory: /
    schedule:
      interval: weekly
```

Na primeira execução foram identificadas oito propostas de atualização:

| Dependência | Versão instalada | Proposta |
|---|---|---|
| actions/checkout | 4 | 7 |
| actions/setup-dotnet | 4 | 6 |
| actions/upload-artifact | 4 | 7 |
| coverlet.collector | 6.0.4 | 10.1.1 |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.12 | 10.0.16 |
| Microsoft.AspNetCore.OpenApi | 10.0.12 | 10.0.16 |
| Microsoft.Data.Sqlite | 10.0.12 | 11.0.1 |
| Microsoft.NET.Test.Sdk | 17.14.1 | 18.13.0 |

As propostas foram identificadas e submetidas a validações individuais. A sua integração conjunta não faz parte dos resultados de referência deste laboratório.

### 9.6. Evidências

- [Análise inicial SCA](docs/analysis/sca/before/)
- [Configuração e validação SCA](docs/analysis/sca/after/)

## 10. HANDS-ON #16 — Segurança Aplicacional Integrada

Este HANDS-ON consolida os mecanismos de proteção e a sua validação através de testes automatizados.

### 10.1. Controlos de segurança

| Controlo | Implementação |
|---|---|
| SQL Injection | Consultas parametrizadas |
| Injeção de HTML | HtmlEncoder |
| Validação de entrada | Limite de comprimento |
| Clickjacking | X-Frame-Options e CSP |
| MIME sniffing | X-Content-Type-Options |
| Cache | Cache-Control |
| Exposição de OpenAPI | Apenas em Development |
| Configuração segura | Modo BEFORE indisponível em Production |
| Resposta de acesso não autorizado | HTTP 401 simulado |
| Tratamento de exceções | Exception Handler e Problem Details |

As consultas parametrizadas e a codificação HTML estão presentes em ambos os modos. A comparação DAST BEFORE/AFTER incide principalmente sobre os cabeçalhos HTTP.

### 10.2. Testes automatizados

Os testes foram implementados com xUnit e WebApplicationFactory.

Abrangem:

- Disponibilidade da API.
- Presença e valores dos cabeçalhos de segurança.
- Comportamento dos modos BEFORE e AFTER.
- Codificação de conteúdo HTML.
- Consultas parametrizadas.
- Tratamento de tentativas de SQL Injection como texto literal.
- Validação de comprimento.
- Resposta HTTP 401.
- Restrições de configuração em Production.
- Exposição da especificação OpenAPI.

### 10.3. Executar os testes

```powershell
dotnet test HandsOn14.ApplicationSecurity.slnx --verbosity normal
```

### 10.4. Executar com cobertura

```powershell
dotnet test HandsOn14.ApplicationSecurity.slnx --verbosity normal --collect:"XPlat Code Coverage" --results-directory TestResults -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover "DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile=**/*OpenApiXmlCommentSupport.generated.cs"
```

### 10.5. Consultar o relatório

```powershell
$report = Get-ChildItem -Recurse -Filter coverage.opencover.xml | Sort-Object LastWriteTime -Descending | Select-Object -First 1
[xml]$coverage = Get-Content -Raw $report.FullName
$coverage.CoverageSession.Summary
```

### 10.6. Evolução dos resultados

| Indicador | Inicial | Final |
|---|---:|---:|
| Testes aprovados | 11 | 23 |
| Pontos de execução visitados | 41/41 | 41/41 |
| Cobertura de pontos de execução | 100% | 100% |
| Ramos visitados | 13/18 | 18/18 |
| Cobertura de ramos | 72,22% | 100% |

O código gerado de suporte aos comentários XML do OpenAPI foi excluído da instrumentação.

### 10.7. Validação multiplataforma

| Indicador | Windows | Linux |
|---|---:|---:|
| Testes executados | 23 | 23 |
| Testes aprovados | 23 | 23 |
| Testes falhados | 0 | 0 |
| Pontos de execução visitados | 41/41 | 41/41 |
| Ramos visitados | 18/18 | 18/18 |
| Cobertura de pontos de execução | 100% | 100% |
| Cobertura de ramos | 100% | 100% |

## 11. Integração contínua

A pipeline Application Security - CI encontra-se em:

[security.yml](.github/workflows/security.yml)

É desencadeada por:

- Push.
- Pull Request.
- Execução manual.

### Fluxo de validação

```mermaid
flowchart TD
    A[Push / Pull Request / Manual] --> B[Checkout]
    B --> C[Configuração .NET 10]
    C --> D[Restore e NuGet Audit]
    D --> E[SCA]
    E --> F[Build]
    F --> G[Testes automatizados]
    G --> H[Cobertura OpenCover]
    H --> I[Publicação de artefactos]
```

### Artefactos

A pipeline disponibiliza o artefacto `security-validation-results`, contendo:

- security-tests.trx
- coverage.opencover.xml

### Primeira execução na branch main

| Indicador | Resultado |
|---|---|
| Data | 10/12/2026 |
| Commit | 63c293d |
| Estado | Success |
| Duração total | 41 segundos |
| Duração do job | 37 segundos |
| Testes aprovados | 23/23 |
| Duração dos testes | 2,50 segundos |
| Artefactos produzidos | 1 |

A etapa de testes terminou sem erros ou avisos. A execução global apresentou um aviso relativo à descontinuação do Node.js 20 nas versões das GitHub Actions utilizadas.

[Consultar GitHub Actions](https://github.com/FgAraujo-web/HandsOn14-ApplicationSecurity/actions)

## 12. Resultados consolidados

| Área | Indicador | Resultado |
|---|---|---:|
| DAST | Ocorrências BEFORE | 8 |
| DAST | Ocorrências AFTER | 0 |
| DAST | Redução de ocorrências | 100% |
| SCA | Vulnerabilidades conhecidas reportadas localmente | 0 |
| SCA | Propostas de atualização identificadas | 8 |
| Testes | Testes aprovados em Windows | 23/23 |
| Testes | Testes aprovados em Linux | 23/23 |
| Cobertura | Pontos de execução | 100% |
| Cobertura | Ramos | 100% |
| CI | Primeira execução | Success |

Os resultados representam a validação realizada em 10 de dezembro de 2026, no âmbito e nas condições definidos para o laboratório.

## 13. Evidências técnicas

| Área | Evidências |
|---|---|
| DAST | [Relatórios e capturas](docs/analysis/dast/) |
| SCA | [Análise de dependências](docs/analysis/sca/) |
| Testes integrados | [Testes, cobertura e CI](docs/analysis/integrated/) |
| Testes iniciais | [Evolução dos testes](docs/tests/) |

## 14. Limitações e riscos residuais

- A ausência de alertas DAST não garante a inexistência de vulnerabilidades.
- A análise DAST está limitada aos endpoints descobertos e ao âmbito configurado.
- O endpoint `/api/private` não foi descoberto na análise DAST final.
- O laboratório não implementa um sistema completo de autenticação e autorização.
- A comunicação HTTPS e o HSTS não foram validados.
- Os resultados de cobertura referem-se ao código instrumentado.
- O relatório OpenCover apresenta uma classe visitada em duas e um método visitado em um.
- Não existe um limiar mínimo de cobertura imposto pela pipeline.
- A auditoria NuGet depende das fontes e dos avisos de segurança disponíveis.
- O bloqueio de vulnerabilidades altas e críticas foi configurado, mas não testado mediante introdução de uma dependência vulnerável.
- A análise DAST é executada manualmente.
- A pipeline não integra uma nova análise SAST nem a geração de um SBOM.
- As GitHub Actions utilizam referências por versão, sem fixação por SHA imutável.
- Existe um aviso de descontinuação do Node.js 20.
- As atualizações propostas pelo Dependabot requerem avaliação antes da integração conjunta.

## 15. Oportunidades de evolução

- Automatizar a execução do ZAP na pipeline.
- Integrar análise SAST com CodeQL ou SonarQube.
- Implementar um limiar mínimo de cobertura.
- Gerar um Software Bill of Materials (SBOM).
- Fixar as GitHub Actions por SHA imutável.
- Atualizar as dependências de forma controlada.
- Implementar autenticação e autorização reais.
- Alargar os cenários de testes de segurança.
- Validar HTTPS e HSTS.

## 16. Documentação técnica

O manual técnico consolidado dos HANDS-ON #14, #15 e #16 será disponibilizado na pasta `docs/reports/`.

## 17. Referências

- [OWASP — Dynamic Application Security Testing](https://owasp.org/www-community/Vulnerability_Scanning_Tools)
- [ZAP](https://www.zaproxy.org/)
- [Microsoft — NuGet Audit](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages)
- [Microsoft — Testes de integração em ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [Coverlet](https://github.com/coverlet-coverage/coverlet)
- [xUnit](https://xunit.net/)
- [GitHub Actions](https://docs.github.com/en/actions)
- [GitHub Dependabot](https://docs.github.com/en/code-security/dependabot)
- [OWASP Secure Headers Project](https://owasp.org/www-project-secure-headers/)

## 18. Conclusão

A segurança aplicacional não deve ser encarada como uma atividade isolada no final do desenvolvimento.

A combinação de análise dinâmica, análise de dependências, testes automatizados e integração contínua permite identificar problemas, implementar medidas de proteção e validar continuamente o comportamento da aplicação.

O Application Security Lab demonstra, num ambiente controlado, como diferentes mecanismos de segurança podem ser integrados no ciclo de vida de uma aplicação.

---

**Ponto de Conhecimento Tecnológico**

Tecnologia na Prática

**Flórida Araújo**

Mestre em Informação e Sistemas Empresariais

[LinkedIn](https://www.linkedin.com/in/pointctec/) | [GitHub](https://github.com/FgAraujo-web)
