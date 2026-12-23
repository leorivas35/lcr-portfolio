# Front end (`LCR_Web/`)

- Call the API with relative URLs (`/api/...`). The dev server proxies them, so CORS is not used.
  Run the API with the `http` profile: the `https` profile redirects port 5048 to 7245, which
  sends the browser around the proxy.
- `Auth` keeps the JWT **in memory only**, so refreshing the page signs the user out. There is no
  refresh token. Do not put the token in browser storage.
- `authInterceptor` adds the token to `/api/` URLs only. `errorInterceptor` signs out on a 401 from
  any API call except login.
- Forms use Signal Forms. `toFormErrors` maps the API's ProblemDetails onto the form's fields.
- `ACCOUNT_LIMITS` (`core/auth/auth.models.ts`) and the DTO interfaces copy the API by hand. Update
  them when the API changes.
- Dates read from the database are sent without a `Z`. Read them with `parseUtc`, not `new Date`.
- Follow the `web-design-rules` skill for anything visual. The design is in Figma:
  <https://www.figma.com/design/6m3JwpchulWVmasli7hrDD>. Its colors and type sizes are Tailwind
  theme tokens in `src/styles.css`, next to the shared `card`, `btn-primary` and `link` classes.
- `/` and `/about` are public with fixed text; `/profile` needs sign-in and shows API data.
- Icons: add the Heroicons path to `shared/icon/icon.ts`. Do not install an icon package.
- Code style: standalone components, signals, zoneless, `@Service`, Tailwind, Prettier. Specs sit next
  to the code and use Vitest.

## Commands

Run from `LCR_Web/`:

```bash
npm ci                                             # install packages
npm start                                          # dev server on http://localhost:4200 (start the API too)
npm test -- --watch=false                          # unit tests
npm run build                                      # production build
npx prettier --write src                           # format
```
