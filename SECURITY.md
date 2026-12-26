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

## SP_INFO_NONICICI_ACCT_INFO_EBA
`POST /api/accounts/non-icici` manages non-ICICI bank account details via `NonIciciAccountRepository` → `SP_INFO_NONICICI_ACCT_INFO_EBA`.
Audit fields (`V_INAI_ENTERED_BY`, `V_INAI_MODIFIED_BY`) come from the authenticated API client, and `InaiBnkAccountNo`, `InaiCustFullName`, and `InaiVpa` are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_INFO_NONICICI_ACCT_INFO_EBA` only.

## SP_FNO_CDX_VALIDATIONS
`POST /api/validations/fno-cdx` validates FNO/CDX eligibility via `FnoCdxValidationRepository` → `SP_FNO_CDX_VALIDATIONS` and returns `validationType`, `success`, `successFlag`, `isValidated`, `validationFlag`, and `errorMessage`.
Audit fields (`V_ENTERED_BY`, `V_MODIFIED_BY`) come from the authenticated API client, and `MatchAccountNo` is marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_FNO_CDX_VALIDATIONS` only.

## SP_IPD_INFO_PERSONAL_DTLS_EBA
`POST /api/customers/personal-details` updates personal and FATCA details via `PersonalDetailsRepository` → `SP_IPD_INFO_PERSONAL_DTLS_EBA`.
Audit fields (`V_IPD_ENTERED_BY`, `V_IPD_MODIFIED_BY`) come from the authenticated API client, and PII/TIN/IP fields are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IPD_INFO_PERSONAL_DTLS_EBA` only.

## SP_ICD_INFO_CLIENT_DTLS_EBA
`POST /api/customers/client-details` updates client risk, GST, and brokerage model details via `ClientDetailsRepository` → `SP_ICD_INFO_CLIENT_DTLS_EBA`.
`IcdGstin` is marked `[Sensitive]` so it is redacted from application logs.
Grant the runtime user `EXECUTE ON SP_ICD_INFO_CLIENT_DTLS_EBA` only.

## SP_IKD_INFO_KRA_DTLS_EBA
`POST /api/kra/details` updates KRA / CVLKRA details via `KraDetailsRepository` → `SP_IKD_INFO_KRA_DTLS_EBA`.
Audit fields (`V_IKD_INSERTED_BY`, `V_IKD_MODIFY_BY`, `V_IKD_STATUS_UPDATE_BY`) come from the authenticated API client, and `IkdPanNo`, `IkdToken`, `IkdCvlkraAppEmail`, and `IkdCvlkraAppMobile` are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IKD_INFO_KRA_DTLS_EBA` only.

## SP_IAD_INFO_ADDRESS_DTLS_EBA
`POST /api/customers/address-details` updates customer address and contact details via `AddressDetailsRepository` → `SP_IAD_INFO_ADDRESS_DTLS_EBA`.
Audit fields (`V_IAD_ENTERED_BY`, `V_IAD_MODIFIED_BY`) come from the authenticated API client, and address lines, PIN, phone/mobile, and IP are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IAD_INFO_ADDRESS_DTLS_EBA` only.

## SP_IID_INFO_IDEN_DTLS_EBA
`POST /api/customers/identification-details` updates identification document details via `IdentificationDetailsRepository` → `SP_IID_INFO_IDEN_DTLS_EBA`.
Audit fields (`V_IID_ENTERED_BY`, `V_IID_MODIFIED_BY`) come from the authenticated API client, and `IidNo` and `IidDet` are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IID_INFO_IDEN_DTLS_EBA` only.

## SP_IAI_INFO_ACCOUNT_INFO_EBA
`POST /api/accounts/info` updates linked bank and match account details via `AccountInfoRepository` → `SP_IAI_INFO_ACCOUNT_INFO_EBA`.
`V_IAI_ENTERED_BY` comes from the authenticated API client, and `IaiBnkAccountNo` and `IaiMatchAccountNo` are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IAI_INFO_ACCOUNT_INFO_EBA` only.

## SP_GENERATE_OIO_FOR_SITE_EBA
`POST /api/onboarding/generate-oio` processes OIO onboarding via `GenerateOioRepository` → `SP_GENERATE_OIO_FOR_SITE_EBA`.
Credentials (`UserId`, `Password`) and PII (`IcdPanNo`, names, DOB, addresses, PIN, email, mobile, IP) are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_GENERATE_OIO_FOR_SITE_EBA` only.

