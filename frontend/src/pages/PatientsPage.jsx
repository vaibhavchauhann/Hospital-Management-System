import { useState, useEffect, useCallback } from 'react'
import { Plus, Eye, Pencil, Trash2 } from 'lucide-react'
import client from '../api/client'
import DataTable from '../components/DataTable'
import SearchInput from '../components/SearchInput'
import Pagination from '../components/Pagination'
import Modal from '../components/Modal'

const genderLabels = { 0: 'Male', 1: 'Female', 2: 'Other', Male: 'Male', Female: 'Female', Other: 'Other' }
const bloodTypeLabels = {
  0: 'A+', 1: 'A−', 2: 'B+', 3: 'B−', 4: 'AB+', 5: 'AB−', 6: 'O+', 7: 'O−', 8: 'Unknown',
  APositive: 'A+', ANegative: 'A−', BPositive: 'B+', BNegative: 'B−',
  ABPositive: 'AB+', ABNegative: 'AB−', OPositive: 'O+', ONegative: 'O−', Unknown: 'Unknown',
}

const emptyForm = {
  firstName: '', lastName: '', dateOfBirth: '', gender: 0, bloodType: 8,
  phone: '', email: '', address: '',
  emergencyContactName: '', emergencyContactPhone: '',
  insuranceNumber: '', insuranceProvider: '',
  allergies: '', medicalNotes: '',
}

