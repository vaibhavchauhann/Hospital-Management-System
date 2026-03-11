import { Bell, Search } from 'lucide-react'
import { useAuth } from '../contexts/AuthContext'

export default function Topbar({ title }) {
  const { user } = useAuth()

  return (
    <header className="h-16 glass-strong border-b border-slate-800 sticky top-0 z-30 flex items-center justify-between px-6">
      <h2 className="text-lg font-semibold text-white">{title}</h2>

      <div className="flex items-center gap-4">
        {/* Search */}
        <div className="hidden md:flex items-center bg-slate-800/60 rounded-xl px-3 py-2 gap-2 border border-slate-700/50 focus-within:border-teal-500/50 transition-colors">
          <Search className="w-4 h-4 text-slate-500" />
          <input
            type="text"
            placeholder="Search..."
            className="bg-transparent text-sm text-slate-200 placeholder:text-slate-500 w-48 focus:outline-none"
          />
        </div>

        {/* Notifications */}
        <button className="relative p-2 rounded-xl text-slate-400 hover:text-white hover:bg-slate-800 transition-colors">
          <Bell className="w-5 h-5" />
          <span className="absolute top-1.5 right-1.5 w-2 h-2 bg-teal-500 rounded-full animate-pulse-glow" />
        </button>

        {/* User Avatar */}
        <div className="flex items-center gap-3">
          <div className="w-8 h-8 rounded-full gradient-teal flex items-center justify-center text-sm font-bold text-white">
            {user?.fullName?.charAt(0) ?? 'U'}
          </div>
          <div className="hidden lg:block">
            <p className="text-sm font-medium text-white">{user?.fullName}</p>
            <p className="text-[10px] text-slate-500">{user?.roles?.[0]}</p>
          </div>
        </div>
      </div>
    </header>
  )
}
