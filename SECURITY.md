# Security – Application Security Lifecycle (ASLC)

## Lifecycle controls

| Phase | Control | Where |
|---|---|---|
| **Design** | Fail-closed defaults (empty Oracle allow-list = nothing executable), least-privilege DB user (EXECUTE only), secrets out of source | `OracleOptions`, `database/01_sample_package.sql` |
| **Code** | Roslyn analyzers + SecurityCodeScan (injection, crypto, XSS, deserialization) | `Directory.Build.props`, `Directory.Packages.props` |
| **Build** | `NuGetAudit` incl. transitive deps; vulnerable package = build error; deterministic builds; lock files | `Directory.Build.props` |
| **Test / CI** | CodeQL (`security-extended`), gitleaks secret scan, dependency review, weekly re-scan | `.github/workflows/security-ci.yml` |
| **Supply chain** | Dependabot (NuGet + Actions) | `.github/dependabot.yml` |
| **Deploy** | HTTPS redirect + HSTS, trusted proxies only, host filtering, secrets via env/vault | `Program.cs`, `SecurityExtensions.cs` |
| **Operate** | Audit logs, correlation IDs, log redaction, generic client errors, health endpoints | `CrossCutting/Logging`, `ExceptionMiddleware` |

## Vulnerabilities addressed (OWASP Top 10 mapping)

| Risk | Issue found in original code | Fix |
|---|---|---|
| A01 Broken access control | `AllowedClients` in `[RequireApiKey]` was never enforced | Enforced per endpoint |
| A02 Crypto failures | Plaintext API keys in `appsettings` (`"nse"`, `"bse"`) | Only SHA-256 hashes stored; keys come from env/vault |
| A02 / A07 | `==`-style key comparison (timing attack) | `CryptographicOperations.FixedTimeEquals` |
| A03 Injection | (new Oracle layer) | `CommandType.StoredProcedure`, bound params only, identifier regex + allow-list |
| A04 Insecure design | No rate limiting / body limits | Rate limiter before auth, Kestrel limits |
| A05 Misconfiguration | `AllowedHosts: *`, `X-Forwarded-*` trusted from anyone, Server header, no security headers, HSTS missing | Fixed; trusted proxies configurable |
| A05 | `ExceptionMiddleware` never registered, returned no body, echoed `ex.Message` | Registered; generic correlated JSON |
| A06 Vulnerable components | No dependency scanning | NuGetAudit + CI + Dependabot |
| A08 / input validation | FluentValidation validators never executed | `ValidationFilter` runs them globally |
| A09 Logging failures | Method args logged verbatim (passwords/tokens/PAN) | Name-based redaction in `LogArgumentSanitizer` |
| Info disclosure | ORA- errors / schema names | Mapped to generic errors, logged server-side only |

## Configuration (never commit secrets)

```bash
# Generate an API key and its hash
KEY=$(openssl rand -base64 32 | tr '+/' '-_' | tr -d '=')
echo -n "$KEY" | sha256sum        # store THIS hash; give $KEY to the client

# Local development
cd AccountManagementService.API
dotnet user-secrets init
dotnet user-secrets set "Oracle:ConnectionString" "User Id=ams_app;Password=...;Data Source=host:1521/SERVICE"

# Production (env vars / vault)
Oracle__ConnectionString=...
ApiKeySettings__Clients__Client_NSE=<sha256 hex>
Security__TrustedProxies__0=10.0.0.5
AllowedHosts=api.yourbank.example
```

Oracle wallet / mTLS: use `Data Source=<tns alias>;TNS_ADMIN=/path/to/wallet` and keep the wallet outside the repo.

## Adding a new stored procedure
1. Add it to `AccountManagementService.API/allowed-procedures.json` (path configurable via `Oracle:AllowedProceduresFile`).
2. Call it through `IStoredProcedureExecutor` (`ExecuteAsync` for OUT params, `QueryAsync` for `SYS_REFCURSOR`).
3. Grant `EXECUTE` on it to the runtime DB user only.

## Known gaps / next steps
- Authentication is API-key only. For user-level access add JWT/OIDC (`[Authorize]`) – `UseAuthorization()` is already in the pipeline.
- Redaction is by parameter *name*; sensitive properties inside DTO objects still need `[NoLog]` or masking.
- Encrypt/Mask attributes (`EncryptFields`, `MaskFields`) exist but have no implementation yet.
- Add integration tests against an Oracle container (`gvenzl/oracle-free`).

## SP_UCC_REDOWNLOAD_PROCESS
`POST /api/ucc/redownload` (header `X-Api-Key`) → `UccRedownloadRepository` → `SP_UCC_REDOWNLOAD_PROCESS`.
Grant the runtime user `EXECUTE ON SP_UCC_REDOWNLOAD_PROCESS` only.

## SP_GET_NAME_DOB
`POST /api/customers/name-dob` returns PII (name, DOB). PAN travels in the body only, endpoint is rate-limited (strict),
and properties marked `[Sensitive]` (PAN, name, DOB) are redacted from application logs.
Grant the runtime user `EXECUTE ON SP_GET_NAME_DOB` only.

## SP_IAD_MOBILE_VALIDATION
`POST /api/customers/mobile-validation` validates mobile details and returns `success`, `successFlag`, `isDummyMobile`, `isDummyMobileFlag`, and `errorMessage`.
Mobile number and DOB travel in the body only, endpoint is rate-limited (strict), and properties marked `[Sensitive]` (`IadMobile`, `IpdDob`) are redacted from application logs.
Grant the runtime user `EXECUTE ON SP_IAD_MOBILE_VALIDATION` only.

## SP_REENABLE_FOR_ECLS_INCRMNTL
`POST /api/ecls/reenable` re-enables incremental ECLS processing via `EclsReenableRepository` → `SP_REENABLE_FOR_ECLS_INCRMNTL` (commits only on success).
Grant the runtime user `EXECUTE ON SP_REENABLE_FOR_ECLS_INCRMNTL` only.

## SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA
`POST /api/cersai/request-details` processes CERSAI request details via `CersaiReqDtlsRepository` → `SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA`.
PAN travels in the body only, endpoint is rate-limited (strict), and `PanNo` is marked `[Sensitive]` so it is redacted from application logs.
Grant the runtime user `EXECUTE ON SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA` only.
