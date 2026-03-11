import { Outlet } from 'react-router-dom'
import { Activity } from 'lucide-react'

export default function AuthLayout() {
  return (
    <div className="min-h-screen bg-slate-950 flex items-center justify-center p-4 relative overflow-hidden">
      {/* Background Decorations */}
      <div className="absolute top-0 left-0 w-96 h-96 bg-teal-500/5 rounded-full blur-3xl -translate-x-1/2 -translate-y-1/2" />
      <div className="absolute bottom-0 right-0 w-96 h-96 bg-blue-500/5 rounded-full blur-3xl translate-x-1/2 translate-y-1/2" />

      <div className="w-full max-w-md relative z-10">
        {/* Logo */}
        <div className="flex items-center justify-center gap-3 mb-8">
          <div className="w-12 h-12 rounded-2xl gradient-teal flex items-center justify-center shadow-lg shadow-teal-500/20">
            <Activity className="w-6 h-6 text-white" />
          </div>
          <div>
            <h1 className="text-2xl font-bold text-white">Hospital<span className="text-teal-400">HMS</span></h1>
            <p className="text-xs text-slate-500">Management System</p>
          </div>
        </div>

        {/* Card */}
        <div className="glass-strong rounded-2xl p-8 gradient-border animate-scale-in">
          <Outlet />
        </div>

        <p className="text-center text-xs text-slate-600 mt-6">
          © 2026 Hospital Management System. All rights reserved.
        </p>
      </div>
    </div>
  )
}
