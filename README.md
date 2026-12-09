# C# security Semgrep rules

Two Semgrep rules for C#/.NET security review. Both were written from real
audit patterns and ship with positive and negative test cases.

| Rule | Detects | Maps to |
|---|---|---|
| `csharp-disabled-tls-certificate-validation` | an always-`true` TLS certificate callback on `HttpClientHandler` / `ServicePointManager` | CWE-295, OWASP A07:2021 |
| `csharp-aspnet-request-validation-disabled` | `[ValidateInput(false)]` and `Page.ValidateRequest = false` | CWE-20, OWASP A03:2021 |

## Usage

```bash
pip install semgrep
semgrep --config rules/ /path/to/csharp/code
```

## Test

```bash
semgrep --test rules/
```

Validated against Semgrep 1.188.0 and later. The test files use the standard
`// ruleid:` / `// ok:` annotations.

## Notes and limitations

- `csharp-disabled-tls-certificate-validation` targets the common
  "accept any certificate" idiom. A callback that genuinely validates the
  certificate (pinning, chain checks) is not flagged.
- `csharp-aspnet-request-validation-disabled` flags legitimate uses of
  `[ValidateInput(false)]` too: in ASP.NET, disabling request validation is
  security-relevant by itself, then the action must explicitly encode or
  validate its input.
- C# attributes are matched through their constructor arguments, which is why
  `[ValidateInput(false)]` is detected by the call pattern `ValidateInput($X)`.

## License

MIT