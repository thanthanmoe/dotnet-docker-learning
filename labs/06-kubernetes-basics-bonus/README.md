# Lab 06 — Bonus (Weeks 9–10): Kubernetes & GitOps Essentials for `.NET` Developers

> **အချိန်ကာလ:** ၂ ပတ် Bonus (Weeks 9–10)  
> **ရည်မှန်းချက်:** Gemini chat ထဲတွင် ဆွေးနွေးခဲ့သည့် Kubernetes (`K8s`), Helm နှင့် Argo CD (GitOps) တို့သည် `.NET` Developer ၏ Docker image ကို Production cluster ပေါ်သို့ ဘယ်လိုယူတင်သလဲဆိုတာ ကိုယ်တိုင် `kubectl` ဖြင့် စမ်းသပ်နားလည်ရန်။

---

## Step 1: Local Kubernetes Cluster ဖွင့်ခြင်း

Docker Desktop သွင်းလိုက်သည်နှင့် `kubectl` CLI တစ်ပါတည်း ပါဝင်လာပါသည် (အကယ်၍ မပါသေးပါက `winget install -e --id Kubernetes.kubectl` ဖြင့် သွင်းနိုင်ပါသည်)။

1. **Docker Desktop** → **Settings (⚙️)** → **Kubernetes** → **Enable Kubernetes** ကို အမှန်ခြစ်ပြီး **Apply & Restart** နှိပ်ပါ (သို့မဟုတ် `kind` cluster သုံးနိုင်သည်)။
2. Cluster အဆင်သင့်ဖြစ်မဖြစ် စစ်ဆေးပါ—
   ```powershell
   kubectl cluster-info
   kubectl get nodes
   ```

---

## Step 2: `.NET` API အတွက် Kubernetes Manifests ရေးသားခြင်း

Docker Compose တွင် service ၁ ခုသာ run ခဲ့သော်လည်း Kubernetes တွင် **Replicas (3 Pods)**, **Self-healing**, နှင့် **Liveness/Readiness Probes** (`/health`) များကို YAML ဖြင့် သတ်မှတ်ပါသည်။

### `k8s/configmap.yaml` (Non-sensitive config)
```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: taskapi-config
data:
  ASPNETCORE_ENVIRONMENT: "Production"
  ASPNETCORE_HTTP_PORTS: "8080"
```

### `k8s/deployment.yaml` (3 Replicas + Health Probes)
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: taskapi
spec:
  replicas: 3
  selector:
    matchLabels:
      app: taskapi
  template:
    metadata:
      labels:
        app: taskapi
    spec:
      containers:
        - name: taskapi
          image: taskapi:v1
          imagePullPolicy: IfNotPresent
          ports:
            - containerPort: 8080
          envFrom:
            - configMapRef:
                name: taskapi-config
          resources:
            requests:
              cpu: "100m"
              memory: "128Mi"
            limits:
              cpu: "500m"
              memory: "256Mi"
          readinessProbe:
            httpGet:
              path: /health
              port: 8080
            initialDelaySeconds: 5
            periodSeconds: 5
          livenessProbe:
            httpGet:
              path: /health
              port: 8080
            initialDelaySeconds: 15
            periodSeconds: 10
```

### `k8s/service.yaml` (Stable Networking)
```yaml
apiVersion: v1
kind: Service
metadata:
  name: taskapi-svc
spec:
  type: LoadBalancer
  selector:
    app: taskapi
  ports:
    - port: 8080
      targetPort: 8080
```

---

## Step 3: Deploy, Self-Healing & Rolling Update စမ်းသပ်ခြင်း

```powershell
# 1. Manifests များကို apply လုပ်ခြင်း
kubectl apply -f k8s/

# 2. Pod ၃ ခုနှင့် Service ကို ကြည့်ခြင်း
kubectl get pods -l app=taskapi
kubectl get svc taskapi-svc

# 3. Self-healing စမ်းသပ်ခြင်း — Pod တစ်ခုကို ဖျက်ကြည့်ပါ
kubectl delete pod <pod-name>
# ချက်ချင်း Pod အသစ်တစ်ခု အလိုအလျောက် ပြန်ဖန်တီးနေသည်ကို ကြည့်ပါ
kubectl get pods -l app=taskapi -w

# 4. Troubleshooting commands
kubectl describe pod <pod-name>
kubectl logs <pod-name>

# 5. Zero-downtime Rolling Update (image version အသစ်သို့ ပြောင်းခြင်း)
kubectl set image deployment/taskapi taskapi=taskapi:chiseled
kubectl rollout status deployment/taskapi
kubectl rollout undo deployment/taskapi
```

---

## Step 4: Team Workflow တွင် `Helm` နှင့် `Argo CD` (GitOps) ဘယ်နေရာက ဝင်သလဲ?

Gemini chat ထဲတွင် ဆွေးနွေးခဲ့သည့် GitOps ပုံစံအတိုင်း အဖွဲ့ကြီးများတွင်—
1. **Helm:** `deployment.yaml`, `service.yaml`, `ingress.yaml` တို့ကို Environment (`dev`, `staging`, `prod`) အလိုက် copy မကူးရအောင် `values.yaml` ဖြင့် template ထုတ်ပေးသည့် package manager ဖြစ်သည်။
2. **Argo CD (GitOps):**
   - CI (GitHub Actions) သည် Kubernetes cluster ထဲသို့ `kubectl apply` ဖြင့် တိုက်ရိုက် **Push** မလုပ်တော့ပါ။
   - ယင်းအစား CI သည် K8s Manifest Git Repo ထဲရှိ image tag (`v1.0.2`) ကိုသာ commit/PR လုပ်ပေးသည်။
   - Cluster အတွင်း၌ run နေသော **Argo CD** သည် Git repo ကို စောင့်ကြည့်နေပြီး tag အသစ်တွေ့သည်နှင့် **Pull** ဆွဲ၍ Rolling Update လုပ်ပေးသည်။ Rollback လုပ်လိုလျှင် `git revert` တစ်ကြောင်းတည်းဖြင့် ပြန်ဆုတ်နိုင်သည်။

---

## Weeks 9–10 Bonus Checklist
- [x] Local Kubernetes cluster တွင် `taskapi` ကို 3 replicas ဖြင့် deploy လုပ်နိုင်ပြီ
- [x] Pod တစ်ခု ဖျက်ကြည့်ပြီး Kubernetes Self-healing ကို မျက်မြင်စစ်ဆေးပြီးပြီ
- [x] `kubectl rollout status` နှင့် `rollout undo` စမ်းသပ်ပြီးပြီ
- [x] CI (`GitHub Actions`) → Manifest Repo → `Argo CD` (GitOps Pull) ဆက်စပ်ပုံကို ရှင်းလင်းစွာ နားလည်ပြီ
