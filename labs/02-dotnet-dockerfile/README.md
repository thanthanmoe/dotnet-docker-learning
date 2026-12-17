# Lab 02 (Weeks 2–3): Containerizing ASP.NET Core Apps (`Dockerfile` Mastery)

> **အချိန်ကာလ:** ၂ ပတ် (Weeks 2–3)  
> **ရည်မှန်းချက်:** ကိုယ်ပိုင် ASP.NET Core Web API (`net10.0` LTS) ကို Multi-stage `Dockerfile` ဖြင့် Build လုပ်ပြီး Production-ready, Secure, Size-optimized Docker Image အဖြစ် ဖန်တီးနိုင်ရန်။

---

## အရေးကြီး မှတ်ချက် — `.NET 10 LTS` (`net10.0`) ရွေးချယ်မှု

သင့် Laptop တွင် `.NET SDK 10.0.102` (LTS) နှင့်အတူ `.NET 10.0.16` / `ASP.NET Core 10.0.2` runtime (အပြင် `.NET 9.0` နှင့် `.NET 8.0`) ပါဝင်ပြီးဖြစ်ပါသည်။ Official Microsoft Container Registry (MCR) image များဖြစ်သည့် `mcr.microsoft.com/dotnet/sdk:10.0` နှင့် `mcr.microsoft.com/dotnet/aspnet:10.0` တို့နှင့် တိုက်ရိုက်ကိုက်ညီစွာ တွဲသုံးနိုင်ရန် project ဖန်တီးတိုင်း **`-f net10.0`** ကို သတ်မှတ်ပါ—

```powershell
# ဤ folder (labs/02-dotnet-dockerfile/) အတွင်းတွင် project ဖန်တီးရန်
dotnet new webapi -n TaskApi -f net10.0
```

---

## Step 1: Health Check Endpoint ထည့်သွင်းခြင်း

Container orchestration (Compose / Kubernetes / Cloud PaaS) များသည် App အဆင်သင့်ဖြစ်မဖြစ် စစ်ဆေးရန် `/health` endpoint လိုအပ်ပါသည်။ `TaskApi/Program.cs` တွင် အောက်ပါအတိုင်း ထည့်သွင်းပါ—

```csharp
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");
```

Local တွင် အရင်စမ်း run ကြည့်ပါ—
```powershell
dotnet run --project TaskApi
# Browser သို့မဟုတ် curl ဖြင့် http://localhost:<port>/health ကို စစ်ပါ ("Healthy" ပြန်လာရမည်)
```

---

## Step 2: `.dockerignore` ဖန်တီးခြင်း

`bin/`, `obj/`, `.git/` တို့ကို Docker build context ထဲ မပါသွားစေရန် `TaskApi` folder ဘေးတွင် `.dockerignore` ဖန်တီးပါ (`build` မြန်စေပြီး secrets မပေါက်ကြားစေရန် ဖြစ်သည်)—

```gitignore
**/.git
**/.vs
**/bin
**/obj
**/out
**/.env
Dockerfile*
compose*.yaml
```

---

## Step 3: Multi-Stage `Dockerfile` ရေးသားခြင်း (Best Practices)

အောက်ပါ `Dockerfile` တွင် အဓိက နည်းပညာ ၄ ခု ပါဝင်ပါသည်—
1. **Multi-stage Build:** Build stage (`sdk:10.0`, 800MB+) မှ compile ထုတ်ပြီး Runtime stage (`aspnet:10.0`, ~220MB) ထဲသို့ published binary များသာ ကူးယူခြင်း။
2. **Layer Caching:** `*.csproj` ကို အရင် copy ပြီး `dotnet restore` လုပ်ထားသဖြင့် C# code ပြင်တိုင်း NuGet package များ ထပ် download မလုပ်တော့ပါ။
3. **Non-root Security:** `USER $APP_UID` ဖြင့် root မဟုတ်သော user အနေဖြင့် run ခြင်း။
4. **Port `8080`:** Non-root user သည် privileged port `80` ကို bind မလုပ်နိုင်သဖြင့် `ASPNETCORE_HTTP_PORTS=8080` ကို သုံးခြင်း။

```dockerfile
# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Layer caching အတွက် .csproj ကို အရင် copy ပြီး restore လုပ်သည်
COPY TaskApi/TaskApi.csproj TaskApi/
RUN dotnet restore TaskApi/TaskApi.csproj

# ကျန် code များ copy ပြီး Release publish ထုတ်သည်
COPY TaskApi/ TaskApi/
WORKDIR /src/TaskApi
RUN dotnet publish TaskApi.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "TaskApi.dll"]
```

