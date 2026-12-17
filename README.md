# .NET 10 Docker, CI/CD, Observability & Kubernetes Portfolio

A hands-on, production-oriented **C# / .NET 10 LTS** containerization, DevSecOps CI/CD, observability, and Kubernetes reference repository.

## Architecture Overview

```mermaid
flowchart LR
    Dev["Developer Push / PR"] --> CI["GitHub Actions CI<br/>(dotnet test + Buildx + Trivy)"]
    CI -->|"main branch"| GHCR["GitHub Container Registry<br/>(ghcr.io/.../taskapi)"]
    GHCR --> Staging["Staging<br/>(Auto Deploy)"]
    Staging -->|"Manual Approval Gate"| Prod["Production<br/>(Caddy HTTPS / K8s)"]
    Prod --> Prom["Prometheus (:9090)"]
    Prom --> Graf["Grafana (:3000)"]
```

## What's Inside

| Phase / Lab | Focus | Key Artifacts |
| --- | --- | --- |
| **Lab 01** | Docker Fundamentals & Linux inside Containers | [labs/01-docker-and-linux-basics/README.md](labs/01-docker-and-linux-basics/README.md) |
| **Lab 02** | Multi-Stage `.NET 10` Chiseled `Dockerfile`, Non-Root (`$APP_UID`), Layer Caching, EF Core SQL Server | [Dockerfile](labs/02-dotnet-dockerfile/Dockerfile), [TaskApi](labs/02-dotnet-dockerfile/TaskApi/Program.cs), [TaskApi.Tests](labs/02-dotnet-dockerfile/TaskApi.Tests/UnitTest1.cs) |
| **Lab 03** | Multi-Container Stack (`TaskApi` + `MSSQL 2022` + `Redis` + `Nginx` Reverse Proxy), Healthchecks, Named Volumes, EF Core Migrations | [compose.yaml](labs/03-docker-compose-fullstack/compose.yaml), [nginx.conf](labs/03-docker-compose-fullstack/nginx.conf), [.env.example](labs/03-docker-compose-fullstack/.env.example) |
| **Lab 04** | GitHub Actions CI/CD: xUnit Gate, Buildx GHA Cache, Trivy Security Scan (`CRITICAL,HIGH`), `ghcr.io` Publish, `staging` Auto vs `production` Approval Gate | [.github/workflows/ci.yml](.github/workflows/ci.yml) |
| **Lab 05** | Production Deployment with Caddy Automatic HTTPS, 12-Factor Structured JSON Console Logging, Prometheus `/metrics` & Grafana Dashboard | [compose.prod.yaml](labs/05-deployment-and-monitoring/compose.prod.yaml), [Caddyfile](labs/05-deployment-and-monitoring/Caddyfile), [compose.monitoring.yaml](labs/05-deployment-and-monitoring/compose.monitoring.yaml), [prometheus.yml](labs/05-deployment-and-monitoring/prometheus.yml) |
| **Lab 06** | Local Kubernetes (`ConfigMap`, 3-Replica `Deployment` with `/health` Probes, `LoadBalancer` `Service`), Self-Healing, Zero-Downtime Rolling Update/Rollback, Helm & Argo CD GitOps | [k8s/configmap.yaml](labs/06-kubernetes-basics-bonus/k8s/configmap.yaml), [k8s/deployment.yaml](labs/06-kubernetes-basics-bonus/k8s/deployment.yaml), [k8s/service.yaml](labs/06-kubernetes-basics-bonus/k8s/service.yaml) |

## Quick Start

### 1. Run Unit Tests
```powershell
dotnet test labs/02-dotnet-dockerfile/TaskApi.Tests/TaskApi.Tests.csproj
```

### 2. Run Full-Stack Compose (`TaskApi` + `MSSQL 2022` + `Redis` + `Nginx`)
```powershell
cd labs/03-docker-compose-fullstack
Copy-Item .env.example .env
docker compose up -d --build
curl.exe -i http://localhost/health
```

### 3. Run Production HTTPS + Prometheus/Grafana Monitoring
```powershell
cd labs/05-deployment-and-monitoring
docker compose -f compose.prod.yaml -f compose.monitoring.yaml up -d --build
# HTTPS API:   https://localhost/health  |  https://localhost/metrics
# Prometheus:  http://localhost:9090/targets
# Grafana:     http://localhost:3000  (admin / admin)
```

### 4. Deploy to Local Kubernetes (3 Replicas)
```powershell
cd labs/06-kubernetes-basics-bonus
kubectl apply -f k8s/
kubectl get pods -l app=taskapi
curl.exe -i http://localhost:8080/health
```

## Enterprise GitOps Workflow (Helm + Argo CD)
1. **CI (GitHub Actions):** Runs `dotnet test`, builds hardened `aspnet:10.0-noble-chiseled-extra` image, scans with **Trivy**, and pushes immutable `:sha-<commit>` tag to `ghcr.io`.
2. **Packaging (Helm):** Templates `Deployment`, `Service`, and `ConfigMap` per environment (`values-staging.yaml`, `values-prod.yaml`).
3. **CD (Argo CD — Pull GitOps):** Watches the Git manifest repo from inside the Kubernetes cluster, automatically syncs desired state, prevents config drift, and enables single-commit `git revert` rollbacks.

---

- Full roadmap: [ROADMAP.md](ROADMAP.md)
- Step-by-step completion log: [PROGRESS.md](PROGRESS.md) (`28 / 28 Steps — 100%`)
