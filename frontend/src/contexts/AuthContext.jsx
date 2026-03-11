import { createContext, useContext, useState, useEffect } from 'react'
import client from '../api/client'

const AuthContext = createContext(null)

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const token = localStorage.getItem('token')
    const userData = localStorage.getItem('user')
    if (token && userData) {
      try {
        setUser(JSON.parse(userData))
      } catch {
        localStorage.clear()
      }
    }
    setLoading(false)
  }, [])

  const login = async (email, password) => {
    const res = await client.post('/auth/login', { email, password })
    if (res.data.success) {
      const { token, refreshToken, userId, email: userEmail, fullName, roles } = res.data.data
      localStorage.setItem('token', token)
      localStorage.setItem('refreshToken', refreshToken)
      const userData = { userId, email: userEmail, fullName, roles }
      localStorage.setItem('user', JSON.stringify(userData))
      setUser(userData)
      return { success: true }
    }
    return { success: false, message: res.data.message }
  }

  const register = async (data) => {
    const res = await client.post('/auth/register', data)
    if (res.data.success) {
      const { token, refreshToken, userId, email, fullName, roles } = res.data.data
      localStorage.setItem('token', token)
      localStorage.setItem('refreshToken', refreshToken)
      const userData = { userId, email, fullName, roles }
      localStorage.setItem('user', JSON.stringify(userData))
      setUser(userData)
      return { success: true }
    }
    return { success: false, message: res.data.message, errors: res.data.errors }
  }

  const logout = async () => {
    try {
      await client.post('/auth/revoke')
    } catch {
      // ignore errors on logout
    }
    localStorage.clear()
    setUser(null)
  }

  const hasRole = (role) => {
    return user?.roles?.includes(role) ?? false
  }

  const isAdmin = () => hasRole('Admin')
  const isDoctor = () => hasRole('Doctor')

  return (
    <AuthContext.Provider value={{
      user, loading, login, register, logout,
      hasRole, isAdmin, isDoctor,
      isAuthenticated: !!user,
    }}>
      {children}
    </AuthContext.Provider>
  )
}

export const useAuth = () => {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used within AuthProvider')
  return context
}
