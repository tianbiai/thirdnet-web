<script setup lang="ts">
import { ref, markRaw, onMounted, onUnmounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { User, Lock } from '@element-plus/icons-vue'
import { useAuthStore } from '@/stores/auth'
import { useAppStore } from '@/stores/app'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const appStore = useAppStore()

const UserIcon = markRaw(User)
const LockIcon = markRaw(Lock)

const loginForm = ref({ user_name: '', password: '' })
const loading = ref(false)

// particle canvas
const canvasRef = ref<HTMLCanvasElement>()
let animId = 0

function initParticles() {
  const canvas = canvasRef.value
  if (!canvas) return
  const ctx = canvas.getContext('2d')!
  let w = canvas.width = window.innerWidth
  let h = canvas.height = window.innerHeight

  const COUNT = 80
  const MAX_DIST = 140
  const particles: { x: number; y: number; vx: number; vy: number; r: number }[] = []

  for (let i = 0; i < COUNT; i++) {
    particles.push({
      x: Math.random() * w,
      y: Math.random() * h,
      vx: (Math.random() - 0.5) * 0.4,
      vy: (Math.random() - 0.5) * 0.4,
      r: Math.random() * 1.5 + 0.5,
    })
  }

  function draw() {
    ctx.clearRect(0, 0, w, h)

    // grid
    ctx.strokeStyle = 'rgba(0, 113, 227, 0.04)'
    ctx.lineWidth = 1
    const gap = 60
    for (let x = 0; x < w; x += gap) {
      ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x, h); ctx.stroke()
    }
    for (let y = 0; y < h; y += gap) {
      ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(w, y); ctx.stroke()
    }

    // particles & connections
    for (let i = 0; i < COUNT; i++) {
      const p = particles[i]
      p.x += p.vx; p.y += p.vy
      if (p.x < 0 || p.x > w) p.vx *= -1
      if (p.y < 0 || p.y > h) p.vy *= -1

      ctx.beginPath()
      ctx.arc(p.x, p.y, p.r, 0, Math.PI * 2)
      ctx.fillStyle = 'rgba(0, 170, 255, 0.6)'
      ctx.fill()

      for (let j = i + 1; j < COUNT; j++) {
        const q = particles[j]
        const dx = p.x - q.x, dy = p.y - q.y
        const dist = Math.sqrt(dx * dx + dy * dy)
        if (dist < MAX_DIST) {
          ctx.beginPath()
          ctx.moveTo(p.x, p.y)
          ctx.lineTo(q.x, q.y)
          ctx.strokeStyle = `rgba(0, 170, 255, ${0.15 * (1 - dist / MAX_DIST)})`
          ctx.lineWidth = 0.6
          ctx.stroke()
        }
      }
    }

    // scanning line
    const scanY = (Date.now() / 30) % h
    const grad = ctx.createLinearGradient(0, scanY - 40, 0, scanY + 2)
    grad.addColorStop(0, 'rgba(0, 170, 255, 0)')
    grad.addColorStop(1, 'rgba(0, 170, 255, 0.07)')
    ctx.fillStyle = grad
    ctx.fillRect(0, scanY - 40, w, 42)

    animId = requestAnimationFrame(draw)
  }

  draw()

  const onResize = () => {
    w = canvas.width = window.innerWidth
    h = canvas.height = window.innerHeight
  }
  window.addEventListener('resize', onResize)
  onUnmounted(() => {
    cancelAnimationFrame(animId)
    window.removeEventListener('resize', onResize)
  })
}

onMounted(() => initParticles())

