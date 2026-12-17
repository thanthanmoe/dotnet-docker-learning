# Lab 05 (Weeks 7–8): Practical Deployment, HTTPS & Observability

> **အချိန်ကာလ:** ၂ ပတ် (Weeks 7–8)  
> **ရည်မှန်းချက်:** Containerized `.NET` App ကို အပြင် Server သို့မဟုတ် Cloud PaaS ပေါ်တွင် HTTPS ဖြင့် Deploy တင်တတ်ရန်နှင့် 12-Factor Structured Logging + Prometheus/Grafana Monitoring တပ်ဆင်နိုင်ရန်။

---

## Part A: Real-World Deployment Paths (`.NET` Developer အတွက် အလက်တွေ့ဆုံး နည်း ၂ ခု)

### Path 1: Linux VPS / Cloud VM + Docker Compose + Caddy (Automatic HTTPS)
အသေးစားမှ အလတ်စား project များအတွက် ကုန်ကျစရိတ်အသက်သာဆုံးနှင့် အမြန်ဆုံး Production setup ဖြစ်ပါသည်။ **Caddy** reverse proxy သည် Let's Encrypt SSL/TLS certificate ကို အလိုအလျောက် ရယူသက်တမ်းတိုးပေးပါသည်။

**`compose.prod.yaml` ဥပမာ:**
```yaml
services:
  api:
    image: ghcr.io/<your-username>/taskapi:latest
    restart: unless-stopped
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ConnectionStrings__Default: ${PROD_DB_CONNECTION}
    networks:
      - web

  caddy:
    image: caddy:2-alpine
    restart: unless-stopped
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./Caddyfile:/etc/caddy/Caddyfile:ro
      - caddy_data:/data
      - caddy_config:/config
    depends_on:
      - api
    networks:
      - web

volumes:
  caddy_data:
  caddy_config:

networks:
  web:
```

**`Caddyfile` ဥပမာ:**
```caddy
api.yourdomain.com {
    reverse_proxy api:8080
}
```

### Path 2: Managed Container PaaS (Server ထိန်းသိမ်းစရာမလို)
VM OS update နှင့် server security ကို ကိုယ်တိုင်မထိန်းလိုပါက—
- **Azure Container Apps (ACA):** `.NET` အတွက် အကောင်းဆုံး Cloud integration ရှိပြီး zero-to-N auto-scaling နှင့် built-in HTTPS ပါဝင်သည်။
- **AWS App Runner / ECS Fargate:** Container image URL ပေးလိုက်ရုံဖြင့် Load Balancer + HTTPS ကို အလိုအလျောက် တည်ဆောက်ပေးသည်။

---

## Part B: 12-Factor Structured Logging (`.NET` inside Containers)

Container များသည် ဖျက်လိုက် ပြန်ဆောက်လိုက် ဖြစ်နေသဖြင့် **container disk ထဲသို့ log file (`.txt`) မရေးသင့်ပါ**။ `stdout` / `stderr` သို့ JSON format ဖြင့် ထုတ်ပေးရပါမည်—

`TaskApi/Program.cs`:
```csharp
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
});
```
*(ထို့နောက် `docker logs taskapi` ဖြင့် ကြည့်လျှင် machine-readable JSON log များ ထွက်လာပြီး Grafana Loki / CloudWatch / Azure Monitor တို့ဖြင့် အလွယ်တကူ query လုပ်နိုင်မည်။)*

---

## Part C: Prometheus & Grafana ဖြင့် `.NET` Metrics စောင့်ကြည့်ခြင်း

### 1. ASP.NET Core တွင် Prometheus Metrics ထုတ်ပေးခြင်း
`TaskApi` ထဲသို့ `OpenTelemetry.Exporter.Prometheus.AspNetCore` (သို့မဟုတ် `prometheus-net.AspNetCore`) package ထည့်၍ `/metrics` endpoint ဖွင့်ပါ—
- Request count, Request duration (latency), Active connections, .NET GC & Memory usage များကို `/metrics` မှ ဖတ်ယူနိုင်ပါမည်။

### 2. Local Docker Compose ဖြင့် Prometheus + Grafana စမ်းသပ်ခြင်း
`compose.monitoring.yaml` ဖြင့်—
- **`prometheus` (`prom/prometheus:latest`):** `api:8080/metrics` ကို 5 စက္ကန့်တစ်ခါ scrape လုပ်မည် (`prometheus.yml` config ဖြင့်)။
- **`grafana` (`grafana/grafana:latest`):** Port `3000` တွင် ဖွင့်ပြီး Prometheus ကို Data Source အဖြစ် ချိတ်ဆက်ကာ ASP.NET Core Dashboard များဖြင့် traffic & latency graph များ ကြည့်ရှုပါ။

---

## Weeks 7–8 Completion Checklist
- [x] `compose.prod.yaml` + `Caddyfile` ဖြင့် Production-ready reverse proxy setup ပုံစံ နားလည်ပြီ
- [x] `.NET` API တွင် `AddJsonConsole()` 12-factor logging ပြောင်းလဲပြီး `docker logs` စစ်ပြီးပြီ
- [x] Local Docker Compose ဖြင့် Prometheus `/metrics` scrape + Grafana dashboard ချိတ်ဆက်ကြည့်ပြီးပြီ