Build နှင့် Run စမ်းသပ်ခြင်း—
```powershell
docker build -t taskapi:v1 .
docker run -d -p 8080:8080 --name taskapi-v1 taskapi:v1
curl.exe -i http://localhost:8080/health
```

---

## Step 4: `.NET` Configuration Override နှင့် Layer Cache စမ်းသပ်ခြင်း

1. **Environment Variable Override:** `appsettings.json` ထဲမှ nested key များ (ဥပမာ `ConnectionStrings:Default`) ကို Docker container run သည့်အခါ double underscore (`__`) ဖြင့် override လုပ်နိုင်ပါသည်—
   ```powershell
   docker run --rm -p 8081:8080 `
     -e ASPNETCORE_ENVIRONMENT=Staging `
     -e ConnectionStrings__Default="Host=db;Database=taskdb;Username=app" `
     taskapi:v1
   ```
2. **Layer Cache Test:** `Program.cs` ထဲတွင် comment တစ်ကြောင်းပြင်ပြီး `docker build -t taskapi:v1 .` ကို ပြန် run ကြည့်ပါ။ `dotnet restore` step တွင် `[CACHED]` ဖြစ်နေပြီး စက္ကန့်ပိုင်းအတွင်း ပြီးဆုံးသွားသည်ကို တွေ့ရပါမည်။

---

## Step 5: Ubuntu Chiseled Image & Vulnerability Scan

### 5.1 Image Size လျှော့ချခြင်း (Chiseled / Distroless)
`Dockerfile` ၏ final stage base image ကို `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled` သို့ ပြောင်း၍ `taskapi:chiseled` အဖြစ် build ကြည့်ပါ—
- Chiseled image တွင် `bash`, `apt`, `curl` စသည့် shell tool များ မပါဝင်တော့သဖြင့် image size ~100MB ဝန်းကျင်အထိ သေးသွားပြီး attack surface အလွန်နည်းသွားပါသည်။
- `docker images taskapi` ဖြင့် `v1` နှင့် `chiseled` ၏ size ကွာခြားချက်ကို နှိုင်းယှဉ်ပါ။

### 5.2 Docker Scout ဖြင့် Security Scan စစ်ဆေးခြင်း
```powershell
docker scout quickview taskapi:v1
docker scout quickview taskapi:chiseled
```
*(Chiseled image တွင် CVE vulnerability အရေအတွက် သိသိသာသာ နည်းပါးသွားသည်ကို စစ်ဆေးပါ။)*

---

## Bonus Comparison: `Dockerfile` vs `dotnet publish /t:PublishContainer`

.NET SDK 8+ မှစ၍ `Dockerfile` မရေးဘဲ SDK ကိုယ်တိုင် container image ထုတ်ပေးနိုင်ပါသည်—
```powershell
dotnet publish TaskApi/TaskApi.csproj -c Release /t:PublishContainer -p:ContainerRepository=taskapi-sdk
```
- **ဘယ်အချိန် `PublishContainer` သုံးမလဲ?** ရိုးရှင်းသော `.NET` microservice များ အမြန် image ထုတ်လိုသည့်အခါ။
- **ဘယ်အချိန် `Dockerfile` သုံးမလဲ?** OS package ထပ်သွင်းရန်လိုခြင်း (ဥပမာ `wkhtmltopdf`, `ffmpeg`), Node/Frontend build ပါ တွဲ build ရန်လိုခြင်း၊ CI/CD tool အားလုံးနှင့် standard ဖြစ်စေလိုခြင်း။

---

## Weeks 2–3 Completion Checklist
- [x] `TaskApi` (`net10.0`) တွင် `/health` endpoint ထည့်ပြီး Docker image build နိုင်ပြီ
- [x] Multi-stage build နှင့် `.csproj` layer caching ကြောင့် rebuild မြန်လာပုံကို လက်တွေ့တွေ့ပြီ
- [x] Non-root (`$APP_UID`) နှင့် `ConnectionStrings__Default` Env Var override စမ်းသပ်ပြီးပြီ
- [x] `aspnet:10.0` vs `aspnet:10.0-noble-chiseled` size နှင့် `docker scout` scan ရလဒ် နှိုင်းယှဉ်ပြီးပြီ
