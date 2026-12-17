# Lab 03 (Week 4): Multi-Container `.NET` Stack with Docker Compose

> **အချိန်ကာလ:** ၁ ပတ် (Week 4)  
> **ရည်မှန်းချက်:** `ASP.NET Core Web API` + `PostgreSQL` (သို့မဟုတ် SQL Server) + `Redis` + `Nginx Reverse Proxy` တို့ကို `compose.yaml` တစ်ဖိုင်တည်းဖြင့် ချိတ်ဆက် Run နိုင်ရန်။

---

## Stack Architecture

```mermaid
flowchart LR
    Client["Browser / Postman (localhost:80)"] --> Nginx["Nginx Reverse Proxy"]
    Nginx --> Api["TaskApi (.NET 10 Web API)"]
    Api --> Db[("PostgreSQL 17 (Named Volume)")]
    Api --> Redis[("Redis 7 Cache")]
```

---

## Step 1: `.env` နှင့် `.env.example` ပြင်ဆင်ခြင်း

Database password များကို `compose.yaml` ထဲတွင် hardcode မရေးဘဲ `.env` ဖိုင်မှ ဖတ်ယူပါမည် (`.env` ကို `.gitignore` တွင် ignore လုပ်ထားပြီးဖြစ်သည်)—

**`.env.example` (Git ထဲတင်ရန် template):**
```env
POSTGRES_DB=taskdb
POSTGRES_USER=taskuser
POSTGRES_PASSWORD=ChangeMeStrongPassword123!
ASPNETCORE_ENVIRONMENT=Development
```

လက်တွေ့စမ်းသပ်ရန် `.env.example` ကို `.env` အဖြစ် copy ကူးပါ—
```powershell
Copy-Item .env.example .env
```

---

## Step 2: `compose.yaml` ရေးသားခြင်း

အောက်ပါ `compose.yaml` တွင် အဓိက Production pattern ၄ ခုကို လေ့လာပါ—
1. **Custom Network (`app-net`):** Service name များ (`postgres`, `redis`, `api`) ကို DNS hostname အဖြစ် တိုက်ရိုက်ခေါ်သုံးနိုင်သည်။
2. **Named Volume (`pgdata`):** Container ဖျက်သော်လည်း Database data မပျောက်စေရန် ထိန်းသိမ်းသည်။
3. **Healthcheck + `depends_on: condition: service_healthy`:** Postgres အမှန်တကယ် ready ဖြစ်မှ `.NET` API container စတင်စေသည်။
4. **Nginx Reverse Proxy:** Port `80` မှ ဝင်လာသော request များကို internal network မှတဆင့် `api:8080` သို့ လွှဲပေးသည်။

```yaml
services:
  postgres:
    image: postgres:17-alpine
    environment:
      POSTGRES_DB: ${POSTGRES_DB}
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    volumes:
      - pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U ${POSTGRES_USER} -d ${POSTGRES_DB}"]
      interval: 5s
      timeout: 5s
      retries: 10
    networks:
      - app-net

  redis:
    image: redis:7-alpine
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 5s
      timeout: 3s
      retries: 5
    networks:
      - app-net

  api:
    build:
      context: ../02-dotnet-dockerfile
      dockerfile: Dockerfile
    environment:
      ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT}
      ConnectionStrings__Default: Host=postgres;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}
      ConnectionStrings__Redis: redis:6379
    depends_on:
      postgres:
        condition: service_healthy
      redis:
        condition: service_healthy
    networks:
      - app-net

  nginx:
    image: nginx:1.27-alpine
    ports:
      - "80:80"
    volumes:
      - ./nginx.conf:/etc/nginx/conf.d/default.conf:ro
    depends_on:
      - api
    networks:
      - app-net

volumes:
  pgdata:

networks:
  app-net:
    driver: bridge
```

*(မှတ်ချက် — SQL Server ကို ပိုသုံးလေ့ရှိပါက `postgres` service အစား `mcr.microsoft.com/mssql/server:2022-latest` + `ACCEPT_EULA=Y` + `MSSQL_SA_PASSWORD` ဖြင့် အစားထိုးနိုင်ပါသည်။)*

---

## Step 3: `nginx.conf` ဖန်တီးခြင်း

```nginx
server {
    listen 80;

    location / {
        proxy_pass http://api:8080;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

---

## Step 4: Stack Run ခြင်းနှင့် EF Core Migrations စဉ်းစားပုံ

```powershell
# Build နှင့် background ဖြင့် start လုပ်ခြင်း
docker compose up -d --build

# Service အားလုံး၏ status နှင့် health စစ်ဆေးခြင်း
docker compose ps

# Service တစ်ခုချင်းစီ၏ logs ကြည့်ခြင်း
docker compose logs -f api

# Nginx မှတဆင့် API health စစ်ဆေးခြင်း
curl.exe -i http://localhost/health
```

### EF Core Migrations ကို Container ထဲတွင် ဘယ်လို Run မလဲ?
- **Development တွင်:** API startup (`Program.cs`) တွင် `dbContext.Database.Migrate()` သို့မဟုတ် host မှ `dotnet ef database update` run နိုင်ပါသည်။
- **Production တွင်:** Multi-replica container များ ပြိုင်တူ migrate မဖြစ်စေရန် `dotnet ef migrations bundle` ဖြင့် standalone executable ထုတ်၍ CI/CD job သို့မဟုတ် separate init container မှ run ခြင်းသည် အကောင်းဆုံးဖြစ်ပါသည်။

---

## Step 5: Data Persistence စမ်းသပ်ခြင်း (`down` vs `down -v`)

1. Database ထဲသို့ sample row/table တစ်ခု ထည့်ပါ (သို့မဟုတ် `docker compose exec postgres psql -U taskuser -d taskdb -c "CREATE TABLE test_tbl(id int); INSERT INTO test_tbl VALUES (1);"` ဖြင့် စမ်းပါ)။
2. `docker compose down` ဖြင့် container များ ဖျက်ပြီး `docker compose up -d` ဖြင့် ပြန်နှိုးပါ → **Data ကျန်နေသေးသည်ကို စစ်ဆေးပါ** (`SELECT * FROM test_tbl;`)။
3. `docker compose down -v` (Volume ပါ ဖျက်ခြင်း) run လိုက်ပါက DB volume အသစ်ဖြစ်သွားပြီး data အားလုံး ရှင်းလင်းသွားသည်ကို နားလည်ပါ။

---

## Week 4 Completion Checklist
- [x] `compose.yaml` ဖြင့် API + PostgreSQL + Redis + Nginx ကို တစ်ချက်တည်း `up -d` လုပ်နိုင်ပြီ
- [x] `healthcheck` နှင့် `depends_on: condition: service_healthy` အလုပ်လုပ်ပုံကို နားလည်ပြီ
- [x] `docker compose exec` ဖြင့် container အချင်းချင်း network name ဖြင့် ချိတ်ဆက်မှု စစ်ဆေးပြီးပြီ
- [x] `docker compose down` နှင့် `docker compose down -v` ကွာခြားချက်ကို လက်တွေ့စမ်းပြီးပြီ
