# sample-nlog

[![Build & Test](https://github.com/gordon-hung/sample-nlog/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-nlog/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-nlog) [![codecov](https://codecov.io/github/gordon-hung/sample-nlog/graph/badge.svg)](https://codecov.io/github/gordon-hung/sample-nlog) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-nlog&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-nlog) [![OSV-Scanner](https://github.com/gordon-hung/sample-nlog/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-nlog/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

## Purpose and scope

An educational codebase that demonstrates **NLog** integration patterns with multiple logging targets in ASP.NET Core. It contains five demo applications, each showing how to send NLog output to a different system: console/file, Elasticsearch, Loki, Seq and Sentry.

## Repository structure

All demo projects live under `src`. Each one is a complete ASP.NET Core Web API with NLog configured for a specific destination.

| Project | Target |
|---|---|
| `SampleNLog.AppConsole` | Console and file |
| `SampleNLog.AppElasticsearch` | Elasticsearch |
| `SampleNLog.AppLoki` | Grafana Loki |
| `SampleNLog.AppSeq` | Seq |
| `SampleNLog.AppSentry` | Sentry |

Each app keeps its NLog setup in `Program.cs` and `nlog.config`. The Web API plumbing that is the same everywhere (controllers, OpenAPI, health checks) lives in `SampleNLog.ServiceDefaults`.

## Key features

### Standardised API endpoints
- `LoggersController` with endpoints that write Error, Info, Warning, Debug and Trace logs
- `InfoController` that returns system information
- Health checks at `/live` and `/healthz`

### Documentation
- Swagger UI (`/swagger`), ReDoc (`/api-docs`) and Scalar (`/scalar/v1`) from `/openapi/v1.json`
- `.http` files for quick endpoint testing

### Development practices
- `.editorconfig` for consistent formatting
- CI with GitHub Actions
- Health monitoring and environment-specific configuration

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download), plus the target system for the app you run (Elasticsearch, Loki, Seq or Sentry; see [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)). Connection settings are in each project's `appsettings.json`.

```bash
dotnet build
dotnet run --project src/SampleNLog.AppConsole
```

Call the `LoggersController` endpoints and check the output in the target system.

## Sources

- [NLog](https://github.com/NLog/NLog)
- [NLog.Extensions.Logging](https://github.com/NLog/NLog.Extensions.Logging)
- [NLog.Web](https://github.com/NLog/NLog.Web)
- [NLog.Targets.ElasticSearch](https://github.com/markmcdowell/NLog.Targets.ElasticSearch)
- [NLog.Targets.Loki](https://github.com/corentinaltepe/nlog.loki)
- [NLog.Targets.Sentry3](https://github.com/CurtisInstruments/NLog.Targets.Sentry)
- [NLog.Targets.Seq](https://github.com/datalust/nlog-targets-seq)

## Running the tests

```bash
dotnet test
```

The tests in `tests/SampleNLog.AppTests` need none of the target systems: every NLog target is replaced with a memory target.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
