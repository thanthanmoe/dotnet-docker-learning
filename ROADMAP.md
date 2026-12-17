# C# / .NET Developer အတွက် Docker, CI/CD နှင့် Deployment လက်တွေ့ Learning Roadmap

> **ရည်ရွယ်ချက်:** C# / .NET Developer တစ်ယောက်အနေဖြင့် နေ့စဉ်လုပ်ငန်းခွင် (Development, Testing, Automated CI/CD, Production Deployment) တွင် Docker နှင့် Container နည်းပညာများကို ကျွမ်းကျင်စွာ လက်တွေ့အသုံးချနိုင်ရန် ရေးဆွဲထားသော **၈ ပတ် Core + ၂ ပတ် Bonus** လမ်းညွှန်ဖြစ်ပါသည်။

---

## ၁။ စက်အခြေအနေ စစ်ဆေးချက် (Machine Readiness Report)

သင့် Windows စက်ကို တိုက်ရိုက်စစ်ဆေးထားသည့် လက်ရှိ Tool များ၏ အခြေအနေမှာ အောက်ပါအတိုင်း ဖြစ်ပါသည်—

| Tool / Component | စစ်ဆေးတွေ့ရှိသည့် Version / Status | လက်တွေ့လေ့ကျင့်မှုအတွက် မှတ်ချက် |
| --- | --- | --- |
| **Laptop & OS** | Windows 10 Enterprise (`Build 19045`), Intel Core i7-1355U (10C/12T), `16 GB RAM`, Hypervisor `Enabled` | Container များနှင့် Multi-container Compose stack run ရန် Hardware စွမ်းဆောင်ရည် အပြည့်အဝ လုံလောက်ပါသည်။ |
| **WSL 2** | `WSL v3.0.5.0` (Kernel `6.18.58.1`, Default Version: `2`, Distro မသွင်းရသေးပါ) | WSL 2 engine အသင့်ရှိပြီးဖြစ်သည်။ Docker Desktop သွင်းလိုက်လျှင် `docker-desktop` backend အလိုအလျောက် ချိတ်ဆက်ပါမည် (Optional: `wsl --install -d Ubuntu-24.04`)။ |
| **Docker Desktop (Engine / Compose)** | မသွင်းရသေးပါ (`d:\Installer\Docker Desktop Installer.exe` အသင့်ရှိသည်) | `L01-S01` မစမီ `d:\Installer\Docker Desktop Installer.exe` ကို run ၍ WSL 2 backend ဖြင့် install လုပ်ရန် လိုအပ်ပါသည်။ |
| **Docker Plugins & `kubectl`** | Docker Desktop သွင်းပြီးပါက `docker compose`, `buildx`, `scout`, `kubectl` တစ်ပါတည်း ပါဝင်လာမည် | သီးသန့် ထပ်သွင်းရန် မလိုဘဲ Phase 1 မှ Phase 6 (Bonus K8s) အထိ တန်းသုံးနိုင်ပါမည်။ |
| **.NET SDK & Runtimes** | SDK `10.0.102` (LTS), `9.0.321`, `8.0.428` / Runtimes: `.NET 10.0.16` (`ASP.NET Core 10.0.2`), `9.0.23`, `8.0.34` | Lab များတွင် စက်ထဲရှိ SDK နှင့် တိုက်ရိုက်ကိုက်ညီသော `.NET 10 LTS` (`-f net10.0`) ကို အဓိကသုံးပါမည်။ |
| **Git & Winget** | `git version 2.50.1.windows.1` + `winget` အသင့်ရှိသည် | GitHub Actions နှင့် Portfolio repo အတွက် အသင့်ရှိပါသည်။ |
| **GitHub CLI (`gh`)** | မသွင်းရသေးပါ (Optional) | Week 5 CI/CD တွင် GitHub Web UI သို့မဟုတ် `winget install --id GitHub.cli` ဖြင့် သုံးနိုင်ပါသည်။ |

> **စတင်မီ ၁ ချက် (`L01-S01`):** `d:\Installer\Docker Desktop Installer.exe` ကို install လုပ်ပြီး (WSL 2 option အမှန်ခြစ်၍) **Docker Desktop** application ကို ဖွင့်ထားပါ။

