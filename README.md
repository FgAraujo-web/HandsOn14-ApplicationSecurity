# Application Security Lab — HANDS-ON #14–16
Ponto de Conhecimento Tecnológico | Série 03 — Segurança Aplicacional

## Início rápido
Requisitos: Visual Studio 2026 e SDK .NET 10. Abrir `HandsOn14.ApplicationSecurity.slnx`.
Na raiz: `dotnet build HandsOn14.ApplicationSecurity.slnx --no-incremental`.
Depois: `./scripts/Validate.ps1` (PowerShell).

## Laboratório
Executar `./scripts/Start-Lab.ps1 -Mode BEFORE` e abrir http://127.0.0.1:5214. Parar com Ctrl+C e repetir com `-Mode AFTER`. Por defeito AFTER. O modo BEFORE só funciona em Development e omite quatro cabeçalhos de segurança. SQLite em memória, consultas parametrizadas e HTML codificado em ambos os modos. `/api/private` é apenas um exemplo de rejeição anónima, não um sistema de autenticação. Não publicar a aplicação em servidores públicos.

## Módulos
- #14 DAST: ZAP Desktop, relatórios comparáveis, correção de cabeçalhos.
- #15 SCA: auditoria NuGet, Dependabot, SBOM CycloneDX.
- #16 Testes integrados: 11 casos xUnit previstos, cobertura, workflow de build/test/SCA.

## Evidências
Guardar relatórios reais em docs/analysis e docs/tests. Registar versão das ferramentas, commit, data e resultados. Não confundir ausência de alertas com ausência de vulnerabilidades.

## Limitações
Compilação, testes e scans ainda não executados. O workflow não bloqueia automaticamente vulnerabilidades NuGet. CodeQL, SonarQube, DAST em CI, autenticação real e autorização por perfil ainda não implementados. HTTP local apenas; não avalia TLS. Versões dos pacotes reutilizadas do laboratório anterior, sujeitas a auditoria.
