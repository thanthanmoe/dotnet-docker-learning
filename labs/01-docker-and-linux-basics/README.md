# Lab 01 (Week 1): Docker Fundamentals & Essential Linux inside Containers

> **အချိန်ကာလ:** ၇ ရက် (တစ်နေ့ ၁–၂ နာရီ)  
> **ရည်မှန်းချက်:** Docker Desktop ကို စတင် run ပြီး `.NET` sample container နှင့် Linux Ubuntu container များကို CLI မှ ကျွမ်းကျင်စွာ ကိုင်တွယ်နိုင်ရန်နှင့် Linux/Networking အခြေခံများကို Docker ထဲမှာပင် လက်တွေ့တတ်မြောက်ရန်။

---

## Pre-Flight Check (စတင်မီ စစ်ဆေးရန်)

သင့် Laptop တွင် `WSL 2 (v3.0.5.0)` နှင့် `.NET SDK 10.0.102` အသင့်ရှိပြီး `d:\Installer\Docker Desktop Installer.exe` ဖိုင်လည်း အသင့်ရှိနေပါသည်။

1. Docker Desktop မသွင်းရသေးပါက `d:\Installer\Docker Desktop Installer.exe` ကို run ၍ (**Use WSL 2 instead of Hyper-V** ကို အမှန်ခြစ်ပြီး) install လုပ်ပါ။ (Restart / Sign out တောင်းပါက ပြုလုပ်ပေးပါ။)
2. **Docker Desktop** app ကို Start menu မှ ဖွင့်ပါ (Engine `Running` ဖြစ်သည်အထိ ခဏစောင့်ပါ)။
3. Terminal / PowerShell အသစ်ဖွင့်၍ Docker Engine အလုပ်လုပ်မလုပ် စစ်ဆေးပါ —
   ```powershell
   docker info
   docker version
   docker compose version
   wsl --list --verbose
   ```
   *(အောင်မြင်ပါက `docker-desktop` state သည် `Running` ဖြစ်နေပြီး `Server: Docker Engine` info များ ပြသပါမည်။)*

---

## Day 1–2: ပထမဆုံး Container များနှင့် `.NET` Sample App

### Exercise 1: `hello-world` နှင့် Microsoft `.NET` Sample Container
```powershell
# 1. Docker setup မှန်မမှန် စစ်ဆေးခြင်း
docker run --rm hello-world

# 2. Microsoft ၏ Official ASP.NET Core Sample` App ကို background (-d) ဖြင့် run ခြင်း
docker run -d -p 8080:8080 --name sample-dotnet mcr.microsoft.com/dotnet/samples:aspnetapp
```

- Browser တွင် `http://localhost:8080` ကို ဖွင့်ကြည့်ပါ (သို့မဟုတ် PowerShell မှ `curl.exe -i http://localhost:8080` ဖြင့် စစ်ပါ)။

### Exercise 2: Running Container ကို စစ်ဆေးခြင်း (Inspect & Logs)
```powershell
# Run နေသော container စာရင်းကြည့်ခြင်း
docker ps

# Container ၏ console logs ကို real-time (-f) ကြည့်ခြင်း (Ctrl+C ဖြင့် ပြန်ထွက်ပါ)
docker logs -f sample-dotnet

# CPU နှင့် RAM သုံးစွဲမှု ကြည့်ခြင်း
docker stats --no-stream sample-dotnet

# IP address, Env vars, Mounts အသေးစိတ် ကြည့်ခြင်း
docker inspect sample-dotnet
```

---

## Day 3–4: `.NET` Developer အတွက် မရှိမဖြစ် Linux inside Containers

Windows ပေါ်တွင် develop လုပ်နေသော်လည်း Production Docker container အများစုသည် **Linux** ပေါ်တွင် run ပါသည်။ ၆ ပတ်ကြာ Linux သီးသန့်မသင်ဘဲ Ubuntu container ထဲ ဝင်၍ အရေးကြီး command များကို လက်တွေ့စမ်းပါမည်။

### Exercise 3: Ubuntu Container ထဲသို့ Interactive Shell (`bash`) ဖြင့် ဝင်ခြင်း
```powershell
docker run -it --rm ubuntu:24.04 bash
```

Container အတွင်းသို့ ရောက်ရှိပါက အောက်ပါ command များကို တစ်ခုချင်း စမ်းကြည့်ပါ—

```bash
# 1. File system နှင့် Directory structure
pwd
ls -la /
ls -la /etc
ls -la /var/log

# 2. User နှင့် File Permissions (Non-root container များတွင် အလွန်အရေးကြီးသည်)
whoami
id
mkdir -p /app && cd /app
echo "Console.WriteLine(\"Hello Linux\");" > app.txt
ls -l app.txt
chmod 644 app.txt
ls -l app.txt

# 3. Environment Variables နှင့် Processes
env
ps aux

# 4. Package install နှင့် Networking စစ်ဆေးခြင်း
apt-get update && apt-get install -y curl iproute2
curl -I https://example.com
ss -tulpn

# Container မှ ပြန်ထွက်ခြင်း (--rm ကြောင့် container အလိုအလျောက် ဖျက်သွားမည်)
exit
```

