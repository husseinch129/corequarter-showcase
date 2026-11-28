# Proposed map-link hostname allowlist

The current TypeScript and C# validators require HTTPS and reject user information and non-default ports. They check paths on a few named hosts. For regional `maps.google.*` URLs they accept suffixes with a particular letter pattern. Passing that pattern only establishes that the hostname has the expected shape. Both validators currently run without a network request.

## Proposed change

Compare the parsed, normalized hostname against an explicit list. Start with the named hosts and regional forms used by the existing rules and tests:

| Hostname | Accepted path |
| --- | --- |
| `google.com`, `www.google.com`, `goo.gl` | `/maps` or a path beginning with `/maps/` |
| `maps.app.goo.gl` | A non-root path |
| `maps.google.com`, `maps.google.co.uk`, `maps.google.com.lb` | Any path, as in the current regional rule |

Keep the existing scheme, port, user-information, and optional-field checks, along with the backend length limit. Apply the same exact-host policy in both languages. An allowed short link identifies its initial host only. The validators do not follow redirects.

Before adopting this list, check the distinct hostnames already used by listings. Review any additional regional hosts individually and add tests in both suites for approved hosts, unlisted regional names, and lookalike domains. A stricter list can reject previously accepted directions when a listing is edited. This proposal makes no change to the running validators.