---

## ၂။ ဘာကြောင့် ၁၀ လအစား ၈ ပတ် (+ ၂ ပတ် Bonus) လမ်းကြောင်းဖြစ်သင့်သလဲ

Gemini chat ထဲတွင် ဆွေးနွေးခဲ့သော ၆ ဆင့် (၈–၁၀ လ) Roadmap သည် Full-time DevOps/SRE Engineer အဖြစ် သုညမှစမည့်သူများအတွက် ရည်ရွယ်ထားခြင်း ဖြစ်ပါသည်။ **C# / .NET Developer** တစ်ယောက် **တစ်နေ့ ၁–၂ နာရီ** လေ့လာပြီး အလုပ်တွင် တိုက်ရိုက်သုံးရန်အတွက် အောက်ပါအတိုင်း ပိုမိုထိရောက်အောင် ချိန်ညှိထားပါသည်—

1. **Coding အခြေခံနှင့် Enterprise Sysadmin Tool ဖောင်းပွမှုကို ဖြတ်တောက်ခြင်း:** Programming အခြေခံရှိပြီးသားဖြစ်၍ Jenkins, Ansible, Istio Service Mesh, HashiCorp Vault, Velero စသည်တို့ကို အစပိုင်းတွင် ချန်လှပ်ထားပါသည်။
2. **Linux & Networking ကို ၆ ပတ်ကြာ ခြောက်သွေ့စွာ သီးသန့်မသင်ဘဲ Docker နှင့် တွဲသင်ခြင်း:** Week 1 ကတည်းက Linux container ထဲ ဝင်ရင်း Permissions, Processes, Ports နှင့် Networking ကို လက်တွေ့တွဲလေ့ကျင့်ပါမည်။
3. **`.NET 10 LTS` (`net10.0`) Real Projects များဖြင့် တည်ဆောက်ခြင်း:** Example အတုများအစား ASP.NET Core Web API (`TaskApi`), PostgreSQL/SQL Server, Redis, xUnit Tests နှင့် HealthChecks များဖြင့် အဆင့်တိုင်းကို ချိတ်ဆက်ထားပါသည်။

---

## ၃။ နေ့စဉ် ၁–၂ နာရီ လေ့လာမှုပုံစံ (Daily Study Routine)

တစ်နေ့တာ လေ့လာချိန် **၆၀–၁၂၀ မိနစ်** ကို အောက်ပါအတိုင်း ခွဲဝေသုံးစွဲပါ—

- **၁၅–၂၀ မိနစ် (Concept):** သက်ဆိုင်ရာ Lab README မှ သဘောတရားနှင့် `.NET` Project တွင် ဘာကြောင့် လိုအပ်သလဲဆိုတာ ဖတ်ပါ။
- **၄၅–၆၀ မိနစ် (Hands-on Lab):** `labs/` အောက်ရှိ folder ထဲတွင် command များကို ကိုယ်တိုင်ရိုက်၍ build/run/test လုပ်ပါ။
- **၁၅–၂၀ မိနစ် (Break & Fix + Notes):** Error တမင်ဖြစ်အောင်လုပ်ပြီး logs ဖတ်ဖြေရှင်းပါ။ ပြီးလျှင် Git commit လုပ်၍ တစ်ပတ်ချင်းစီ မှတ်တမ်းတင်ပါ။
- **Cross-Conversation Step Tracking:** Conversation အသစ်ပြောင်းသွားလျှင်ပင် Agent သည် [AGENTS.md](AGENTS.md) rule အရ [PROGRESS.md](PROGRESS.md) ထဲမှ `L01-S01`..`L06-S04` အဆင့်ကို အလိုအလျောက် trace လိုက်ပြီး ဆက်သင်ပေးပါမည်။

---

## ၄။ ၈ ပတ် Core + ၂ ပတ် Bonus Learning Roadmap

