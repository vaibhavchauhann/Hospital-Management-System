export default function StatusBadge({ status }) {
  const styles = {
    Scheduled:  'bg-blue-500/15 text-blue-400 border-blue-500/25',
    Completed:  'bg-emerald-500/15 text-emerald-400 border-emerald-500/25',
    Cancelled:  'bg-red-500/15 text-red-400 border-red-500/25',
    InProgress: 'bg-amber-500/15 text-amber-400 border-amber-500/25',
    NoShow:     'bg-slate-600/30 text-slate-400 border-slate-600/40',
  }

  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium border ${styles[status] || styles.Scheduled}`}>
      <span className="w-1.5 h-1.5 rounded-full bg-current mr-1.5 opacity-80" />
      {status}
    </span>
  )
}
