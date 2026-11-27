import { render, screen, within } from '@testing-library/react'
import { expect, test } from 'vitest'
import { GymMembershipSummary } from '../../frontend/components/GymMembershipSummary'

test('real membership summary groups price, coverage, hours and a directions link', () => {
  const pin = 'https://maps.app.goo.gl/ExamplePin'
  render(<GymMembershipSummary price={35} includes="Weights included; coaching extra." hours="Mon–Sat 7–9" mapUrl={pin} />)
  const panel = within(screen.getByRole('region', { name: 'Monthly membership' }))
  expect(panel.getByText('$35.00')).toBeTruthy()
  expect(panel.getByText('Weights included; coaching extra.')).toBeTruthy()
  expect(panel.getByText(/Mon–Sat/)).toBeTruthy()
  expect(panel.queryByRole('link',{name:'Call gym'})).toBeNull()
  expect(panel.getByRole('link',{name:/Directions/}).getAttribute('href')).toBe(pin)
})
test('older listings make no promise about what is included', () => {
  render(<GymMembershipSummary price={40} hours="Weekdays" mapUrl="https://www.google.com/maps/" />)
  expect(screen.getByText(/hasn’t listed what this price covers/)).toBeTruthy()
})