### Phase 1 (Week 1): Docker Fundamentals & Essential Linux inside Containers
- **Goal:** Container vs VM သဘောတရား နားလည်ပြီး `.NET` sample container နှင့် Linux Ubuntu container များကို CLI မှ ကျွမ်းကျင်စွာ ကိုင်တွယ်နိုင်ရန်။
- **Lab Guide:** [labs/01-docker-and-linux-basics/README.md](labs/01-docker-and-linux-basics/README.md)
- [x] Docker Desktop install/start လုပ်ပြီး WSL2 ချိတ်ဆက်မှု စစ်ဆေးခြင်း (`docker info`, `docker compose version`, `wsl -l -v`)
- [x] `hello-world` နှင့် `mcr.microsoft.com/dotnet/samples:aspnetapp` container များ run ပြီး inspect/logs စစ်ခြင်း
- [x] Ubuntu container ထဲတွင် `.NET` Dev အတွက် မရှိမဖြစ် Linux (`/app`, `/var/log`, `chmod`, `chown`, `id`, `ps aux`, `env`, `curl`) လေ့ကျင့်ခြင်း
- [x] Break & Fix စိန်ခေါ်မှု ၃ ခု (Port conflict, `80` vs `8080`, Exited container) ဖြေရှင်းခြင်း

### Phase 2 (Weeks 2–3): Containerizing ASP.NET Core Apps (`Dockerfile` Mastery)
- **Goal:** ကိုယ်ပိုင် ASP.NET Core Web API (`net10.0`) ကို Production-ready, Secure, Size-optimized Docker Image အဖြစ် တည်ဆောက်တတ်ရန်။
- **Lab Guide:** [labs/02-dotnet-dockerfile/README.md](labs/02-dotnet-dockerfile/README.md)
- [x] `dotnet new webapi -n TaskApi -f net10.0` နှင့် `/health` endpoint ဖန်တီးခြင်း
- [x] `.dockerignore` နှင့် Multi-stage `Dockerfile` (`sdk:10.0` → `aspnet:10.0`) ရေးသားခြင်း
- [x] `.csproj` ကို အရင် copy ပြီး `dotnet restore` Layer Caching မြန်အောင် ချိန်ညှိခြင်း
- [x] Non-root user (`USER $APP_UID`), port `8080`, နှင့် `ConnectionStrings__Default` Env Var override စမ်းသပ်ခြင်း
- [x] `aspnet:10.0-noble-chiseled` ဖြင့် Image size နှိုင်းယှဉ်ခြင်း + `docker scout` security scan စစ်ခြင်း
- [x] `Dockerfile` vs .NET Built-in Container Publish (`dotnet publish /t:PublishContainer`) နှိုင်းယှဉ်ခြင်း

### Phase 3 (Week 4): Multi-Container `.NET` Stack with Docker Compose
- **Goal:** API တစ်ခုတည်းမဟုတ်ဘဲ Database, Cache နှင့် Reverse Proxy ပါဝင်သော Full-stack `.NET` environment ကို `compose.yaml` ဖြင့် တစ်ချက်တည်း run နိုင်ရန်။
- **Lab Guide:** [labs/03-docker-compose-fullstack/README.md](labs/03-docker-compose-fullstack/README.md)
- [x] ASP.NET Core API + PostgreSQL (သို့မဟုတ် SQL Server) + Redis + Nginx Reverse Proxy ချိတ်ဆက်ခြင်း
- [x] Custom Bridge Network နှင့် Named Volumes (Database data မပျောက်စေရန်) သတ်မှတ်ခြင်း
- [x] `.env` file စီမံခြင်းနှင့် `healthcheck` + `depends_on: condition: service_healthy` သုံးခြင်း
- [x] `docker compose down` vs `docker compose down -v` Data Persistence စမ်းသပ်ခြင်း

### Phase 4 (Weeks 5–6): CI/CD Pipelines with GitHub Actions
- **Goal:** GitHub ပေါ် Code push / PR တင်လိုက်တိုင်း Automated Build, xUnit Test, Security Scan နှင့် Image Push အလိုအလျောက် လုပ်ဆောင်နိုင်ရန်။
- **Lab Guide:** [labs/04-cicd-github-actions/README.md](labs/04-cicd-github-actions/README.md)
- [x] `TaskApi.Tests` (`dotnet new xunit -f net10.0`) Unit Test project ထည့်သွင်းခြင်း
- [x] `.github/workflows/ci.yml` ဖြင့် `dotnet restore`, `build`, `test` pipeline တည်ဆောက်ခြင်း
- [ ] Docker Buildx caching + Vulnerability scan + `ghcr.io` (GitHub Container Registry) သို့ versioned tag ဖြင့် push ခြင်း
- [ ] GitHub Environments (`staging` auto-deploy vs `production` manual approval) နှင့် Secrets စီမံခြင်း

