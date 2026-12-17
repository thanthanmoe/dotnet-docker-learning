# Lab 04 (Weeks 5–6): CI/CD Pipelines with GitHub Actions

> **အချိန်ကာလ:** ၂ ပတ် (Weeks 5–6)  
> **ရည်မှန်းချက်:** GitHub Repository ထဲသို့ code push / Pull Request တင်တိုင်း Automated Build, xUnit Tests, Docker Build & Vulnerability Scan နှင့် Container Registry (`ghcr.io`) Push တို့ကို အလိုအလျောက် လုပ်ဆောင်နိုင်ရန်။

---

## Pipeline Flow

```mermaid
flowchart LR
    Push["Git Push / PR"] --> Test["dotnet restore, build, test (xUnit)"]
    Test --> Build["Docker Buildx (Cached Image)"]
    Build --> Scan["Trivy Vulnerability Scan"]
    Scan -->|"main branch only"| PushImg["Push to ghcr.io"]
    PushImg --> Staging["Auto Deploy: Staging"]
    Staging -->|"Manual Approval"| Prod["Deploy: Production"]
```

---

## Step 1: xUnit Test Project ထည့်သွင်းခြင်း

CI Pipeline တွင် စစ်ဆေးရန် `.NET` Test project တစ်ခု ထည့်ပါ—

```powershell
dotnet new xunit -n TaskApi.Tests -f net10.0
dotnet add TaskApi.Tests/TaskApi.Tests.csproj reference TaskApi/TaskApi.csproj
dotnet test
```

*(Health endpoint သို့မဟုတ် Business logic unit test အနည်းဆုံး ၁–၂ ခု ရေးထားပါ။ CI pipeline တွင် test fail လျှင် Docker image build/push ဆက်မလုပ်ဘဲ ရပ်တန့်သွားပုံကို စမ်းသပ်ရန် ဖြစ်သည်။)*

---

## Step 2: `.github/workflows/ci.yml` ဖန်တီးခြင်း

GitHub repository ၏ root အောက်ရှိ `.github/workflows/ci.yml` တွင် အောက်ပါ pipeline ကို ရေးသားပါ—

```yaml
name: .NET CI and Docker Publish

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

env:
  REGISTRY: ghcr.io
  IMAGE_NAME: ${{ github.repository }}/taskapi

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout repository
        uses: actions/checkout@v4

      - name: Setup .NET 10
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore -c Release

      - name: Run Unit Tests
        run: dotnet test --no-build -c Release --verbosity normal

  docker-build-and-push:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - name: Checkout repository
        uses: actions/checkout@v4

      - name: Set up Docker Buildx
        uses: docker/setup-buildx-action@v3

      - name: Log in to GitHub Container Registry
        if: github.event_name != 'pull_request'
        uses: docker/login-action@v3
        with:
          registry: ${{ env.REGISTRY }}
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}

      - name: Extract Docker metadata (tags & labels)
        id: meta
        uses: docker/metadata-action@v5
        with:
          images: ${{ env.REGISTRY }}/${{ env.IMAGE_NAME }}
          tags: |
            type=sha,prefix=sha-
            type=raw,value=latest,enable={{is_default_branch}}

      - name: Build (and Push on main)
        uses: docker/build-push-action@v6
        with:
          context: .
          push: ${{ github.event_name != 'pull_request' }}
          tags: ${{ steps.meta.outputs.tags }}
          labels: ${{ steps.meta.outputs.labels }}
          cache-from: type=gha
          cache-to: type=gha,mode=max
```

---

## Step 3: DevSecOps — Pipeline ထဲတွင် Image Security Scan ထည့်ခြင်း

Image push မလုပ်မီ High/Critical vulnerability ရှိမရှိ စစ်ဆေးရန် `trivy-action` ကို ထည့်သုံးနိုင်ပါသည်—
1. `push: false`, `load: true` ဖြင့် runner ပေါ်တွင် အရင် build ပါ။
2. `aquasecurity/trivy-action` ဖြင့် `CRITICAL,HIGH` vulnerability များကို scan စစ်ပါ။
3. Scan အောင်မြင်မှ registry သို့ push လုပ်ပါ။

---

## Step 4: GitHub Environments (`staging` vs `production`) နှင့် Secrets

GitHub Repository → **Settings → Environments** တွင်—
1. **`staging` environment:** Approval မလိုဘဲ `main` branch merge ပြီးတိုင်း Auto Deploy (Continuous Delivery/Deployment) လုပ်ရန် ထားပါ။
2. **`production` environment:** **Required reviewers** တွင် ကိုယ့် GitHub account ကို ထည့်ထားပါ။ Production deploy job မrun မီ လူကိုယ်တိုင် Approve နှိပ်မှ deploy တက်မည် (Continuous Delivery)။
3. **Secrets & Variables:** Server SSH key, Registry token, DB password များကို **Settings → Secrets and variables → Actions** တွင်သာ သိမ်းဆည်းပြီး code ထဲတွင် လုံးဝ မထည့်ပါနှင့်။

---

## Weeks 5–6 Completion Checklist
- [ ] Unit test fail ဖြစ်အောင် တမင်လုပ်ပြီး PR တွင် `docker-build-and-push` job မ run ဘဲ ရပ်သွားပုံကို စမ်းပြီးပြီ
- [x] `main` branch သို့ merge ပြီး GitHub Actions မှ `ghcr.io` သို့ image push အောင်မြင်ပြီ
- [ ] Pull Request (`push: false`) နှင့် `main` merge (`push: true`) ခွဲခြားအလုပ်လုပ်ပုံ နားလည်ပြီ
- [ ] GitHub Environments တွင် `production` manual approval gate စမ်းသပ်ပြီးပြီ