export default function PatientsPage() {
  const [patients, setPatients] = useState([])
  const [page, setPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)
  const [showModal, setShowModal] = useState(false)
  const [showDetail, setShowDetail] = useState(null)
  const [editId, setEditId] = useState(null)
  const [form, setForm] = useState(emptyForm)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')

  const fetchPatients = useCallback(async () => {
    setLoading(true)
    try {
      const res = await client.get('/patients', { params: { page, pageSize: 10, search: search || undefined } })
      const data = res.data.data || res.data
      setPatients(data.items || [])
      setTotalPages(Math.ceil((data.totalCount || 0) / (data.pageSize || 10)))
    } catch (err) {
      console.error('Failed to fetch patients:', err)
      setPatients([])
    } finally {
      setLoading(false)
    }
  }, [page, search])

  useEffect(() => { fetchPatients() }, [fetchPatients])

  useEffect(() => { setPage(1) }, [search])

  const openCreate = () => {
    setEditId(null)
    setForm(emptyForm)
    setError('')
    setShowModal(true)
  }

  const openEdit = (patient) => {
    setEditId(patient.id)
    setForm({
      firstName: patient.firstName || '',
      lastName: patient.lastName || '',
      dateOfBirth: patient.dateOfBirth?.split('T')[0] || '',
      gender: patient.gender ?? 0,
      bloodType: patient.bloodType ?? 8,
      phone: patient.phone || '',
      email: patient.email || '',
      address: patient.address || '',
      emergencyContactName: patient.emergencyContactName || '',
      emergencyContactPhone: patient.emergencyContactPhone || '',
      insuranceNumber: patient.insuranceNumber || '',
      insuranceProvider: patient.insuranceProvider || '',
      allergies: patient.allergies || '',
      medicalNotes: patient.medicalNotes || '',
    })
    setError('')
    setShowModal(true)
  }

  const handleSave = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      if (editId) {
        await client.put(`/patients/${editId}`, form)
      } else {
        await client.post('/patients', form)
      }
      setShowModal(false)
      fetchPatients()
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to save patient')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure you want to delete this patient?')) return
    try {
      await client.delete(`/patients/${id}`)
      fetchPatients()
    } catch (err) {
      alert(err.response?.data?.message || 'Failed to delete')
    }
  }

  const update = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  const columns = [
    {
      header: 'Patient',
      render: (r) => (
        <div className="flex items-center gap-3">
          <div className="w-9 h-9 rounded-full bg-teal-500/10 flex items-center justify-center shrink-0">
            <span className="text-sm font-semibold text-teal-400">{r.firstName?.[0]}{r.lastName?.[0]}</span>
          </div>
          <div>
            <p className="font-medium text-white">{r.fullName || `${r.firstName} ${r.lastName}`}</p>
            <p className="text-xs text-slate-500">{r.email}</p>
          </div>
        </div>
      ),
    },
    {
      header: 'Gender',
      render: (r) => <span className="text-slate-300">{genderLabels[r.gender] || r.gender}</span>,
    },
    {
      header: 'Blood Type',
      render: (r) => (
        <span className="px-2 py-0.5 rounded-md bg-red-500/10 text-red-400 text-xs font-medium border border-red-500/20">
          {bloodTypeLabels[r.bloodType] || r.bloodType}
        </span>
      ),
    },
    { header: 'Phone', accessor: 'phone' },
    {
      header: 'Actions',
      render: (r) => (
        <div className="flex items-center gap-1">
          <button onClick={(e) => { e.stopPropagation(); setShowDetail(r) }}
            className="p-1.5 rounded-lg text-slate-400 hover:text-teal-400 hover:bg-teal-500/10 transition-colors">
            <Eye className="w-4 h-4" />
          </button>
          <button onClick={(e) => { e.stopPropagation(); openEdit(r) }}
            className="p-1.5 rounded-lg text-slate-400 hover:text-blue-400 hover:bg-blue-500/10 transition-colors">
            <Pencil className="w-4 h-4" />
          </button>
          <button onClick={(e) => { e.stopPropagation(); handleDelete(r.id) }}
            className="p-1.5 rounded-lg text-slate-400 hover:text-red-400 hover:bg-red-500/10 transition-colors">
            <Trash2 className="w-4 h-4" />
          </button>
        </div>
      ),
    },
  ]

  const inputClass = "w-full px-3 py-2.5 bg-slate-800/60 border border-slate-700/50 rounded-xl text-sm text-white placeholder:text-slate-500 focus:border-teal-500/50 transition-colors"

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="w-full sm:w-72">
          <SearchInput value={search} onChange={setSearch} placeholder="Search patients..." />
        </div>
        <button onClick={openCreate}
          className="flex items-center gap-2 px-4 py-2.5 rounded-xl gradient-teal text-white text-sm font-medium shadow-lg shadow-teal-500/20 hover:opacity-90 transition-opacity shrink-0">
          <Plus className="w-4 h-4" /> Add Patient
        </button>
      </div>

      {/* Table */}
      <div className="glass rounded-2xl border border-slate-700/30 overflow-hidden">
        <DataTable columns={columns} data={patients} loading={loading} emptyMessage="No patients found" />
      </div>

      {/* Pagination */}
      <div className="flex justify-center">
        <Pagination page={page} totalPages={totalPages} onPageChange={setPage} />
      </div>

      {/* Create/Edit Modal */}
      <Modal isOpen={showModal} onClose={() => setShowModal(false)} title={editId ? 'Edit Patient' : 'New Patient'} size="lg">
        {error && (
          <div className="mb-4 p-3 rounded-xl bg-red-500/10 border border-red-500/20 text-sm text-red-400">{error}</div>
        )}
        <form onSubmit={handleSave} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">First Name *</label>
              <input required value={form.firstName} onChange={update('firstName')} placeholder="John" className={inputClass} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Last Name *</label>
              <input required value={form.lastName} onChange={update('lastName')} placeholder="Doe" className={inputClass} />
            </div>
          </div>
          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Date of Birth *</label>
              <input type="date" required value={form.dateOfBirth} onChange={update('dateOfBirth')} className={inputClass} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Gender *</label>
              <select value={form.gender} onChange={update('gender')} className={inputClass}>
                <option value={0}>Male</option>
                <option value={1}>Female</option>
                <option value={2}>Other</option>
              </select>
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Blood Type</label>
              <select value={form.bloodType} onChange={update('bloodType')} className={inputClass}>
                <option value={8}>Unknown</option>
                <option value={0}>A+</option><option value={1}>A−</option>
                <option value={2}>B+</option><option value={3}>B−</option>
                <option value={4}>AB+</option><option value={5}>AB−</option>
                <option value={6}>O+</option><option value={7}>O−</option>
              </select>
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Phone *</label>
              <input required value={form.phone} onChange={update('phone')} placeholder="+1234567890" className={inputClass} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Email *</label>
              <input type="email" required value={form.email} onChange={update('email')} placeholder="john@email.com" className={inputClass} />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-400 mb-1">Address *</label>
            <input required value={form.address} onChange={update('address')} placeholder="123 Main St" className={inputClass} />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Emergency Contact</label>
              <input value={form.emergencyContactName} onChange={update('emergencyContactName')} placeholder="Name" className={inputClass} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Emergency Phone</label>
              <input value={form.emergencyContactPhone} onChange={update('emergencyContactPhone')} placeholder="Phone" className={inputClass} />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Insurance Provider</label>
              <input value={form.insuranceProvider} onChange={update('insuranceProvider')} placeholder="Provider" className={inputClass} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-400 mb-1">Insurance #</label>
              <input value={form.insuranceNumber} onChange={update('insuranceNumber')} placeholder="Number" className={inputClass} />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-400 mb-1">Allergies</label>
            <textarea value={form.allergies} onChange={update('allergies')} rows={2} placeholder="Known allergies..." className={inputClass} />
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)}
              className="px-4 py-2.5 rounded-xl bg-slate-800 text-sm text-slate-300 hover:bg-slate-700 transition-colors">Cancel</button>
            <button type="submit" disabled={saving}
              className="px-6 py-2.5 rounded-xl gradient-teal text-white text-sm font-medium shadow-lg shadow-teal-500/20 hover:opacity-90 disabled:opacity-50 transition-all flex items-center gap-2">
              {saving && <div className="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin" />}
              {editId ? 'Update' : 'Create'} Patient
            </button>
          </div>
        </form>
      </Modal>

      {/* Detail Modal */}
      <Modal isOpen={!!showDetail} onClose={() => setShowDetail(null)} title="Patient Details" size="lg">
        {showDetail && (
          <div className="space-y-4">
            <div className="flex items-center gap-4">
              <div className="w-16 h-16 rounded-2xl bg-teal-500/10 flex items-center justify-center">
                <span className="text-2xl font-bold text-teal-400">{showDetail.firstName?.[0]}{showDetail.lastName?.[0]}</span>
              </div>
              <div>
                <h3 className="text-lg font-semibold text-white">{showDetail.fullName || `${showDetail.firstName} ${showDetail.lastName}`}</h3>
                <p className="text-sm text-slate-400">{showDetail.email} • {showDetail.phone}</p>
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4 pt-2">
              <InfoItem label="Gender" value={genderLabels[showDetail.gender] || showDetail.gender} />
              <InfoItem label="Blood Type" value={bloodTypeLabels[showDetail.bloodType] || showDetail.bloodType} />
              <InfoItem label="Date of Birth" value={showDetail.dateOfBirth?.split('T')[0]} />
              <InfoItem label="Address" value={showDetail.address} />
              <InfoItem label="Insurance" value={showDetail.insuranceProvider ? `${showDetail.insuranceProvider} (#${showDetail.insuranceNumber})` : '—'} />
              <InfoItem label="Emergency Contact" value={showDetail.emergencyContactName ? `${showDetail.emergencyContactName} (${showDetail.emergencyContactPhone})` : '—'} />
              <InfoItem label="Allergies" value={showDetail.allergies || 'None'} />
              <InfoItem label="Notes" value={showDetail.medicalNotes || '—'} />
            </div>
          </div>
        )}
      </Modal>
    </div>
  )
}

function InfoItem({ label, value }) {
  return (
    <div>
      <p className="text-xs text-slate-500 mb-0.5">{label}</p>
      <p className="text-sm text-slate-200">{value || '—'}</p>
    </div>
  )
}
