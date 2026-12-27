# Security Policy

## Supported Versions

Security fixes are provided for the latest supported release line. We evaluate older release lines case by case, and they may require an upgrade before we can deliver a fix.

| Version | Supported          |
| ------- | ------------------ |
| 4.0.x   | :white_check_mark: |
| < 4.0   | :x:                |

## Latest Assessment Status

An independent repository security/vulnerability assessment was completed on **2026-12-11** for the current 4.0 codebase and documentation scope.

- **Result:** No exploitable vulnerabilities were confirmed in repository code or package metadata during this assessment.
- **Scope notes:** This does **not** certify deployment/runtime environments, third-party infrastructure, or future commits.
- **Non-security findings:** Reliability/documentation issues are tracked in release/review documents separately from vulnerability handling.

## Reporting a Vulnerability

Please do not report security vulnerabilities in a public GitHub Issue.

Report vulnerabilities privately through GitHub's private vulnerability reporting feature:

- <https://github.com/TigoS/MultiMap/security/advisories/new>

Include as much of the following as possible:

- A description of the issue and potential impact
- Affected package or source version
- Target framework and operating environment
- Minimal reproduction steps or proof of concept
- Suggested mitigation or fix, if known
- Whether the report contains information that should remain confidential

You can expect an initial acknowledgment within 5 business days. The maintainer will investigate the report, request additional information when needed, and keep the reporter informed as the investigation progresses.

When applicable, confirmed fixes should be reflected in `Docs/ReleaseNotes.md` and, for current-state summaries, in `Review/*.md`.

A report may be accepted and scheduled for a private fix and coordinated disclosure, or declined if it is not reproducible, is outside scope, or is determined not to be a vulnerability. When possible, the maintainer will explain the decision and provide remediation or upgrade guidance.

Please give the maintainer a reasonable opportunity to develop and release a fix before public disclosure. MultiMap is dual-licensed under the MIT License or Apache License 2.0 and is provided without a guarantee of a security-response service level. You may select either [LICENSE-MIT.txt](LICENSE-MIT.txt) or [LICENSE-APACHE.txt](LICENSE-APACHE.txt).
