# 04 - UI & UX Specification (Blazor WASM)

## 0. Visual Design System — Editorial Ink & Component Library

The client uses **MudBlazor** styled with the **Editorial Ink** design system: a calm, print-inspired reading aesthetic built on warm paper tones, crisp `1px` hairline rules, system serif headings, and terracotta accents. MudBlazor provides interactive primitives (`MudLayout`, `MudAppBar`, `MudCard`, `MudButton`/`MudIconButton`, `MudTextField`/`MudSelect`/`MudNumericField` bound to `EditContext` with `ValidationMessageStore`, `MudDialog`, `MudTable`, `MudChip`, and `ISnackbar`), themed through a custom `MudTheme` and scoped CSS custom properties (`--ei-*`) in `Client.Core/wwwroot/css/app.css`. Bootstrap is not used. All fonts are local system font stacks (**zero CDN assets**), and all icons are inline SVGs (MudBlazor Material icons or crisp inline SVG marks). All views must be responsive across smartphone and desktop displays and fully usable via touch without a mouse or physical keyboard (see §3).

### 0.1 Design Tokens (Light Paper & Warm Dark `.ei-dark`)

CSS custom properties are defined on `:root` for **Light Paper** (default) and overridden when the `.ei-dark` class is applied to the document root (`<html>`) for **Warm Dark**. `MudTheme` (`PaletteLight` / `PaletteDark`) mirrors these exact values so MudBlazor components and custom Editorial Ink classes stay visually unified.

| Token | Light Paper (`:root`) | Warm Dark (`.ei-dark`) | Usage |
|---|---|---|---|
| `--ei-bg` | `#FAF8F4` | `#151311` | Page canvas background |
| `--ei-surface` | `#FFFFFF` | `#1E1B18` | Cards, modals, top nav bar, mobile bottom tab bar |
| `--ei-surface-muted` | `#F3EFE6` | `#1A1714` | Paused feed cards (`.feed-card-paused`), muted containers |
| `--ei-surface-subtle` | `#F7F4ED` | `#25211D` | Subtle panels (e.g. Setup OAuth box), hover states, info alerts |
| `--ei-border` | `#E7E2D8` | `#332E29` | Primary `1px` hairline borders, card edges, dividers, rules |
| `--ei-border-strong` | `#D6CFC2` | `#463F38` | Interactive outlines (outline buttons, inputs, outlined pills) |
| `--ei-ink` | `#1C1917` | `#F5F2EB` | Primary body copy, serif headings, button text |
| `--ei-ink-muted` | `#78716C` | `#A8A29E` | Secondary metadata, masked URLs, inactive nav items, helper text |
| `--ei-accent` | `#C2410C` | `#EA580C` | Terracotta primary buttons, active nav/tabs, links, radios/checkboxes |
| `--ei-accent-hover` | `#9A3412` | `#F97316` | Primary button hover state |
| `--ei-accent-soft` | `#FFF1EB` | `#2E1A12` | Input focus rings, active pagination tint |
| `--ei-accent-fg` | `#FFFFFF` | `#FFFFFF` | Foreground text/icons on `--ei-accent` fills |
| `--ei-sage` | `#15803D` | `#4ADE80` | `Healthy` / `Pushed` / `Connected` status text |
| `--ei-sage-bg` | `#DCFCE7` | `#112A1C` | Sage status pill background |
| `--ei-sage-border` | `#BBF7D0` | `#1C4A30` | Sage status pill border |
| `--ei-ochre` | `#B45309` | `#FBBF24` | `Warning` / `Retrying` text, `.feed-card-paused` left accent border |
| `--ei-ochre-bg` | `#FEF3C7` | `#2E2210` | Ochre status pill & warning alert background |
| `--ei-ochre-border` | `#FDE68A` | `#523B17` | Ochre status pill & warning alert border |
| `--ei-crimson` | `#B91C1C` | `#F87171` | `Error` / `Failed` text, destructive actions, error alerts |
| `--ei-crimson-bg` | `#FEE2E2` | `#321616` | Crimson status pill, danger button & error alert background |
| `--ei-crimson-border` | `#FECACA` | `#5C2424` | Crimson status pill, danger button & error alert border |
| `--ei-slate` | `#475569` | `#CBD5E1` | `Paused` / `Skipped` / `Not connected` neutral pill text |
| `--ei-slate-bg` | `#F1F5F9` | `#262523` | Slate neutral pill background |
| `--ei-slate-border` | `#CBD5E1` | `#3E3A36` | Slate neutral pill border |
| `--ei-scrim` | `rgba(28, 25, 23, 0.45)` | `rgba(0, 0, 0, 0.65)` | Modal dialog backdrop scrim |

### 0.2 Typography, Surfaces, Radii & Reusable Classes

- **Font stacks (zero CDN assets):**
  - `--ei-serif`: `Georgia, "Iowan Old Style", "Palatino Linotype", Palatino, serif` — brand wordmark, page `h1` (`28px` desktop / `24px` mobile, bold), card & section `h2` (`16px–20px`, bold), modal titles, and `.ei-prose h2`.
  - `--ei-sans`: `system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif` — body copy, labels, buttons, navigation, metadata.
  - `--ei-mono`: `ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", monospace` — masked and full feed URLs, OAuth redirect URIs, invite URLs, version badges, and tabular counts.
- **Flat print elevation & hairline borders:** Cards, nav bars, and surfaces use `Elevation="0"` with crisp `1px solid var(--ei-border)` borders instead of heavy drop shadows. Modal dialogs sit above `--ei-scrim` with a `1px solid var(--ei-border)` frame and subtle depth separation.
- **Radii:**
  - Cards & alerts: `10px`
  - Buttons & form inputs: `8px`
  - Status, filter, and category pills: `9999px`
  - Feed Detail `56 × 56 px` icon container: `12px`
