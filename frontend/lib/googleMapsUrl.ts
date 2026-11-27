export function isTrustedGoogleMapsUrl(value: string): boolean {
  if (!value.trim()) return true
  try {
    const url = new URL(value)
    const host = url.hostname.toLowerCase()
    const path = url.pathname.toLowerCase()
    if (url.protocol !== 'https:' || url.username || url.password || (url.port && url.port !== '443')) return false
    if (host === 'maps.app.goo.gl') return path.length > 1
    if (host === 'goo.gl' || host === 'google.com' || host === 'www.google.com') {
      return path === '/maps' || path.startsWith('/maps/')
    }
    return /^maps\.google\.(?:[a-z]{2,3}|(?:com|co)\.[a-z]{2})$/.test(host)
  } catch {
    return false
  }
}
