import { Link } from 'react-router-dom'
import { Home } from 'lucide-react'

export default function NotFoundPage() {
  return (
    <div className="min-h-screen bg-slate-950 flex items-center justify-center p-4">
      <div className="text-center animate-fade-in">
        <h1 className="text-8xl font-bold text-teal-500 mb-4">404</h1>
        <p className="text-xl text-white mb-2">Page Not Found</p>
        <p className="text-sm text-slate-400 mb-8">The page you're looking for doesn't exist or has been moved.</p>
        <Link to="/"
          className="inline-flex items-center gap-2 px-6 py-2.5 rounded-xl gradient-teal text-white text-sm font-medium shadow-lg shadow-teal-500/20 hover:opacity-90 transition-opacity">
          <Home className="w-4 h-4" /> Go to Dashboard
        </Link>
      </div>
    </div>
  )
}
