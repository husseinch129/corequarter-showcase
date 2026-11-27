import { buttonClass, cardClass } from './PortalUi'

type Props = {
  price: number
  includes?: string | null
  hours: string
  onDirections?: () => void
  mapUrl: string
} & ({ preview: true } | { preview?: false; phone?: string })

export function GymMembershipSummary(props: Props) {
  const price = new Intl.NumberFormat('en', { style: 'currency', currency: 'USD' }).format(props.price)
  return <section aria-label="Monthly membership" className={`${cardClass} grid gap-5 md:grid-cols-[3fr_2fr]`}>
    <div className="min-w-0 space-y-2">
      <h2 className="text-2xl font-semibold">{price} <span className="text-sm font-normal">USD / month</span></h2>
      <h3 className="font-semibold">What’s included?</h3>
      <p className="whitespace-pre-line break-words">{props.includes || 'The gym hasn’t listed what this price covers yet. Ask before joining.'}</p>
    </div>
    <div className="min-w-0 space-y-3 border-t border-forest/15 pt-4 md:border-t-0 md:border-l md:pt-0 md:pl-5">
      <p><strong>Opening hours:</strong> {props.hours}</p>
      <div className="grid">
        <a className={`${buttonClass} text-center`} onClick={props.onDirections} href={props.mapUrl} target="_blank" rel="noopener noreferrer">{props.preview ? 'View neighborhood on Google Maps ↗' : 'Directions ↗'}</a>
      </div>
      <p className="text-sm text-forest/75">{props.preview ? 'Fictional gym. The map shows the neighborhood, not a gym entrance.' : 'Manage inquiries and trial requests here on CoreQuarter.'}</p>
    </div>
  </section>
}
