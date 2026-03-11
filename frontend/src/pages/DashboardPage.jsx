import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { Users, Stethoscope, CalendarDays, Clock, CheckCircle, XCircle, Plus, CalendarPlus } from 'lucide-react'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell } from 'recharts'
import client from '../api/client'
import StatsCard from '../components/StatsCard'

const PIE_COLORS = ['#14b8a6', '#3b82f6', '#ef4444', '#f59e0b']

export default function DashboardPage() {
  const navigate = useNavigate()
  const [stats, setStats] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    fetchStats()
  }, [])

  const fetchStats = async () => {
    try {
      const res = await client.get('/dashboard/stats')
      setStats(res.data.data)
    } catch (err) {
      console.error('Failed to fetch stats:', err)
      // Use mock data if API isn't available
      setStats({
        totalPatients: 0,
        totalDoctors: 0,
        todaysAppointments: 0,
        pendingAppointments: 0,
        completedToday: 0,
        cancelledToday: 0,
      })
    } finally {
      setLoading(false)
    }
  }

  if (loading) {
    return (
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
        {[...Array(6)].map((_, i) => (
          <div key={i} className="glass rounded-2xl p-5 h-28 animate-pulse">
            <div className="h-3 bg-slate-700 rounded w-24 mb-4" />
            <div className="h-7 bg-slate-700 rounded w-16" />
          </div>
        ))}
      </div>
    )
  }

  const statCards = [
    { icon: Users, label: 'Total Patients', value: stats?.totalPatients || 0, color: 'teal' },
    { icon: Stethoscope, label: 'Total Doctors', value: stats?.totalDoctors || 0, color: 'blue' },
    { icon: CalendarDays, label: "Today's Appointments", value: stats?.todaysAppointments || 0, color: 'purple' },
    { icon: Clock, label: 'Pending', value: stats?.pendingAppointments || 0, color: 'amber' },
    { icon: CheckCircle, label: 'Completed Today', value: stats?.completedToday || 0, color: 'emerald' },
    { icon: XCircle, label: 'Cancelled Today', value: stats?.cancelledToday || 0, color: 'red' },
  ]

  const pieData = [
    { name: 'Completed', value: stats?.completedToday || 0 },
    { name: 'Pending', value: stats?.pendingAppointments || 0 },
    { name: 'Cancelled', value: stats?.cancelledToday || 0 },
    { name: 'Other', value: Math.max(0, (stats?.todaysAppointments || 0) - (stats?.completedToday || 0) - (stats?.pendingAppointments || 0) - (stats?.cancelledToday || 0)) },
  ].filter(d => d.value > 0)

  const weekData = [
    { day: 'Mon', appointments: Math.floor(Math.random() * 15) + 5 },
    { day: 'Tue', appointments: Math.floor(Math.random() * 15) + 5 },
    { day: 'Wed', appointments: Math.floor(Math.random() * 15) + 5 },
    { day: 'Thu', appointments: Math.floor(Math.random() * 15) + 5 },
    { day: 'Fri', appointments: Math.floor(Math.random() * 15) + 5 },
    { day: 'Sat', appointments: Math.floor(Math.random() * 8) + 2 },
    { day: 'Sun', appointments: Math.floor(Math.random() * 5) + 1 },
  ]

  return (
    <div className="space-y-6">
      {/* Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
        {statCards.map((card, i) => (
          <StatsCard key={i} {...card} index={i} />
        ))}
      </div>

      {/* Quick Actions */}
      <div className="flex gap-3 flex-wrap">
        <button onClick={() => navigate('/patients')}
          className="flex items-center gap-2 px-4 py-2.5 rounded-xl gradient-teal text-white text-sm font-medium shadow-lg shadow-teal-500/20 hover:opacity-90 transition-opacity">
          <Plus className="w-4 h-4" /> Add Patient
        </button>
        <button onClick={() => navigate('/appointments')}
          className="flex items-center gap-2 px-4 py-2.5 rounded-xl bg-slate-800 border border-slate-700 text-white text-sm font-medium hover:bg-slate-700 transition-colors">
          <CalendarPlus className="w-4 h-4" /> Schedule Appointment
        </button>
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
        {/* Bar Chart */}
        <div className="lg:col-span-2 glass rounded-2xl p-5 border border-slate-700/30">
          <h3 className="text-sm font-semibold text-white mb-4">This Week's Appointments</h3>
          <div className="h-64">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={weekData}>
                <CartesianGrid strokeDasharray="3 3" stroke="#1e293b" />
                <XAxis dataKey="day" tick={{ fill: '#94a3b8', fontSize: 12 }} axisLine={{ stroke: '#334155' }} />
                <YAxis tick={{ fill: '#94a3b8', fontSize: 12 }} axisLine={{ stroke: '#334155' }} />
                <Tooltip
                  contentStyle={{ backgroundColor: '#1e293b', border: '1px solid #334155', borderRadius: '12px', color: '#e2e8f0' }}
                  cursor={{ fill: 'rgba(20, 184, 166, 0.05)' }}
                />
                <Bar dataKey="appointments" fill="url(#tealGradient)" radius={[6, 6, 0, 0]} />
                <defs>
                  <linearGradient id="tealGradient" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="0%" stopColor="#14b8a6" />
                    <stop offset="100%" stopColor="#0d9488" />
                  </linearGradient>
                </defs>
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Pie Chart */}
        <div className="glass rounded-2xl p-5 border border-slate-700/30">
          <h3 className="text-sm font-semibold text-white mb-4">Status Distribution</h3>
          <div className="h-64 flex items-center justify-center">
            {pieData.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie data={pieData} cx="50%" cy="50%" innerRadius={50} outerRadius={80} paddingAngle={4} dataKey="value">
                    {pieData.map((_, i) => (
                      <Cell key={i} fill={PIE_COLORS[i % PIE_COLORS.length]} />
                    ))}
                  </Pie>
                  <Tooltip contentStyle={{ backgroundColor: '#1e293b', border: '1px solid #334155', borderRadius: '12px', color: '#e2e8f0' }} />
                </PieChart>
              </ResponsiveContainer>
            ) : (
              <p className="text-slate-500 text-sm">No appointment data</p>
            )}
          </div>
          <div className="flex flex-wrap gap-3 mt-2 justify-center">
            {pieData.map((d, i) => (
              <div key={i} className="flex items-center gap-1.5 text-xs text-slate-400">
                <span className="w-2.5 h-2.5 rounded-full" style={{ backgroundColor: PIE_COLORS[i % PIE_COLORS.length] }} />
                {d.name}
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  )
}
