# C# security Semgrep rules

Six Semgrep rules for C#/.NET security review. Each was written from real audit
patterns and ships with positive and negative test cases.

| Rule | Detects | Maps to |
|---|---|---|
| `csharp-disabled-tls-certificate-validation` | an always-`true` TLS certificate callback on `HttpClientHandler` / `ServicePointManager` | CWE-295, OWASP A07:2021 |
| `csharp-aspnet-request-validation-disabled` | `[ValidateInput(false)]` and `Page.ValidateRequest = false` | CWE-20, OWASP A03:2021 |
| `csharp-binaryformatter-deserialization` | construction of `BinaryFormatter` / `LosFormatter` / `ObjectStateFormatter` | CWE-502, OWASP A08:2021 |
| `csharp-weak-hash-algorithm` | `MD5.Create()` / `SHA1.Create()` and the legacy `MD5CryptoServiceProvider`/`SHA1Managed` types | CWE-327, CWE-916, OWASP A02:2021 |
| `csharp-hardcoded-credential` | string literal assigned to a credential-like field (`password`, `apiKey`, `secret`, ...) | CWE-798, OWASP A07:2021 |
| `csharp-insecure-cookie-flags` | `Cookie.HttpOnly = false` / `Cookie.Secure = false` | CWE-1004, CWE-614, OWASP A05:2021 |

## Usage

```bash
pip install semgrep
semgrep --config rules/ /path/to/csharp/code
```

## Test

```bash
semgrep --test rules/   # 6/6 unit tests pass against Semgrep 1.188.0
```

The test files use the standard `// ruleid:` / `// ok:` annotations.

## Notes and limitations

- `csharp-disabled-tls-certificate-validation` targets the common
  "accept any certificate" idiom. A callback that genuinely validates the
  certificate (pinning, chain checks) is not flagged.
- `csharp-aspnet-request-validation-disabled` flags legitimate uses of
  `[ValidateInput(false)]` too: in ASP.NET, disabling request validation is
  security-relevant by itself, then the action must explicitly encode or
  validate its input. Attributes are matched through their constructor
  arguments, which is why `[ValidateInput(false)]` is detected by the call
  pattern `ValidateInput($X)`.
- `csharp-binaryformatter-deserialization` flags construction, not actual
  deserialization, so it can fire on dead code or serializers built for trusted
  data only. Treat a hit as "review this path", not "confirmed RCE".
- `csharp-weak-hash-algorithm` flags the algorithm, not the purpose. MD5 for a
  non-security checksum is not a vulnerability; inspect the call site.
- `csharp-hardcoded-credential` has LOW confidence on purpose: it matches on
  identifier names, so it needs triage. Values shorter than four characters
  are ignored to limit noise.
- `csharp-insecure-cookie-flags` only matches explicit `false` assignments;
  cookies left at framework defaults are outside its scope.

## License

MIT
