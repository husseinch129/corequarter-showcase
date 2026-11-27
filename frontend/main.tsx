import { useState } from 'react'
import { createRoot } from 'react-dom/client'
import { GymMembershipSummary } from './components/GymMembershipSummary'
import { isTrustedGoogleMapsUrl } from './lib/googleMapsUrl'
import './demo.css'

function MembershipPreview() {
  const [draft, setDraft] = useState('https://www.google.com/maps/')
  const [url, setUrl] = useState(draft)
  const [message, setMessage] = useState('')
  return <main>
    <header><p>CoreQuarter · Engineering showcase</p><h1>Gym membership preview</h1>
      <p>Try the directions field used in a gym listing. The membership below uses fictional details.</p></header>
    <form onSubmit={event => {
      event.preventDefault()
      const next = draft.trim()
      if (!next || !isTrustedGoogleMapsUrl(next)) {
        setMessage('Enter an HTTPS Google Maps link to preview directions.')
        return
      }
      setUrl(next)
      setMessage('Directions link updated.')
    }}>
      <label htmlFor="map">Google Maps link</label>
      <input id="map" value={draft} onChange={event => setDraft(event.target.value)} />
      <button>Update preview</button><output aria-live="polite">{message}</output>
    </form>
    <GymMembershipSummary preview price={35} includes="Training floor and group classes."
      hours="Weekdays, 07:00–20:00" mapUrl={url} />
  </main>
}

createRoot(document.getElementById('root')!).render(<MembershipPreview />)
