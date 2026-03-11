import { NavLink, useLocation } from 'react-router-dom'
import {
  LayoutDashboard, Users, Stethoscope, CalendarDays,
  ChevronLeft, ChevronRight, Activity, LogOut,
} from 'lucide-react'
import { useAuth } from '../contexts/AuthContext'

const navItems = [
  { path: '/', icon: LayoutDashboard, label: 'Dashboard' },
  { path: '/patients', icon: Users, label: 'Patients' },
  { path: '/doctors', icon: Stethoscope, label: 'Doctors' },
  { path: '/appointments', icon: CalendarDays, label: 'Appointments' },
]

export default function Sidebar({ collapsed, onToggle }) {
  const { logout, user } = useAuth()
  const location = useLocation()

  return (
    <aside className={`fixed top-0 left-0 h-screen bg-slate-900 border-r border-slate-800 flex flex-col transition-all duration-300 z-40 ${collapsed ? 'w-[72px]' : 'w-[260px]'}`}>
      {/* Logo */}
      <div className="flex items-center gap-3 px-5 h-16 border-b border-slate-800 shrink-0">
        <div className="w-9 h-9 rounded-xl gradient-teal flex items-center justify-center shrink-0">
          <Activity className="w-5 h-5 text-white" />
        </div>
        {!collapsed && (
          <div className="animate-fade-in overflow-hidden">
            <h1 className="text-sm font-bold text-white whitespace-nowrap">Hospital<span className="text-teal-400">HMS</span></h1>
            <p className="text-[10px] text-slate-500 whitespace-nowrap">Management System</p>
          </div>
        )}
      </div>

      {/* Navigation */}
      <nav className="flex-1 py-4 px-3 space-y-1 overflow-y-auto">
        {navItems.map(({ path, icon: Icon, label }) => {
          const isActive = path === '/' ? location.pathname === '/' : location.pathname.startsWith(path)
          return (
            <NavLink
              key={path}
              to={path}
              className={`flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-medium transition-all duration-200 group
                ${isActive
                  ? 'gradient-teal text-white shadow-lg shadow-teal-500/20'
                  : 'text-slate-400 hover:text-white hover:bg-slate-800'
                }`}
            >
              <Icon className={`w-5 h-5 shrink-0 ${isActive ? '' : 'group-hover:text-teal-400'} transition-colors`} />
              {!collapsed && <span className="animate-fade-in whitespace-nowrap">{label}</span>}
            </NavLink>
          )
        })}
      </nav>

      {/* User + Collapse */}
      <div className="border-t border-slate-800 p-3 space-y-2">
        {!collapsed && user && (
          <div className="px-3 py-2 animate-fade-in">
            <p className="text-xs font-semibold text-white truncate">{user.fullName}</p>
            <p className="text-[10px] text-slate-500 truncate">{user.roles?.[0] ?? 'User'}</p>
          </div>
        )}

        <button
          onClick={logout}
          className="flex items-center gap-3 w-full px-3 py-2.5 rounded-xl text-sm text-red-400 hover:bg-red-500/10 transition-colors"
        >
          <LogOut className="w-5 h-5 shrink-0" />
          {!collapsed && <span className="animate-fade-in">Logout</span>}
        </button>

        <button
          onClick={onToggle}
          className="flex items-center justify-center w-full py-2 rounded-lg text-slate-500 hover:text-white hover:bg-slate-800 transition-colors"
        >
          {collapsed ? <ChevronRight className="w-4 h-4" /> : <ChevronLeft className="w-4 h-4" />}
        </button>
      </div>
    </aside>
  )
}