## SP_GENERATE_INSTA_FOR_SITE
`POST /api/onboarding/generate-insta` processes Insta onboarding via `GenerateInstaRepository` → `SP_GENERATE_INSTA_FOR_SITE`.
Credentials (`UserId`, `Password`) and PII (`PanNo`, `UpdateIp`, `IadMobile`) are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_GENERATE_INSTA_FOR_SITE` only.

## SP_IUD_INFO_UCC_DTLS
`POST /api/ucc/details` updates UCC mapping details via `UccDetailsRepository` → `SP_IUD_INFO_UCC_DTLS`.
`V_IUD_MODIFIED_BY` comes from the authenticated API client, and `IudMatchAccnt` is marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IUD_INFO_UCC_DTLS` only.

## SP_IEAD_EBA
`POST /api/customers/agreement-details` updates customer agreement details via `AgreementDetailsRepository` → `SP_IEAD_EBA`.
Audit fields (`V_IEAD_ENTERED_BY`, `V_IEAD_MODIFIED_BY`) come from the authenticated API client.
Grant the runtime user `EXECUTE ON SP_IEAD_EBA` only.

## SP_IAD_INFO_ADDRESS_DTLS
`POST /api/customers/address-info` updates extended customer address, depository, and eSign details via `CustomerAddressInfoRepository` → `SP_IAD_INFO_ADDRESS_DTLS`.
Audit fields (`V_IAD_ENTERED_BY`, `V_IAD_MODIFIED_BY`) come from the authenticated API client, and address/PIN/phone/mobile/IP fields are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IAD_INFO_ADDRESS_DTLS` only.

## SP_NPS_INT_TRN_EBA
`POST /api/nps/internal-transfer` processes NPS internal serial transfers via `NpsInternalTransferRepository` → `SP_NPS_INT_TRN_EBA`.
`NpsSourcePan` travels in the body only and is marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_NPS_INT_TRN_EBA` only.

## SP_NPS_REG_UPD_DTLS_EBA
`POST /api/nps/registration` updates NPS registration, nominee, and family details via `NpsRegistrationRepository` → `SP_NPS_REG_UPD_DTLS_EBA`.
All nominee/guardian/family names, DOBs, addresses, PINs, IP, and mobile number are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_NPS_REG_UPD_DTLS_EBA` only.

## SP_ONLINE_PRODUCT_UPGRADE
`POST /api/products/online-upgrade` upgrades product flags via `OnlineProductUpgradeRepository` → `SP_ONLINE_PRODUCT_UPGRADE` and returns `usrCategory`, `newUsrCategory`, `success`, `statusFlag`, and `errorMessage`.
`MatchAccount` is marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_ONLINE_PRODUCT_UPGRADE` only.

## SP_IAI_INFO_ACCOUNT_INFO
`POST /api/accounts/customer-info` updates extended customer bank and match account info via `CustomerAccountInfoRepository` → `SP_IAI_INFO_ACCOUNT_INFO`.
Audit fields (`v_iai_entered_by`, `v_iai_modified_by`) come from the authenticated API client, and bank/customer/match identifiers are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IAI_INFO_ACCOUNT_INFO` only.

## SP_SELFHELP_REKYC_EBA
`POST /api/rekyc/self-help` processes self-help Re-KYC via `SelfHelpRekycRepository` → `SP_SELFHELP_REKYC_EBA` and returns `serialNo`, `success`, `successFlag`, `verifiedFlag`, and `errorMessage`.
PAN, UIDAI address, PIN, email, mobile, IP, and Aadhaar last 4 digits are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_SELFHELP_REKYC_EBA` only.

## SP_IDDP_INFO_DP_DATA_PUSH_EBA
`POST /api/dp/data-push` pushes DP contact updates via `DpDataPushRepository` → `SP_IDDP_INFO_DP_DATA_PUSH_EBA`.
`V_ENTERED_BY` comes from the authenticated API client, and `DpClientId`, `Mobile`, and `Email` are marked `[Sensitive]`.
Grant the runtime user `EXECUTE ON SP_IDDP_INFO_DP_DATA_PUSH_EBA` only.

## SP_ICD_UPDATE_NRIMATCHSCHEME
`POST /api/customers/nri-match-scheme` updates NRI base/current match schemes via `NriMatchSchemeRepository` → `SP_ICD_UPDATE_NRIMATCHSCHEME`.
Audit fields (`v_icd_entered_by`, `v_icd_modified_by`) come from the authenticated API client.
Grant the runtime user `EXECUTE ON SP_ICD_UPDATE_NRIMATCHSCHEME` only.