async function handleLogin() {
  if (!loginForm.value.user_name || !loginForm.value.password) return
  loading.value = true
  try {
    await authStore.login(loginForm.value.user_name, loginForm.value.password)
    appStore.showLoading()
    const redirect = (route.query.redirect as string) || '/'
    router.push(redirect)
  } catch {
    // error handled by adapter
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <canvas ref="canvasRef" class="particle-canvas" />

    <div class="glow glow-1" />
    <div class="glow glow-2" />

    <div class="login-card">
      <div class="login-header">
        <div class="login-logo">
          <svg viewBox="0 0 40 40" fill="none" xmlns="http://www.w3.org/2000/svg">
            <rect width="40" height="40" rx="10" fill="var(--el-color-primary)" />
            <path d="M12 20L18 26L28 14" stroke="#fff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" />
          </svg>
        </div>
        <h1 class="login-title">ThirdNet Admin</h1>
        <p class="login-subtitle">管理后台登录</p>
      </div>

      <el-form class="login-form" @submit.prevent="handleLogin">
        <el-form-item>
          <el-input v-model="loginForm.user_name" placeholder="请输入用户名" size="large" :prefix-icon="UserIcon" />
        </el-form-item>
        <el-form-item>
          <el-input v-model="loginForm.password" type="password" placeholder="请输入密码" size="large" :prefix-icon="LockIcon" show-password @keyup.enter="handleLogin" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="large" :loading="loading" class="login-btn" @click="handleLogin">登 录</el-button>
        </el-form-item>
      </el-form>

      <p class="login-footer">ThirdNet &copy; 2026</p>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  width: 100%;
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
  overflow: hidden;
  background: #0a0a0f;
  --el-input-bg-color: rgba(255, 255, 255, 0.05);
  --el-input-border-color: rgba(255, 255, 255, 0.08);
  --el-input-text-color: rgba(255, 255, 255, 0.85);
  --el-input-placeholder-color: rgba(255, 255, 255, 0.25);
}

/* particle canvas */
.particle-canvas {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  pointer-events: none;
  z-index: 0;
}

/* glowing orbs */
.glow {
  position: absolute;
  border-radius: 50%;
  pointer-events: none;
  filter: blur(100px);
  z-index: 0;
}
.glow-1 {
  width: 500px;
  height: 500px;
  top: -120px;
  right: -80px;
  background: rgba(0, 113, 227, 0.12);
  animation: pulse-glow 8s ease-in-out infinite;
}
.glow-2 {
  width: 400px;
  height: 400px;
  bottom: -100px;
  left: -60px;
  background: rgba(0, 170, 255, 0.08);
  animation: pulse-glow 10s ease-in-out infinite 3s;
}

@keyframes pulse-glow {
  0%, 100% { opacity: 1; transform: scale(1); }
  50% { opacity: 0.6; transform: scale(1.15); }
}

/* dark glass card */
.login-card {
  width: min(420px, 90vw);
  padding: 48px 40px 36px;
  background: rgba(255, 255, 255, 0.04);
  backdrop-filter: blur(24px);
  -webkit-backdrop-filter: blur(24px);
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: 20px;
  box-shadow:
    0 0 0 1px rgba(0, 170, 255, 0.06),
    0 8px 40px rgba(0, 0, 0, 0.5),
    inset 0 1px 0 rgba(255, 255, 255, 0.06);
  position: relative;
  z-index: 1;
}

.login-header {
  text-align: center;
  margin-bottom: 36px;
}

.login-logo {
  display: inline-flex;
  margin-bottom: 16px;
}

.login-logo svg {
  width: 48px;
  height: 48px;
  filter: drop-shadow(0 0 12px rgba(0, 113, 227, 0.5));
}

.login-title {
  font-size: 26px;
  font-weight: 700;
  color: #f0f0f5;
  letter-spacing: -0.5px;
}

.login-subtitle {
  font-size: 14px;
  color: rgba(255, 255, 255, 0.35);
  margin-top: 8px;
}

.login-form {
  margin-top: 8px;
}

/* 以下 :deep() 选择器因 Element Plus CSS 变量无法覆盖而保留 */
.login-form :deep(.el-input__wrapper) {
  border-radius: 10px;
  padding: 4px 12px;
  transition: box-shadow 0.25s ease, background 0.25s ease;
}

.login-form :deep(.el-input__wrapper:hover) {
  background: rgba(255, 255, 255, 0.07);
  box-shadow: 0 0 0 1px rgba(255, 255, 255, 0.15) inset;
}

.login-form :deep(.el-input__wrapper.is-focus) {
  background: rgba(255, 255, 255, 0.07);
  box-shadow: 0 0 0 1px rgba(0, 170, 255, 0.5) inset, 0 0 16px rgba(0, 170, 255, 0.08);
}

.login-form :deep(.el-input__prefix .el-icon) {
  color: rgba(255, 255, 255, 0.3);
}

.login-form :deep(.el-input__suffix .el-icon) {
  color: rgba(255, 255, 255, 0.3);
}

.login-form .el-form-item {
  margin-bottom: 20px;
}

.login-btn {
  width: 100%;
  height: 44px;
  border-radius: 10px;
  font-size: 15px;
  font-weight: 600;
  letter-spacing: 2px;
  background: linear-gradient(135deg, #0071e3, #00a8ff);
  border: none;
  transition: transform 0.15s ease, box-shadow 0.25s ease;
}

.login-btn:not(.is-loading):hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 20px rgba(0, 113, 227, 0.45), 0 0 40px rgba(0, 170, 255, 0.12);
}

.login-btn:not(.is-loading):active {
  transform: translateY(0);
}

.login-footer {
  text-align: center;
  font-size: 12px;
  color: rgba(255, 255, 255, 0.15);
  margin-top: 24px;
}

@media (max-width: 480px) {
  .login-card {
    padding: 24px 20px;
  }
}
</style>
