# NikaTechShop frontend

A small React site for trying every NikaTechShop API endpoint from the browser:
shop, cart, orders, login, and an admin panel for products, categories and users.

Built with React 19, TypeScript, Vite and Bootstrap 5.

## Run it

### Everything in Docker

From the repository root:

```powershell
docker compose up -d --build
```

Open http://localhost:3000. Log in with `ADMIN_EMAIL` / `ADMIN_PASSWORD` from your `.env` file.

### Frontend in development mode

Needs Node.js 22.22 or newer. The API must already be running.

```powershell
cd frontend
npm install
npm run dev
```

Open http://localhost:5173. Saving a file in `src/` updates the page right away.

By default the dev server sends API calls to the API from `docker compose` (http://localhost:8080).
If you start the API from Visual Studio instead, point it there first:

```powershell
$env:API_URL = "http://localhost:5238"; npm run dev
```

## How it talks to the API

The browser never calls the API on another port. It calls `/api/...` on the site's own address,
and a proxy forwards the call to the API:

| Where it runs | Proxy | Config |
| --- | --- | --- |
| `npm run dev` | Vite dev server | `vite.config.ts` |
| Docker | nginx | `nginx.conf` |

The browser sees a single address, so the API needs no CORS setup.

## Where things are

| Folder | What is inside |
| --- | --- |
| `src/api` | `types.ts` (copies of the C# DTOs), `endpoints.ts` (one function per endpoint), `client.ts` (fetch, JWT header, token refresh, errors) |
| `src/auth` | Login state, kept in `localStorage`, and the guards for logged-in and admin pages |
| `src/cart` | The cart, shared by the navbar badge and the cart page |
| `src/pages` | One file per page; `pages/admin` holds the admin panel |
| `src/components` | Layout, toasts, the API log panel, modal and pagination |

## Things to try

- Open **API log** in the navbar. It lists each call the site makes, with its status code and the API's message.
- The forms do not check input in the browser (`noValidate`). The validation errors you see come from
  the C# DTO attributes, such as an empty name, a short password or a negative price.
- Add more of a product to the cart than is in stock. The API refuses the request.
- Delete a category that still has products. The API answers 409 Conflict.
- In **Admin → Users**, try to change your own role. The API refuses that too.
- On the profile page, **Refresh tokens now** calls `POST /api/auth/refresh`.
  **Copy access token for Swagger** gives you a token to paste into Swagger's Authorize box.