### Phase 5 (Weeks 7–8): Practical Cloud Deployment, HTTPS & Observability
- **Goal:** Containerized `.NET` App ကို အပြင် Server / Cloud ပေါ်တွင် HTTPS ဖြင့် အမှန်တကယ် Deploy တင်ပြီး Logs နှင့် Metrics များ စောင့်ကြည့်နိုင်ရန်။
- **Lab Guide:** [labs/05-deployment-and-monitoring/README.md](labs/05-deployment-and-monitoring/README.md)
- [ ] **Path A (VPS / Cloud VM):** Linux VM ပေါ်တွင် Docker Compose + Caddy/Nginx Automatic HTTPS ဖြင့် Deploy လုပ်ခြင်း
- [ ] **Path B (Managed PaaS):** Azure Container Apps (သို့) AWS App Runner ဖြင့် Serverless Container Deploy လုပ်ပုံ လေ့လာခြင်း
- [ ] 12-Factor ASP.NET Core Structured Console JSON Logging ပြင်ဆင်ခြင်း
- [ ] Prometheus + Grafana dashboard ဖြင့် `.NET` HTTP request latency နှင့် memory metrics ကြည့်ရှုခြင်း

### Phase 6 — Bonus (Weeks 9–10): Kubernetes & GitOps Essentials for `.NET` Developers
- **Goal:** Enterprise အဖွဲ့များတွင် Kubernetes နှင့် Argo CD ကို ဘယ်လိုသုံးသလဲဆိုတာ ကိုယ်တိုင် `.NET` API တင်ကြည့်ပြီး လက်တွေ့နားလည်ရန်။
- **Lab Guide:** [labs/06-kubernetes-basics-bonus/README.md](labs/06-kubernetes-basics-bonus/README.md)
- [ ] Docker Desktop Kubernetes (သို့) `kind` ဖွင့်ပြီး `kubectl cluster-info` စစ်ဆေးခြင်း
- [ ] `TaskApi` အတွက် `Deployment` (3 replicas + Liveness/Readiness probes), `Service`, `ConfigMap`, `Secret` YAML ရေးသားခြင်း
- [ ] Pod တစ်ခုဖျက်ကြည့်ပြီး Self-healing စမ်းသပ်ခြင်း + Zero-downtime Rolling Update လုပ်ခြင်း
- [ ] `Helm` Chart နှင့် `Argo CD` (GitOps Pull-based sync) တို့၏ Team workflow အခန်းကဏ္ဍ နားလည်ခြင်း

---

## ၅။ Workspace ဖွဲ့စည်းပုံ (Repository Structure)

```text
d:\Installer\Docker\
├── .gitignore
├── AGENTS.md                                  # Conversation တိုင်း Agent အလိုအလျောက် လိုက်နာမည့် Step Rule
├── PROGRESS.md                                # လက်ရှိရောက်နေသော Step (L01-S01..L06-S04) နှင့် မှတ်တမ်း
├── ROADMAP.md                                 # ဤပင်မလမ်းညွှန်စာရွက်
└── labs/
    ├── 01-docker-and-linux-basics/README.md   # Week 1 (Day 1–7 အသေးစိတ်)
    ├── 02-dotnet-dockerfile/README.md         # Weeks 2–3 (.NET Dockerfile)
    ├── 03-docker-compose-fullstack/README.md  # Week 4 (API + DB + Redis + Nginx)
    ├── 04-cicd-github-actions/README.md       # Weeks 5–6 (GitHub Actions CI/CD)
    ├── 05-deployment-and-monitoring/README.md # Weeks 7–8 (Deploy + Prometheus/Grafana)
    └── 06-kubernetes-basics-bonus/README.md   # Weeks 9–10 (K8s & GitOps Bonus)
```