- **Interactive & status primitives:**
  - **Primary button (`.ei-btn-primary`):** `--ei-accent` fill, `--ei-accent-fg` text, `8px` radius, transitions to `--ei-accent-hover`.
  - **Outline button (`.ei-btn-outline`):** `--ei-surface` fill, `--ei-ink` text, `1px solid var(--ei-border-strong)`, `8px` radius, hovers to `--ei-surface-subtle`.
  - **Danger button (`.ei-btn-danger`):** `--ei-crimson-bg` fill, `--ei-crimson` text, `1px solid var(--ei-crimson-border)`, `8px` radius.
  - **Status pills (`.ei-pill`):** `9999px` radius, `12px` semi-bold, `1px` tinted border (`ei-pill-sage`, `ei-pill-ochre`, `ei-pill-crimson`, `ei-pill-slate`, `ei-pill-outline`).
  - **Alerts:** `10px` radius, `1px` tinted border (`ei-alert-ochre`, `ei-alert-crimson`, `ei-alert-info`).
  - **Touch target helper (`.ei-touch`):** Enforces `min-height: 44px; min-width: 44px` on mobile/touch interactive controls.
  - **Editorial prose (`.ei-prose`):** Provides comfortable long-form reading typography (`p` at `15px` with `line-height: 1.7` in `--ei-ink`; serif `h2` at `19px` bold with `1.5rem` top margin; `1px` hairline header/footer dividers; `max-width: 42rem` measure) for `/about` and host-supplied informational pages.
  - **Initial WASM boot loader:** The pre-boot `.loading-progress` ring uses Editorial Ink tones (terracotta `#C2410C` progress arc over warm hairline track `#E7E2D8`).
  - **Brand lockup (`Client.Core/Layout/BrandLockup.razor`):** Reusable inline component displaying the terracotta bookmark/RSS SVG icon (`.ei-brand-mark`), `IClientUiExtensions.AppName` (default `"Paperwire"`) in bold serif `.app-bar-title`, and — when non-empty — `IClientUiExtensions.AppSubtitle` (default `"for Instapaper"`) in `.ei-brand-subtitle` (`--ei-sans`, `--ei-ink-muted`, smaller font size, tight line height). Inside `.ei-topbar`, `.ei-brand-subtitle` hides at `<= 420 px` so narrow mobile top bars never crowd the theme toggle or sign-out button. Browser `<title>` in `src/Client/wwwroot/index.html` defaults to `Paperwire`, and route `<PageTitle>` elements use `UiExtensions.AppName`.

### 0.3 Theme Switching (Light Paper / Warm Dark)

- **Default:** Follows the user's OS/browser preference (`prefers-color-scheme: dark`) on first visit when no manual choice is stored.
- **Toggle control:** An explicit icon button (sun/moon inline SVG, `>= 44 × 44 px` touch target, dynamic `aria-label` such as `"Switch to dark theme"` / `"Switch to light theme"`) is placed in the top bar (desktop and mobile) and unobtrusively available on `CenteredLayout` auth pages.
- **Local-only persistence:** The chosen mode (`"light"` or `"dark"`) is persisted client-side in browser `localStorage` (UI preference only — **never** auth tokens or session state) via a small ES module in `Client.Core/wwwroot/js/`. It makes no backend API requests and has no effect on authentication or tenancy.
- **Synchronization:** Switching updates both `MudThemeProvider`'s `IsDarkMode` binding and the `.ei-dark` class on `document.documentElement` simultaneously so MudBlazor components and `--ei-*` custom properties always match.

---

## 1. Route & Navigation Map

| Route | Authorization | Purpose / Description |
|---|---|---|
| `/setup` | Anonymous (Unprovisioned only) | First-run setup wizard: Seeds admin user and (optionally) global Instapaper OAuth Client ID/Secret and Public Base URL. |
| `/login` | Anonymous | Cookie authentication form. |
| `/register` | Anonymous | Invite token acceptance and user account registration. Opened via `/register#token=inv_…` (token in the fragment). |
| `/` | Authorize | High-level feed dashboard showing cards with health status, statistics, and sync schedules. |
| `/settings` | Authorize | Personal settings: Instapaper connection (OAuth connect or pasted token), password change, and link to About. |
| `/about` | Anonymous | Project overview, version, copyright, GitHub source repository link, and GNU AGPL-3.0-or-later license summary. |
| `/admin` | Authorize (Admin only) | Invite generation, user list, and global application configuration (Instapaper Client ID/Secret, Public Base URL). |
| `/feeds/{id}` | Authorize | Feed drill-down: Cardless header, horizontal status filter pills, single-column per-article card list, error messages, and manual sync actions. |
| `/not-found` | Anonymous | Fallback view for unmatched routes. |

---

## 2. Component Design & Interactivity

