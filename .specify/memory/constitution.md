<!--
Sync Impact Report:
- Version change: unversioned template -> 1.0.0
- Modified principles: none (initial governance definition)
- Added sections: Security and Data Handling; Development Quality Gates
- Removed sections: none
- Follow-up TODOs: none
-->

# RSS Feed Reader Constitution

## Core Principles

### I. MVP Scope Discipline
The MVP MUST implement only subscription URL entry and in-memory subscription list display.
Feed fetching, parsing, persistence, removal, background polling, and advanced organization are
out of scope until a later phase. Every change MUST demonstrate a direct user or project-goals
benefit and MUST avoid adding speculative production features to the MVP.

### II. Security and Safe Data Handling
The application MUST treat externally sourced URLs and feed content as untrusted input. URL
handling, HTTP requests, feed parsing, and rendered content MUST enforce timeouts, validate
inputs at trust boundaries, prevent SSRF exposure, and avoid unsafe HTML rendering. Secrets MUST
NOT be committed to source control or embedded in frontend configuration.

### III. Maintainable Separation of Concerns
The backend SHALL manage subscription and feed operations behind clear API boundaries, while
the Blazor frontend SHALL manage presentation and user interaction. Shared types and configuration
SHALL be explicit, modules SHALL have single responsibilities, and dependencies SHALL remain
replaceable. Architecture MUST remain simple enough for the MVP while supporting future persistence
and background processing without a rewrite.

### IV. Test-Driven Quality
Feature work MUST begin with or include focused tests that cover the primary user flow and relevant
failure paths. Unit tests SHALL cover subscription behavior and parsing rules when those features
exist; integration tests SHALL cover frontend-backend contracts and configured local routes.
Build and test failures MUST be resolved before completion.

### V. Simplicity and Incremental Delivery
Implement the smallest complete solution that satisfies the accepted requirement. Prefer established
framework features and the approved ASP.NET Core and Blazor stack over new infrastructure or
dependencies. Any complexity beyond the MVP MUST be justified in writing by a measurable requirement,
a concrete future compatibility need, or a security constraint.

## Security and Data Handling
Network-facing functionality SHALL use explicit timeouts and cancellation. Feed content SHALL be
rendered as plain text unless a separate, reviewed sanitization requirement is approved. CORS MUST
allow only the configured frontend origins. Configuration values SHALL come from documented
settings and SHALL not contain secrets. Errors SHALL be user-safe: no stack traces, credentials,
internal routes, or sensitive data in client-facing responses.

## Development Quality Gates
Every implementation SHALL produce a clean build and pass the smallest relevant test suite. Changes
that affect routing, API contracts, CORS, or startup configuration SHALL include a local verification
step for both backend and frontend. Public behavior SHALL have focused automated coverage, and
reviewers SHALL verify scope, security, maintainability, and test evidence before approval.

## Governance
This constitution supersedes informal project practices for specification, planning, implementation,
and review. All pull requests and reviews MUST verify compliance with the principles and quality gates.
An amendment MUST document the changed principle or section, the rationale, the migration impact,
and the affected version.

The constitution follows semantic versioning:

- MAJOR for incompatible principle or governance removals or redefinitions.
- MINOR for new principles or materially expanded mandatory guidance.
- PATCH for clarifications, wording improvements, or non-semantic corrections.

Compliance SHALL be reviewed at the start of planning and during final implementation review.
Unresolved conflicts with this constitution SHALL be documented and approved before implementation
continues.

**Version**: 1.0.0 | **Ratified**: 2026-12-22 | **Last Amended**: 2026-12-22