### (Optional) WSL2 Ubuntu Distro စမ်းသပ်ခြင်း
Docker container များ run ရန် WSL distro သီးသန့်မလိုသော်လည်း Windows ပေါ်တွင် full Linux terminal သုံးလိုပါက `wsl --install -d Ubuntu-24.04` ဖြင့် သွင်း၍ စမ်းကြည့်နိုင်ပါသည်—
```powershell
wsl -d Ubuntu-24.04
# ထဲရောက်လျှင် Windows d:\Installer\Docker folder ကို Linux path ဖြင့် မြင်ရပုံကို စစ်ပါ
ls -la "/mnt/d/Installer/Docker"
exit
```

---

## Day 5: Container Lifecycle & Cleanup

```powershell
# Container ကို ရပ်ခြင်း / ပြန်နှိုးခြင်း
docker stop sample-dotnet
docker ps -a
docker start sample-dotnet

# Running container ထဲသို့ ဝင်ကြည့်ခြင်း (sh သို့မဟုတ် bash)
docker exec -it sample-dotnet ls -la /app

# မလိုတော့သော container နှင့် image များ ရှင်းလင်းခြင်း
docker stop sample-dotnet
docker rm sample-dotnet
docker images
docker rmi mcr.microsoft.com/dotnet/samples:aspnetapp

# Disk space စစ်ဆေးခြင်းနှင့် အမှိုက်ရှင်းခြင်း
docker system df
docker system prune
```

---

## Day 6–7: Break & Fix Challenges (ကိုယ်တိုင် Error ရှာဖြေရှင်းရန်)

အောက်ပါ ပြဿနာ ၃ ခုကို တမင်ဖြစ်အောင် လုပ်ကြည့်ပြီး ဘာကြောင့်ဖြစ်သလဲ၊ ဘယ်လိုဖြေရှင်းရမလဲ စမ်းသပ်ပါ—

### Challenge 1: Port Already in Use
1. Container တစ်ခုကို `-p 8080:8080` ဖြင့် run ထားပါ (`--name web1`)။
2. ဒုတိယ container (`--name web2`) ကိုလည်း `-p 8080:8080` ဖြင့် ထပ် run ကြည့်ပါ။
3. **မေးခွန်း:** ဘာ error တက်သနည်း? Host port `8081` သို့ ပြောင်း၍ `web2` ကို ပြန် run ပါ (`-p 8081:8080`)။

### Challenge 2: `.NET 8+` Default Port မှားယွင်းချိတ်မိခြင်း (`80` vs `8080`)
- `.NET 6/7` ခေတ်တွင် container port သည် `80` ဖြစ်ခဲ့သော်လည်း `.NET 8`, `10`, `11` Official non-root images များတွင် **default port သည် `8080` ဖြစ်ပါသည်**။
1. `docker run -d -p 8085:80 --name wrong-port mcr.microsoft.com/dotnet/samples:aspnetapp` ဖြင့် run ကြည့်ပါ။
2. `http://localhost:8085` ဝင်ကြည့်လျှင် connection fail ဖြစ်နေပါမည်။
3. `docker logs wrong-port` ကို ဖတ်၍ `Now listening on: http://[::]:8080` ဖြစ်နေကြောင်း အတည်ပြုပြီး `-p 8085:8080` ဖြင့် ပြန်ပြင်ပါ။

### Challenge 3: Container သည် ချက်ချင်း Exit ဖြစ်သွားခြင်း
1. `docker run -d --name ubuntu-bg ubuntu:24.04` ဟု run ကြည့်ပါ။
2. `docker ps` တွင် မတွေ့ရဘဲ `docker ps -a` တွင် `Exited (0)` ဖြစ်နေရခြင်း အကြောင်းရင်းကို စဉ်းစားပါ။ *(အဖြေ: Container တစ်ခုသည် ၎င်းအတွင်းရှိ main process ပြီးဆုံးသည်နှင့် ရပ်သွားသောကြောင့် ဖြစ်သည်။ `sleep 60` ကဲ့သို့ ကြာရှည် run မည့် foreground process တစ်ခုခု ရှိနေရန် လိုအပ်ပါသည်။)*

---

## Week 1 Completion Checklist
- [x] `docker info` နှင့် `wsl -l -v` အောင်မြင်စွာ run နိုင်ပြီ
- [x] `docker run`, `ps`, `logs`, `exec`, `inspect`, `stop`, `rm` များကို မကြည့်ဘဲ ရိုက်နိုင်ပြီ
- [x] Linux file permissions (`chmod`, `id`) နှင့် `.NET` container default port (`8080`) ကို နားလည်ပြီ
- [x] Break & Fix challenge ၃ ခုလုံး ဖြေရှင်းပြီး `ROADMAP.md` တွင် အမှန်ခြစ်ပြီးပြီ