### First-Run Setup Wizard (`/setup`)
- Implementation: `Pages/Setup.razor` (layout `CenteredLayout`, no navigation chrome; shared with `/login` and `/register`), `Provisioning/SetupModel.cs` (form model and rules), `Provisioning/ProvisioningState.cs` (cached status).
- Visual layout: Centered `.ei-card` (`max-width: 28rem`) on the `--ei-bg` canvas with `<BrandLockup />`, a serif `h1` (`"Welcome to {AppName}"`, defaulting to `"Welcome to Paperwire"`), muted subtitle, serif `"Administrator"` section heading, Editorial Ink inputs (`8px` radius), and a full-width terracotta **Finish setup** submit button (`>= 44px` height).
- Redirects automatically to `/` if instance is already provisioned (`GET /api/bootstrap/status`).
- Form inputs:
  - Admin Username (`autocomplete="username"` — or `"Email"` when `IClientUiExtensions.UseEmailLogin` is `true`, see `07-extensibility.md` §5.2).
  - Admin Password + confirmation (masked, `autocomplete="new-password"`), with a hint describing the password policy. Identity's defaults apply: at least 6 characters, upper- and lower-case letters, a digit and a symbol.
  - *Optional section "Instapaper OAuth app"*: wrapped in a subtle tinted bordered panel (`--ei-surface-subtle`, `1px solid var(--ei-border)`, `8px` radius), off by default, behind a terracotta switch. When off, it shows a muted note that users can still paste an access token and that OAuth can be configured later in `/admin`. When on:
    - Instapaper Client ID (monospace)
    - Instapaper Client Secret (masked; sent verbatim)
    - Public Base URL (monospace, pre-filled from the browser's current origin), with the resulting redirect URI (`{origin}/api/instapaper/callback`) shown live in selectable monospace (`wrap-anywhere`) while typing, for registration in the Instapaper developer dashboard.
  - The OAuth fields, including the pre-filled URL, are only sent when the section is switched on.
- Validation:
  - Client-side rules give instant feedback and are reported together in one pass: required credentials, matching confirmation, client ID/secret pairing, and the URL must be a bare `http(s)` origin.
  - The server remains authoritative. Its `ValidationProblemDetails` errors are mapped onto the matching inputs, and errors for unknown fields are shown as a general alert.
- Outcomes:
  - `200`: the server has signed the admin in and issued a new anti-forgery token. Redirect to the dashboard.
  - `403` (someone else finished setup): show "already set up" with a link into the app.
  - Anti-forgery `400`: fetch a fresh token and ask the user to resubmit.
  - Network failure: show a general error.

### App-wide Client Behaviour & Navigation Shells
- `ApiAuthenticationStateProvider` (src/Client.Core/Auth) is backed by `GET /api/auth/me`:
  - The auth cookie is HttpOnly, so the client asks the server who is signed in.
  - A `401` or `428` from `/me`, or a network failure, means anonymous.
  - The result is cached until `Refresh()`, which runs after login and setup, or until an API call reports `401`.
  - `CurrentUser` exposes the full `MeResponse`, e.g. for the Instapaper banner.
- Pages are deny-by-default: `Pages/_Imports.razor` applies `[Authorize]`, and only `/setup`, `/login`, `/register`, `/about` and `/not-found` opt out with `[AllowAnonymous]`.
- `AuthorizeRouteView` handles access:
  - Anonymous users are sent to `/login?returnUrl=<current page>` (except on `/` when a host supplies `IClientUiExtensions.AnonymousHomeOverride`, which renders that component instead of redirecting; `07-extensibility.md` §5.2).
  - Signed-in users without permission (e.g. non-admins on `/admin`) see a "Not allowed" message.
- `ProvisioningGuard` (wrapping the `Router` in `App.razor`) redirects every route to `/setup` while unprovisioned:
  - It renders nothing until the status is known, so other pages never flash up or call APIs that would answer `428`.
  - It re-checks on each navigation while unprovisioned; once provisioned, the status is cached.
  - If the status call fails, it shows a "Can't reach the server" panel with a Retry button.
- `AntiforgeryHandler` (`DelegatingHandler`, src/Client.Core/Http) handles the anti-forgery token:
  - It copies the `XSRF-TOKEN` cookie into the `X-XSRF-TOKEN` header on `POST`/`PUT`/`PATCH`/`DELETE`, and only for requests to the app's own origin. The token is never sent elsewhere.
  - It reads the cookie fresh for every request (via the `wwwroot/js/cookies.js` module) because the server rotates the token on sign-in and sign-out. Tokens are never cached in .NET memory or stored in `localStorage`.
  - If no token exists yet, it first calls `GET /api/bootstrap/status` to obtain one.
  - A `400` with problem `type` `urn:paperwire:antiforgery` is surfaced as an error and not retried automatically.
- On `401`, the client redirects to `/login`:
  - `SessionExpiryHandler` (after `AntiforgeryHandler` in the HttpClient pipeline) turns a `401` from any API call into "session ended", via the `AuthSession` signal.
  - The auth state flips to anonymous and the route view redirects to `/login?returnUrl=…`.
  - `401`s from `/api/auth/login` (wrong credentials) and `/api/auth/me` (not signed in) are excluded.
- **Navigation Shell (`MainLayout` & `NavMenu`):** The legacy left navigation drawer (`MudDrawer`) is replaced by two clean Editorial Ink navigation shells keyed at the `600 px` (`sm`) breakpoint:
  - **Desktop (`>= 600 px`, `sm+`) — Horizontal Top Navigation Bar:**
    - Single flat bar (`--ei-surface`, `1px solid var(--ei-border)` bottom border, `Elevation="0"`, `56 px` height).
    - Left cluster: Brand link to `/` rendering `<BrandLockup />` (terracotta bookmark/RSS SVG icon + bold serif `AppName` wordmark + optional muted `AppSubtitle`, defaulting to **Paperwire** *for Instapaper*) followed by horizontal navigation links: **Dashboard** (`/`), **Settings** (`/settings`, signed-in only), any host-provided `IClientUiExtensions.NavMenuExtra` slot (inside `<AuthorizeView>`), **Admin** (`/admin`, `Admin` role only), and **About** (`/about`). The active destination is highlighted in `--ei-accent` semi-bold with a `2 px` terracotta bottom underline; inactive destinations use `--ei-ink-muted`.
    - Right cluster: Theme toggle icon button, signed-in user indicator (`Auth.CurrentUser?.DisplayName` falling back to the Identity username; `07-extensibility.md` §2.3) with a subtle user icon (replaceable via `IClientUiExtensions.UserIndicatorOverride`), and the **Sign out** button (`LogoutButton`).
  - **Mobile (`< 600 px`, `xs`) — Compact Top Bar + Fixed Bottom Tab Bar:**
    - **Compact top bar** (`48 px` height, `--ei-surface`, `1px` bottom `--ei-border`): Brand mark + serif title on the left (truncating cleanly if needed); right side holds the theme toggle and a touch-sized (`>= 44 × 44 px`) **Sign out** icon button (`aria-label="Sign out"`), keeping a single uncluttered row.
    - **Fixed bottom tab bar** (`position: fixed; bottom: 0; inset-inline: 0; background: var(--ei-surface); border-top: 1px solid var(--ei-border); padding-bottom: env(safe-area-inset-bottom)`): Displays icon-above-label navigation tabs (**Dashboard**, **Settings** when signed in, **Admin** for admins, **About**, plus any `IClientUiExtensions.NavMenuExtra` items). Every tab meets the `>= 44 × 44 px` touch-target minimum; the active tab renders in `--ei-accent` semi-bold and inactive tabs in `--ei-ink-muted`.
    - Main page content adds bottom clearance (`>= 64 px + env(safe-area-inset-bottom)`) on `< 600 px` so content, pagination controls, and snackbar toasts are never obscured by the fixed bottom bar.
- **Sign out (`LogoutButton`):**
  - Calls `POST /api/auth/logout`, then
  - Does a **full page reload** to `/login`, which discards everything the previous session left in client memory.
- **Plain-HTTP LAN boot compatibility:** `wwwroot/js/crypto-shim.js` (loaded before `blazor.webassembly.js` in `wwwroot/index.html`) defines a minimal `crypto.subtle` (`SHA-256` `digest` only) fallback when `globalThis.crypto.subtle` is absent on non-HTTPS, non-`localhost` origins, satisfying `.NET 11`'s `dotnet.js` startup check while remaining a no-op on HTTPS and `localhost`.
- **Global status banners:** If the user has no Instapaper credentials or pushes are blocked, a persistent banner (`InstapaperBanner`, styled with `.ei-alert-ochre` when disconnected and `.ei-alert-crimson` when blocked) on every signed-in page links to `/settings`. When a host supplies `IClientUiExtensions.MainBannerExtra` (`07-extensibility.md` §5.2), it renders directly adjacent to this banner inside `<AuthorizeView>`.

### Login (`/login`)
- `Pages/Login.razor`, `CenteredLayout` (`.ei-card`, `max-width: 24rem`).
- Compact `<BrandLockup />` (terracotta icon + serif `AppName` + optional muted `AppSubtitle`) above serif `h1` `"Sign in"`.
- Fields: Username (`autocomplete="username"`) and Password (`autocomplete="current-password"`), both required. When `IClientUiExtensions.UseEmailLogin` is `true` (`07-extensibility.md` §5.2), the identifier field switches to `"Email"` (`InputType.Email`, `InputMode.email`, `autocomplete="email"`) with email-specific validation/error text on `/login`, `/setup`, and `/register`, keeping JSON property names unchanged.
- Full-width terracotta primary **Sign in** button (`>= 44 px` height).
- When a host supplies `IClientUiExtensions.LoginFooterExtra`, it renders below the submit button, above the `1px` hairline divider and centered **About & License** link to `/about`.
- `returnUrl` query parameter:
  - It is honoured only if it is an app-local path (`ReturnUrl.Sanitize`), which prevents open redirects.
  - Absolute URLs, `//host`, `/\host`, control characters and `/login` itself all fall back to `/`.
- Already signed in on arrival: go straight to `returnUrl`.
- Outcomes:
  - `200`: await `Auth.Refresh()` so the target page sees the new state, then navigate to `returnUrl`.
  - `401`: show one generic "invalid username or password" (or email) message.
  - `429`: show "too many attempts".
  - Anti-forgery `400`: fetch a fresh token and ask the user to resubmit.
  - In every failure case the password field is cleared.

### Main Feed Dashboard (`/`)
- **Empty state (`_feeds.Count == 0`):**
  - Displays serif `h1` `"Dashboard"` above a centered `.ei-card` with generous vertical padding, a circular subtle brand emblem (`48 × 48 px`, `--ei-surface-subtle` fill, `--ei-accent` icon), muted guidance copy, and a terracotta primary CTA:
    - When Instapaper is connected: `"You aren't following any feeds yet."` + **Add your first feed** button (disabled at capacity) + optional `DashboardLimitNotice`.
    - When Instapaper is not connected: `"Connect your Instapaper account to start adding feeds."` + **Open settings** button linking to `/settings`.
- **Populated header:**
  - Serif `h1` `"Dashboard"` (`28 px` desktop / `24 px` mobile).
  - Active-feed limit indicator: when `Me.FeedLimits.MaxActiveFeeds` is non-null, displays an outlined pill (e.g., `3 / 5 active feeds`, ochre-tinted when at capacity) beside the title, renders any host-provided `IClientUiExtensions.DashboardLimitNotice` (`07-extensibility.md` §5.2), and disables the **Add feed** button while at capacity. When `MaxActiveFeeds` is null (default), no limit counter is shown.
  - Right-aligned terracotta primary **+ Add feed** button (`>= 44 px` height, shown when Instapaper credentials are configured).
- **Feed cards grid:**
  - Responsive layout: 1 column on smartphones and narrow tablets (`xs`/`sm`), 2 columns on desktop (`md+`).
  - Each card is a flat `.ei-card` (`10px` radius, `1px solid var(--ei-border)`, `Elevation="0"`, clickable to `/feeds/{id}`, subtle `--ei-accent` outline on hover/focus-visible) showing masked URLs in `--ei-mono` for privacy:
    - **Media / Icon:** Flush cover artwork on the left (`sm+`, ~`112–136 px` wide) or full-width top banner (`xs`, ~`96 px` tall) when `imageUrl` is present and loads cleanly; otherwise the feed site's crisp favicon (`Feeds/FeedFavicon.razor`, via `GET /api/feeds/{id}/favicon`) is shown beside the serif bold `h2` title (nothing shown when there is none).
    - **Content:** Serif bold `h2` title (direct `<a href="feeds/{id}">` link), monospace muted masked URL, sync stats (`X of Y articles synced`, `Last poll`, `Next poll`), inline error message (`--ei-ochre` for `Warning` feeds, `--ei-crimson` for `Error` feeds), and any host-provided `IClientUiExtensions.FeedCardStatusExtra` component (passed `Feed = feed`).
    - **Status & manual sync row/footer:** Editorial Ink status pill alongside the outline touch-sized `SyncButton`:
      - `Healthy` (`.ei-pill-sage`)
      - `Warning` (`.ei-pill-ochre` — articles undergoing retry backoff)
      - `Error` (`.ei-pill-crimson` — consecutive poll failures or invalid credentials)
      - `Paused` (`.ei-pill-slate` — shown when `isPaused == true`; next poll displays `"paused"` and the manual sync button is disabled)
  - **Paused card styling (`.feed-card-paused`):** Uses `--ei-surface-muted` background, a prominent **`4 px` solid left `--ei-ochre` accent border**, and muted/dimmed artwork and title (`opacity: 0.72`).
- **Relative times:** Last and next poll use `Feeds/RelativeTime.cs` ("2 hours ago", "in a few seconds") with the exact local timestamp as a desktop tooltip only (essential status never depends on hover). Scheduled feeds show `"in a few seconds"` and syncing feeds show `"syncing now"`. `Feeds/RelativeTimeClock` ticks every 30 seconds so `RelativeTimeText` stays current across Dashboard and Feed Detail.
- **Manual sync button (`Feeds/SyncButton.razor`):** Editorial Ink outline square button (`>= 44 × 44 px`, `8px` radius, `1px solid var(--ei-border-strong)`) with inline SVG icon: `sync` when idle (enabled), `hourglass` when scheduled (disabled), spinning `sync` while syncing (disabled). Hidden when `Me.FeedLimits.AllowManualSync` is false, and disabled when paused or within `ManualSyncCooldownSeconds` of `LastPolledUtc`. While any feed is not idle, the dashboard polls `GET /api/feeds` every 3 seconds so status and buttons follow along.

### Toasts
- `Feeds/ToastService` (scoped) and `Feeds/ToastHost` (in `MainLayout`, bottom right on desktop `sm+`, full-width inset above the fixed bottom tab bar and safe-area inset on mobile `xs`) show a confirmation toast for 4 seconds, dismissible via tap or click. Because the host is in the layout, a toast raised just before navigating survives it.
- Messages: `"Feed added!"` (add modal), `"Changes saved"` (edit modal), `"Feed deleted"` (after delete, on the dashboard), `"Article sent to Instapaper"`, `"Feed paused"`, `"Feed resumed"`.

### Add Feed Modal with Live Backfill Preview (`Feeds/AddFeedModal.razor`)
- Styled as a flat Editorial Ink modal (`--ei-surface`, `1px solid var(--ei-border)`, `10px` radius, `--ei-scrim` backdrop) with hairline dividers separating the header (serif `h2` `"Add feed"` + explicit touch-sized Close control), scrollable content body (`max-height: 70dvh`), and footer action row (outline **Cancel** + terracotta primary **Check feed** / **Add feed**).
- Progressive disclosure workflow: opens with only the monospace **Feed URL** field. The rest of the form (title, backfill, poll interval, content mode) appears once the feed has been checked:
  - The check runs on blur, on Enter, or from the explicit **Check feed** button (`POST /api/feeds/inspect`), ensuring touch users without a physical keyboard can always trigger inspection. Enter never adds a feed until the form is open.
  - Success opens the form and pre-fills the title from the feed when it is blank.
  - A feed the user already has (`400` on `feedUrl`), an unreadable feed (`422`), an active-feed limit conflict (`409`), or an unreachable server shows its error and keeps the form closed.
  - If the check itself fails with another server error, the form opens with an empty title (`"Could not check the feed. You can still add it."`).
  - `POST /api/feeds` repeats the duplicate check, so adding can't create a duplicate either.
- Adding reads the feed before the request returns (the button shows `"Adding…"` meanwhile), so the new card appears with its article counts and `/feeds/{id}` already lists the articles. The card shows the `"sync scheduled"` state until the next tick sends them to Instapaper.
- Interactive backfill configuration:
  - Number input (`[ 1 ]`) + Unit dropdown (`[ Days | Weeks | Months ]`) on a wrapping row.
  - Reactive status line: `Import last [ 1 ] [ month ] (18 of 45 items found)`.
- Poll interval selector:
  - Filters options to `Me.FeedLimits.MinPollIntervalMinutes..MaxPollIntervalMinutes` and defaults to `Math.Max(60, MinPollIntervalMinutes)`.
  - When `MinPollIntervalMinutes > 15`, renders any host-provided `IClientUiExtensions.PollIntervalNotice` slot (`07-extensibility.md` §5.2) below the selector.
- Content Mode Options (terracotta radio controls):
  - Option 1: Send the URL only (Instapaper fetches the page).
  - Option 2: Push the article content from the feed.
- Content Warning Banner (`.ei-alert-ochre`):
  - Appears dynamically if feed items lack `<content:encoded>` or full HTML tags.
  - Terracotta checkbox inside the warning banner when pushing content: `"Fall back to URL scrape if full content is missing"` (default: checked).

### Feed Article Drill-Down (`/feeds/{id}`)
- **Back navigation:** Terracotta (`--ei-accent`) `← Dashboard` link above the header.
- **Cardless Feed Header:** Rendered directly on the `--ei-bg` page canvas (not inside a card) with a `1px solid var(--ei-border)` hairline bottom divider:
  - **Feed icon (`56 × 56 px`):** Rounded (`12px`) container with `1px solid var(--ei-border)` showing the feed's artwork (`ImageUrl` when valid and loaded, falling back to `FeedFavicon`; omitted cleanly when neither is available).
  - **Desktop (`>= 600 px`, `sm+`):** Horizontal layout — `56 × 56 px` icon on the left; middle metadata stack with standalone bold serif `h1` (`28 px`), monospace muted masked URL, and stats line (`"X of Y articles synced · Last poll: …"`) with the **status pill inline on the stats line**; and the **4 square action buttons** (`44 × 44 px`, `8 px` gap) right-aligned:
    1. **Sync now** (`SyncButton`, outline) — hidden when `AllowManualSync == false`, disabled when paused/cooldown/active sync.
    2. **Pause / Resume** (outline `pause` / `play` icon button, `POST /api/feeds/{id}/pause` & `/resume`) — toasts `"Feed paused"` / `"Feed resumed"`, or shows an inline alert on `409` active-feed limit.
    3. **Edit feed** (outline `edit` icon button opening `Feeds/EditFeedModal.razor`).
    4. **Delete feed** (soft crimson `.ei-btn-danger` trash icon button opening the confirmation dialog).
  - **Mobile (`< 600 px`, `xs`):** Centered vertical stack — `56 × 56 px` icon centered at top, centered standalone bold serif `h1` (`24 px`), centered monospace masked URL, centered stats line, and below it a centered row placing the **status pill beside the 4 action buttons** (`>= 44 × 44 px` each, `>= 8 px` gap, wrapping cleanly on very narrow screens).
  - Inline action notices (`_feedActionMessage`) and `feed.LastErrorMessage` appear cleanly beneath the header when present.
  - While the feed is not idle, the page re-reads `GET /api/feeds/{id}` every 3 seconds; when syncing finishes it reloads the article list too.
- **Horizontal Status Filter Pill Strip:** Replaces the previous `MudSelect` dropdown with an inline, horizontally scrollable pill strip (`All`, `Pending`, `Pushed`, `Failed`, `Skipped`) using `9999px` radius buttons (`role="group"`, `aria-label="Filter articles by status"`, `aria-pressed`). The active pill uses solid terracotta (`--ei-accent` fill, `--ei-accent-fg` text); inactive pills use `.ei-pill-outline`. Scrolls locally on ultra-narrow viewports without ever causing page-level horizontal overflow.
- **Article Card List:** Single-column stack of flat `.ei-card` items (`10px` radius, `1px solid var(--ei-border)`, `overflow: hidden`). Each card adapts between **three horizontal columns on `sm+`** and **three stacked rows on `xs` (`< 600 px`)**:
  1. **Image (far left on `sm+`; full-width top row on `xs`):** When the article has an image URL, displays flush with the card edges (`object-fit: cover; object-position: center`), bounded responsively (`100%` × `144–160 px` on `xs`, `144–160 px` wide on `sm`, `160–184 px` wide on `md+`). Omitted cleanly when absent or broken.
  2. **Content (middle column on `sm+`; middle row on `xs`):**
     - Serif bold `h2` article title (linking to `ArticleUrl` in a new tab when present).
     - Muted metadata line: comma-separated authors (when provided) + `·` + relative publish date (`RelativeTimeText`).
     - Up to 2 article categories rendered as `.ei-pill-outline` pills.
     - Inline retry schedule (`Next try …`) in muted text and failure reason in `--ei-crimson` directly beneath so no information relies on hover.
  3. **Status & per-article sync (right-aligned stack on `sm+`; centered bottom row with hairline top border on `xs`):**
     - Editorial Ink status pill: `Pushed` (`.ei-pill-sage`), `Pending` / `Retrying (x/3)` (`.ei-pill-ochre`), `Failed` (`.ei-pill-crimson`), `Skipped` (`.ei-pill-slate`).
     - Outline touch-sized (`>= 44 × 44 px`) `sync` icon button (`"Sync this article now"`) for every article not already `Pushed`.
- **Per-article sync (`POST /api/feeds/{id}/articles/{articleId}/sync`):**
  - Spins and disables while running; `Pushed` triggers toast `"Article sent to Instapaper"`; `Pending`/`Failed`/`409` displays an inline ochre/crimson notice; reloads feed header and article list afterwards.
- **Pagination bar:** Article count summary (`"X articles, page N of M"`) alongside touch-sized pagination controls (active page highlighted in `--ei-accent-soft` / `--ei-accent`), wrapping cleanly on `xs`.
- **Edit Feed Modal (`Feeds/EditFeedModal.razor`):** Editorial Ink modal (`PUT /api/feeds/{id}`) editing title, poll interval (clamped to `Me.FeedLimits`, showing any `IClientUiExtensions.PollIntervalNotice`), content mode radios, and URL-fallback checkbox. Changing content mode shows `"This will only apply to articles synced from now on."` Server errors map onto fields.
- **Delete Confirmation Dialog:** Editorial Ink `alertdialog` asking `"Delete this feed? Any synced articles will remain in your Instapaper account."` with outline **Cancel** and crimson **Delete** buttons; calls `DELETE /api/feeds/{id}` and returns to `/`.

### Personal Settings (`/settings`)
- Single-column stack (`max-width: 36rem`) under serif `h1` `"Settings"`, using flat `.ei-card` sections with serif `h2` headings:
- **Instapaper connection card:**
  - *Connected:* `.ei-pill-sage` `"Connected"` pill beside the Instapaper username (or `"Connected with an access token"`), muted connected date, and `.ei-btn-danger` **Disconnect** button.
  - *Blocked:* `.ei-alert-crimson` alert with the reason and guidance (`401`/`403` reconnect; `402` press **Resume** once resolved), connected account summary, and wrapping terracotta **Resume** + crimson **Disconnect** buttons.
  - *Not connected:*
    - Terracotta **Connect Instapaper** button (full-page navigation to `/api/instapaper/connect`), shown only when `instapaperOAuthAvailable` is true, with muted Owner-Only note and hairline divider.
    - Masked **Paste an access token** field with developer-dashboard helper text and terracotta **Save token** button.
  - Handles `?instapaper=connected` / `?instapaper=error&reason=…` query parameters with an inline status alert.
- **Change password card:** (`PUT /api/user/password`) muted note explaining other signed-in devices are signed out within a few minutes, 3 masked password inputs (`current-password`, `new-password`), and terracotta **Change password** button. Server errors map onto fields (`ServerValidation`); success displays a confirmation alert and clears all password fields from memory.
- **Host extension slot:** When a host supplies `IClientUiExtensions.SettingsExtra` (`07-extensibility.md` §5.2), it renders cleanly in the card stack.
- **About card:** Muted description (`"Source code and license information for {AppName}."`) + outline **About {AppName}** button (default **About Paperwire**) linking to `/about`.

### About (`/about`) & Editorial Prose (`.ei-prose`)
- `Pages/About.razor`, `[AllowAnonymous]`, reachable from `/settings`, the top/bottom navigation bar, and the **About & License** link on `/login` (satisfying AGPL-3.0 §13 remote source availability even before sign-in). Shows a muted `← Settings` back link when signed in or `← Sign in` when anonymous, followed by serif `h1` `"About"`.
- When a host registers `IClientUiExtensions.AboutPageOverride` (`07-extensibility.md` §5.2), renders that component instead of the default cards.
- Default view (`max-width: 42rem`) renders two flat `.ei-card` sections:
  - **Project card:** Serif `h2` displaying `AppName` (default `"Paperwire"`) with optional muted `.ei-brand-subtitle` (`AppSubtitle`, default `"for Instapaper"`) beside a monospace `.ei-pill-outline` `Version {AppVersion}` badge, project description, copyright (`Copyright © 2026 User-First Solutions`), and terracotta **View source on GitHub** button (`https://github.com/GSDan/Paperwire`).
  - **License card:** Serif `h2` `"License (GNU AGPL-3.0-or-later)"`, concise summary and bullet list (freedom to run/share/modify, network-interaction source disclosure requirement, no warranty), outline **Read LICENSE.txt** & **Third-party notices** buttons, and terracotta link to the official GNU AGPL-3.0 text.
- **Long-form reading layout (`.ei-prose`):** `Client.Core/wwwroot/css/app.css` provides the `.ei-prose` class (`max-width: 42rem`, `15px` body with `1.7` line-height, serif `h2` headings, `1px` hairline header/footer dividers) so `/about` and any host-provided documentation or informational overrides share consistent Editorial Ink reading typography.

### Register (`/register`)
- `Pages/Register.razor`, `CenteredLayout` (`.ei-card`, `max-width: 24rem`), `[AllowAnonymous]`.
- Compact `<BrandLockup />` (terracotta icon + serif `AppName` + optional muted `AppSubtitle`), serif `h1` `"Create your account"`, muted invite subtitle (`"You've been invited to this {AppName} instance."`).
- Reads the invite token from the URL fragment (`InviteLinks.TryReadToken`). Without one, shows an ochre warning alert (`"This invite link is incomplete…"`) instead of the form.
- Fields: Username (or `"Email"` when `IClientUiExtensions.UseEmailLogin` is `true`), Password (with policy hint), Confirm password, and full-width terracotta **Create account** button.
- Outcomes:
  - `201`: await `Auth.Refresh()`, then navigate to `/`, signed in as the new user.
  - `400`: field errors map onto their inputs; `inviteToken` errors appear as a crimson alert.
  - `429` and anti-forgery failures are handled as on `/login`.

### Admin (`/admin`)
- `Pages/Admin.razor`, `[Authorize(Roles = "Admin")]`. Its nav item is only rendered for admins, and non-admins who open the URL see `"Not allowed"`. Access is enforced by the API either way.
- Serif `h1` `"Admin"` above flat `.ei-card` sections with serif `h2` headings:
- **Invite a user:**
  - Expiry input (1–30 days, default 7) + terracotta **Generate invite link** button (wrapping/stacking cleanly on `xs`).
  - The full invite URL is displayed **once** inside an `.ei-alert-info` panel, built from `PublicBaseUrl` when configured or the current origin, in a selectable monospace read-only field beside an outline **Copy** button (`wwwroot/js/clipboard.js`; falls back to `"Select & copy manually"` over plain HTTP).
- **Users:** When a host supplies `IClientUiExtensions.AdminUsersSectionOverride` (`07-extensibility.md` §5.2), that component replaces this card and `GET /api/admin/users` is skipped. Otherwise renders:
  - On `sm+`: Hairline-divided editorial table (`Username`, `Role`, `Created`, `Instapaper` as `.ei-pill-sage` `"Connected"` / `.ei-pill-slate` `"Not connected"`, and right-aligned monospace `Feeds` count). No feed details are exposed.
  - On `xs` (`< 600 px`): Stacked labeled key-value rows separated by `1px solid var(--ei-border)` dividers.
- **Instapaper OAuth app:**
  - Monospace Client ID, write-only masked Client Secret (`"Configured – leave blank to keep"`, cleared after saving), monospace Public Base URL with live selectable `wrap-anywhere` redirect URI preview, and terracotta **Save** button.
  - Clearing the Client ID turns OAuth off; server errors map onto fields.
- **Host extension slot:** When a host supplies `IClientUiExtensions.AdminExtra`, it renders below the OAuth card.

### Not Found (`/not-found`)
- `Pages/NotFound.razor`, `MainLayout`, `[AllowAnonymous]`.
- Renders a calm Editorial Ink card/panel with serif `h1` `"Not Found"`, muted explanation text, and an action link back to the Dashboard (`/`).

### Preserved UI Extension Slots (`IClientUiExtensions`)
All host extension seams defined in `07-extensibility.md` §5.2 remain first-class and unaffected in contract by the Editorial Ink redesign:
`AppName`, `AppSubtitle`, `UseEmailLogin`, `MainBannerExtra`, `NavMenuExtra`, `UserIndicatorOverride`, `SettingsExtra`, `DashboardLimitNotice`, `FeedCardStatusExtra`, `PollIntervalNotice`, `LoginFooterExtra`, `AdminUsersSectionOverride`, `AdminExtra`, `AboutPageOverride`, and `AnonymousHomeOverride`.

---

## 3. Responsive Design, Touch Usability & Adaptive Layouts

The web application must provide full functional parity across smartphone-sized screens, tablets, and desktop monitors, and every workflow must be completable without a physical mouse or hardware keyboard.

### 3.1 Supported Viewports & Overflow Rules
- **Viewport range:** Fully usable from small smartphone portrait screens (**320–360 px** CSS width) and smartphone landscape through tablets and desktop displays (`>= 1280 px`), aligned with MudBlazor's breakpoints (`xs` < 600 px, `sm` >= 600 px, `md` >= 960 px, `lg` >= 1280 px).
- **Viewport scaling:** Keep `<meta name="viewport" content="width=device-width, initial-scale=1.0" />` without disabling pinch-to-zoom (`user-scalable` must remain enabled).
- **No horizontal viewport overflow:** No route, card, banner, table, filter strip, form, or open modal may cause unintended horizontal scrolling of the page (`document.documentElement.scrollWidth <= window.innerWidth`) at smartphone widths.
- **Long-text wrapping:** Unbroken strings — including masked feed URLs, article titles/links, generated invite URLs, OAuth redirect URIs, and error messages — must wrap cleanly (`overflow-wrap: anywhere` / `word-break: break-word`) or truncate gracefully without pushing or deforming adjacent controls.

### 3.2 Touch-First & Mouse/Keyboard-Free Usability
- **Touch target sizing & spacing:**
  - Every interactive control (buttons, icon buttons, bottom tab items, top nav links, filter pills, checkboxes, radios, selects, pagination items, card links, theme toggle, and modal actions) must provide a minimum tappable hit area of **44 × 44 CSS px** on mobile/touch viewports (`.ei-touch`).
  - Adjacent interactive controls must maintain at least **8 px** of spacing to prevent accidental taps, especially next to destructive actions such as **Delete feed** or **Disconnect**.
- **No hover-only interactions or information:**
  - Essential content, error text, and actions must never depend on `:hover` or HTML `title` tooltips. Hover effects (e.g. terracotta card outlines, link underlines, exact-timestamp desktop tooltips) are progressive enhancements only; controls must provide clear tap/active and `:focus-visible` feedback.
- **No physical-keyboard-only workflows:**
  - Every action (submitting forms, inspecting a feed URL, toggling theme, opening/closing modals, selecting filters, copying links, paginating) must be reachable through explicit on-screen tappable controls. Never require `Enter`, `Escape`, arrow keys, or keyboard shortcuts as the only way to trigger or dismiss any UI state.
- **On-screen keyboard & input ergonomics:**
  - Every input declares appropriate `type`, `inputmode`, and `autocomplete` attributes (`url`, `email`, `numeric`, `username`, `current-password`, `new-password`) so mobile devices display the appropriate virtual keyboard and support OS password-manager autofill.
  - Form inputs maintain a font size of at least **16 px** on touch/mobile viewports to prevent unwanted browser auto-zoom on focus (e.g. iOS Safari).
  - Modals remain usable when a virtual keyboard shrinks viewport height: constrain modal body height (`max-height: 70dvh; overflow-y: auto`), keep footer actions reachable, and avoid aggressive `AutoFocus` inside modals that hides headers or actions on small screens.
  - Copyable outputs (invite links, OAuth redirect URIs) provide an explicit **Copy** action where supported and remain selectable via touch long-press when the Clipboard API is unavailable.
- **Cross-modality accessibility:** Maintain semantic landmarks (`<header>`, `<nav>`, `<main>`), heading hierarchy, `aria-label` on all icon-only controls, `aria-pressed` / `aria-current="page"` on active filters and navigation items, `role="alert"` / `role="status"` live announcements, and visible focus indicators so touch, assistive-technology (VoiceOver/TalkBack), and desktop mouse/keyboard users are all supported equally.

### 3.3 Adaptive Layout Rules by Area
- **App Shell (`MainLayout`, `NavMenu`, `CenteredLayout`, overlays):**
  - **Desktop (`>= 600 px`):** Horizontal top navigation bar replaces any side drawer, keeping full content width available up to `MaxWidth.Large`.
  - **Mobile (`< 600 px`):** Compact single-row top bar (brand + theme toggle + Sign out) paired with a fixed bottom tab bar (`>= 44 × 44 px` targets + `env(safe-area-inset-bottom)` padding). Main content and fixed snackbars/toasts clear the bottom tab bar so nothing is obscured.
  - `CenteredLayout` (`/setup`, `/login`, `/register`) reduces outer margins and card padding on `xs` so forms fill the readable screen width without squeezing fields.
  - Fixed/floating chrome (top bar, bottom tab bar, toasts, modals, `#blazor-error-ui`) stays within viewport bounds and respects mobile safe-area insets.
- **Dashboard & Feed Detail Headers (`Home`, `FeedDetail`):**
  - Dashboard cards (`Home`) render 1 column on `< 960 px` and 2 columns on `>= 960 px`, using flat `.ei-card` styling (`10px` radius) and `.feed-card-paused` (`4px` left `--ei-ochre` border + `--ei-surface-muted` fill).
  - `FeedDetail` renders a cardless header directly on `--ei-bg` with a `1px` bottom hairline divider: on `xs`, the `56 × 56 px` feed icon, serif `h1`, masked URL, and stats center vertically above a centered row placing the status pill beside the 4 touch-sized action buttons; on `sm+`, the icon, metadata (with status pill inline on the stats line), and right-aligned action buttons align horizontally.
  - Serif display headings scale from `28 px` (`sm+`) to `24 px` (`xs`) so multi-word titles remain readable without dominating small viewports.
- **Article Cards, Filter Strip & Data Tables (`FeedDetail`, `Admin`):**
  - `FeedDetail` status filtering uses a horizontal pill strip that scrolls smoothly within its own container on narrow screens rather than a native select dropdown.
  - `FeedDetail` articles render as a single-column stack of `.ei-card` items: 3 stacked rows on `xs` (full-width cover image on top when present, serif title + authors/relative date + category pills in the middle, bottom row with hairline divider showing status pill + sync button) transitioning to 3 horizontal columns on `sm+`.
  - `Admin` users uses `MudTable` with `Breakpoint="Breakpoint.Sm"` (or equivalent responsive markup) so rows render as stacked, hairline-divided labeled blocks (`DataLabel`) on `< 600 px` instead of horizontal scrolling.
- **Inline Control Groups & Pagination:**
  - Multi-control horizontal rows — backfill amount + unit (`AddFeedModal`), invite expiry + generate button and invite URL + copy button (`Admin`), **Resume** + **Disconnect** (`Settings`) — wrap or stack cleanly on `xs` so neither inputs nor buttons are squashed.
  - Pagination bars wrap/stack the article count summary and pagination controls on `xs`, limiting visible sibling/boundary page numbers (`BoundaryCount` / `MiddleCount`) so buttons stay touch-sized (`>= 44 × 44 px`) and within the viewport.
- **Modals (`AddFeedModal`, `EditFeedModal`, Delete confirmation):**
  - Span full width with comfortable viewport margins on `xs` (`FullWidth = true`), scroll internally when content or virtual keyboard height exceeds the viewport, wrap multi-line radio/checkbox labels cleanly, and present clearly separated touch-sized action buttons.
