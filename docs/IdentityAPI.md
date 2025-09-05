# Identity API (Active Routes)

Base path: `/api/v1/identity`

## Resource Groups
- Users: registration
- Users /me: current profile
- Sessions: authentication (login/logout/refresh/revoke)
- Emails: confirmation lifecycle
- Password: reset & forgot flows
- 2FA: two-factor enable/disable/verify
- Accounts: administrative/user lock & unlock

## Routes
| Area | Method | Path | Description |
|------|--------|------|-------------|
| Users | POST | /users | Register new user |
| Users (me) | GET | /users/me | Get current user profile |
| Users (me) | PUT | /users/me | Update current user profile |
| Sessions | POST | /sessions | Login (create session) |
| Sessions | POST | /sessions/refresh | Refresh access token (cookies) |
| Sessions | DELETE | /sessions/current | Logout (invalidate current session) |
| Sessions | DELETE | /sessions/current/revoke | Revoke current tokens (clear cookies) |
| Emails | GET | /emails/confirmation | Confirm email (query: userName, token) |
| Emails | POST | /emails/confirmation/request | Request confirmation email |
| Emails | POST | /emails/confirmation/resend | Resend confirmation email |
| Password | POST | /password/reset | Request password reset (auth required) |
| Password | POST | /password/reset/verify | Verify authenticated reset (token + old/new) |
| Password | POST | /password/forgot | Anonymous forgot password (email) |
| Password | POST | /password/forgot/verify | Verify anonymous forgot reset |
| 2FA | PUT | /2fa | Initiate / enable 2FA (sends code) |
| 2FA | POST | /2fa/code | Request / resend 2FA code |
| 2FA | POST | /2fa/verify | Verify code (finalize enable) |
| 2FA | DELETE | /2fa | Disable 2FA |
| Accounts | POST | /accounts/{userName}/lock | Lock account (admin) |
| Accounts | POST | /accounts/{userName}/unlock/request | User requests unlock (email) |
| Accounts | GET | /accounts/{userName}/unlock/verify | Verify unlock using token |
| Accounts | POST | /accounts/{userName}/unlock/admin | Admin unlock |

## Sessions Flow (Cookies)
- Successful login sets `jwtToken` & `jwtRefreshToken` (HttpOnly, SameSite=Strict).
- Refresh uses both cookies; returns 200 with new pair.
- Revoke & logout clear cookies.

## Typical Login Sequence (HTTP)
1. POST /sessions { email, password }
2. (optional) POST /sessions/refresh
3. DELETE /sessions/current (logout)

## 2FA Flow Summary
1. PUT /2fa (send code)
2. POST /2fa/verify (validate code -> enabled)
3. DELETE /2fa (disable)

## Error Format (Example)
```json
{
  "isSuccess": false,
  "statusCode": 400,
  "message": "Invalid credentials",
  "errorCode": "AUTH_INVALID" 
}
```

## Notes
- Some responses (e.g. register) may return 200 or 201 depending on internal handler configuration.
- Login may return 403 if email confirmation required.
- DELETE /2fa expects JSON body with `userName` until a user-context-based version is introduced.

## Future Enhancements
- Add ETag for profile resource.
- OAuth providers (Google, GitHub) reintroduction under `/sessions/providers/{provider}`.
- Rate limiting for login & password endpoints.

