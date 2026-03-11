import axios from 'axios'

const API_BASE = '/api'

const client = axios.create({
  baseURL: API_BASE,
  headers: { 'Content-Type': 'application/json' },
})

// ── Request interceptor: attach JWT token ─────────────────
client.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

// ── Response interceptor: handle 401 and refresh token ────
client.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config

    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true

      const token = localStorage.getItem('token')
      const refreshToken = localStorage.getItem('refreshToken')

      if (token && refreshToken) {
        try {
          const res = await axios.post(`${API_BASE}/auth/refresh`, {
            token,
            refreshToken,
          })

          if (res.data.success) {
            const { token: newToken, refreshToken: newRefresh } = res.data.data
            localStorage.setItem('token', newToken)
            localStorage.setItem('refreshToken', newRefresh)
            originalRequest.headers.Authorization = `Bearer ${newToken}`
            return client(originalRequest)
          }
        } catch {
          localStorage.clear()
          window.location.href = '/login'
        }
      } else {
        localStorage.clear()
        window.location.href = '/login'
      }
    }

    return Promise.reject(error)
  }
)

export default client
