import { useState, useEffect, useCallback } from 'react'
import { CalendarPlus } from 'lucide-react'
import client from '../api/client'
import DataTable from '../components/DataTable'
import StatusBadge from '../components/StatusBadge'
import Pagination from '../components/Pagination'
import Modal from '../components/Modal'

export default function AppointmentsPage() {
  const [appointments, setAppointments] = useState([])
  const [page, setPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [loading, setLoading] = useState(true)
  const [showCreate, setShowCreate] = useState(false)
  const [showCancel, setShowCancel] = useState(null)
  const [cancelReason, setCancelReason] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')

  const [form, setForm] = useState({
    patientId: '', doctorId: '', appointmentDate: '', startTime: '', endTime: '', reason: '', notes: '',
  })

  const fetchAppointments = useCallback(async () => {
    setLoading(true)
    try {
      const res = await client.get('/appointments', { params: { page, pageSize: 10 } })
      const data = res.data.data || res.data
      setAppointments(data.items || [])
      setTotalPages(Math.ceil((data.totalCount || 0) / (data.pageSize || 10)))
    } catch (err) {
      console.error('Failed to fetch appointments:', err)
      setAppointments([])
    } finally {
      setLoading(false)
    }
  }, [page])

  useEffect(() => { fetchAppointments() }, [fetchAppointments])

  const handleCreate = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      await client.post('/appointments', form)
      setShowCreate(false)
      setForm({ patientId: '', doctorId: '', appointmentDate: '', startTime: '', endTime: '', reason: '', notes: '' })
      fetchAppointments()
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to create appointment')
    } finally {
      setSaving(false)
    }
  }

  const handleCancel = async () => {
    if (!cancelReason.trim()) return
    setSaving(true)
    try {
      await client.patch(`/appointments/${showCancel}/cancel`, { reason: cancelReason })
      setShowCancel(null)
      setCancelReason('')
      fetchAppointments()
    } catch (err) {
      alert(err.response?.data?.message || 'Failed to cancel')
    } finally {
      setSaving(false)
    }
  }

  const update = (field) => (e) => setForm({ ...form, [field]: e.target.value })
  const inputClass = "w-full px-3 py-2.5 bg-slate-800/60 border border-slate-700/50 rounded-xl text-sm text-white placeholder:text-slate-500 focus:border-teal-500/50 transition-colors"

  const columns = [
    {
      header: 'Patient',
      render: (r) => (
        <div>
          <p className="font-medium text-white">{r.patientName || 'Patient'}</p>
          <p className="text-xs text-slate-500">{r.patientEmail || ''}</p>
        </div>
      ),
    },
    {
      header: 'Doctor',
      render: (r) => (
        <div>
          <p className="text-slate-200">Dr. {r.doctorName || 'Doctor'}</p>
          <p className="text-xs text-teal-400">{r.specialization || ''}</p>
        </div>
      ),
    },
    {
      header: 'Date & Time',
      render: (r) => (
        <div>
          <p className="text-slate-200">{r.appointmentDate?.split('T')[0]}</p>
          <p className="text-xs text-slate-500">{r.startTime?.slice(0,5)} – {r.endTime?.slice(0,5)}</p>
        </div>
      ),
    },
    {
      header: 'Status',
      render: (r) => <StatusBadge status={r.status} />,
    },
    { header: 'Reason', render: (r) => <span className="text-slate-400 text-xs">{r.reason || '—'}</span> },
    {
      header: 'Actions',
      render: (r) => (
        <div>
          {(r.status === 'Scheduled') && (
            <button onClick={(e) => { e.stopPropagation(); setShowCancel(r.id) }}
              className="px-3 py-1 rounded-lg text-xs text-red-400 bg-red-500/10 hover:bg-red-500/20 border border-red-500/20 transition-colors">
              Cancel
            </button>
          )}
        </div>
      ),
    },
  ]

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-end">
        <button onClick={() => { setError(''); setShowCreate(true) }}
          className="flex items-center gap-2 px-4 py-2.5 rounded-xl gradient-teal text-white text-sm font-medium shadow-lg shadow-teal-500/20 hover:opacity-90 transition-opacity">
          <CalendarPlus className="w-4 h-4" /> New Appointment
        </button>
      </div>

      {/* Table */}
      <div className="glass rounded-2xl border border-slate-700/30 overflow-hidden">
        <DataTable columns={columns} data={appointments} loading={loading} emptyMessage="No appointments found" />
      </div>

      <div className="flex justify-center">
        <Pagination page={page} totalPages={totalPages} onPageChange={setPage} />
      </div>

      {/* Create Modal */}
      <Modal isOpen={showCreate} onClose={() => setShowCreate(false)} title="Schedule Appointment" size="md">
        {error && <div className="mb-4 p-3 rounded-xl bg-red-500/10 border border-red-500/20 text-sm text-red-400">{error}</div>}
        <form onSubmit={handleCreate} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-slate-400 mb-1">Patient ID *</label>
            <input required value={form.patientId} onChange={update('patientId')} placeholder="Enter Patient GUID" className={inputClass} />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-400 mb-1">Doctor ID *</label>
            <input required value={form.doctorId} onChange={update('doctorId')} placeholder="Enter Doctor GUID" className={inputClass} />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-400 mb-1">Date *</label>
            <input type="date" required value={form.appointmentDate} onChange={update('appointmentDate')} className={inputClass} />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Start Time *</label>
              <input type="time" required value={form.startTime} onChange={update('startTime')} className={inputClass} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">End Time *</label>
              <input type="time" required value={form.endTime} onChange={update('endTime')} className={inputClass} />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-400 mb-1">Reason</label>
            <textarea value={form.reason} onChange={update('reason')} rows={2} placeholder="Reason for visit..." className={inputClass} />
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowCreate(false)}
              className="px-4 py-2.5 rounded-xl bg-slate-800 text-sm text-slate-300 hover:bg-slate-700 transition-colors">Cancel</button>
            <button type="submit" disabled={saving}
              className="px-6 py-2.5 rounded-xl gradient-teal text-white text-sm font-medium shadow-lg shadow-teal-500/20 hover:opacity-90 disabled:opacity-50 transition-all flex items-center gap-2">
              {saving && <div className="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin" />}
              Schedule
            </button>
          </div>
        </form>
      </Modal>

      {/* Cancel Modal */}
      <Modal isOpen={!!showCancel} onClose={() => { setShowCancel(null); setCancelReason('') }} title="Cancel Appointment">
        <div className="space-y-4">
          <p className="text-sm text-slate-300">Please provide a reason for cancelling this appointment.</p>
          <textarea
            value={cancelReason}
            onChange={(e) => setCancelReason(e.target.value)}
            rows={3}
            placeholder="Reason for cancellation..."
            className={inputClass}
          />
          <div className="flex justify-end gap-3">
            <button onClick={() => { setShowCancel(null); setCancelReason('') }}
              className="px-4 py-2.5 rounded-xl bg-slate-800 text-sm text-slate-300 hover:bg-slate-700 transition-colors">Back</button>
            <button onClick={handleCancel} disabled={saving || !cancelReason.trim()}
              className="px-6 py-2.5 rounded-xl bg-red-500 text-white text-sm font-medium hover:bg-red-600 disabled:opacity-50 transition-all flex items-center gap-2">
              {saving && <div className="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin" />}
              Cancel Appointment
            </button>
          </div>
        </div>
      </Modal>
    </div>
  )
}
