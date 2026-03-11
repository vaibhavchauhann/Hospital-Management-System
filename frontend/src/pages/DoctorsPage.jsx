import { useState, useEffect, useCallback } from 'react'
import { Stethoscope, MapPin, Clock, Phone, Mail } from 'lucide-react'
import client from '../api/client'
import SearchInput from '../components/SearchInput'
import Pagination from '../components/Pagination'
import LoadingSpinner from '../components/LoadingSpinner'

export default function DoctorsPage() {
  const [doctors, setDoctors] = useState([])
  const [page, setPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)

  const fetchDoctors = useCallback(async () => {
    setLoading(true)
    try {
      const res = await client.get('/doctors', {
        params: { page, pageSize: 12, specialization: search || undefined },
      })
      const data = res.data.data || res.data
      setDoctors(data.items || [])
      setTotalPages(Math.ceil((data.totalCount || 0) / (data.pageSize || 12)))
    } catch (err) {
      console.error('Failed to fetch doctors:', err)
      setDoctors([])
    } finally {
      setLoading(false)
    }
  }, [page, search])

  useEffect(() => { fetchDoctors() }, [fetchDoctors])
  useEffect(() => { setPage(1) }, [search])

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="w-full sm:w-72">
          <SearchInput value={search} onChange={setSearch} placeholder="Filter by specialization..." />
        </div>
        <p className="text-sm text-slate-400">
          {doctors.length > 0 && `Showing ${doctors.length} doctors`}
        </p>
      </div>

      {/* Doctor Grid */}
      {loading ? (
        <LoadingSpinner />
      ) : doctors.length === 0 ? (
        <div className="text-center py-16">
          <div className="w-16 h-16 mx-auto mb-4 rounded-full bg-slate-800 flex items-center justify-center">
            <Stethoscope className="w-8 h-8 text-slate-600" />
          </div>
          <p className="text-slate-400 text-sm">No doctors found</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          {doctors.map((doc, i) => (
            <div
              key={doc.id}
              className="glass rounded-2xl p-5 border border-slate-700/30 hover:border-teal-500/30 hover:scale-[1.01] transition-all duration-300 animate-fade-in opacity-0"
              style={{ animationDelay: `${i * 60}ms`, animationFillMode: 'forwards' }}
            >
              <div className="flex items-start gap-4">
                {/* Avatar */}
                <div className="w-14 h-14 rounded-2xl bg-blue-500/10 flex items-center justify-center shrink-0">
                  <span className="text-lg font-bold text-blue-400">{doc.firstName?.[0]}{doc.lastName?.[0]}</span>
                </div>

                <div className="flex-1 min-w-0">
                  <div className="flex items-start justify-between">
                    <div>
                      <h3 className="text-sm font-semibold text-white">
                        Dr. {doc.fullName || `${doc.firstName} ${doc.lastName}`}
                      </h3>
                      <p className="text-xs text-teal-400 font-medium">{doc.specialization}</p>
                    </div>
                    <span className={`w-2.5 h-2.5 rounded-full mt-1 shrink-0 ${doc.isAvailable ? 'bg-emerald-400 animate-pulse-glow' : 'bg-slate-600'}`}
                      title={doc.isAvailable ? 'Available' : 'Unavailable'} />
                  </div>
                </div>
              </div>

              <div className="mt-4 space-y-2 text-xs text-slate-400">
                <div className="flex items-center gap-2">
                  <Stethoscope className="w-3.5 h-3.5 text-slate-500" />
                  <span>{doc.yearsOfExperience} years experience</span>
                </div>
                <div className="flex items-center gap-2">
                  <Clock className="w-3.5 h-3.5 text-slate-500" />
                  <span>{doc.workStartTime?.slice(0,5) || '09:00'} – {doc.workEndTime?.slice(0,5) || '17:00'}</span>
                </div>
                {doc.phone && (
                  <div className="flex items-center gap-2">
                    <Phone className="w-3.5 h-3.5 text-slate-500" />
                    <span>{doc.phone}</span>
                  </div>
                )}
                {doc.email && (
                  <div className="flex items-center gap-2">
                    <Mail className="w-3.5 h-3.5 text-slate-500" />
                    <span className="truncate">{doc.email}</span>
                  </div>
                )}
              </div>

              <div className="mt-4 pt-3 border-t border-slate-700/50 flex items-center justify-between">
                <span className="text-xs text-slate-500">{doc.department?.name || 'Department'}</span>
                <span className="text-sm font-semibold text-teal-400">
                  ${doc.consultationFee?.toFixed(0) || '0'}
                  <span className="text-[10px] text-slate-500 font-normal ml-0.5">/ visit</span>
                </span>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Pagination */}
      <div className="flex justify-center">
        <Pagination page={page} totalPages={totalPages} onPageChange={setPage} />
      </div>
    </div>
  )
}
