import { expect, test } from 'vitest'
import { isTrustedGoogleMapsUrl } from '../../frontend/lib/googleMapsUrl'

test('allows an empty optional link', () => {
  expect(isTrustedGoogleMapsUrl('')).toBe(true)
})

test.each([
  'https://maps.google.com/',
  'https://maps.google.co.uk/',
  'https://www.google.com/maps/place/Example',
  'https://maps.app.goo.gl/example',
  'https://goo.gl/maps/example',
])('accepts a supported map URL: %s', (url) => {
  expect(isTrustedGoogleMapsUrl(url)).toBe(true)
})

test.each([
  'https://maps.google.com.attacker.example/',
  'https://maps.google.com:8443/',
  'http://maps.google.com/',
  'https://www.google.com/search',
  'https://maps.app.goo.gl/',
  'not a url',
])('rejects an unsupported map URL: %s', (url) => {
  expect(isTrustedGoogleMapsUrl(url)).toBe(false)
})

test('rejects a map link that contains user information', () => {
  const link = new URL('https://maps.google.com/')
  link.username = 'sample'
  expect(isTrustedGoogleMapsUrl(link.href)).toBe(false)
})
