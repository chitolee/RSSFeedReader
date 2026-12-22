# Research: MVP RSS Subscriptions

## Decision: Use ASP.NET Core Web API and Blazor WebAssembly

**Rationale**: This matches the approved stakeholder architecture and supports a small MVP without
introducing a separate server framework or frontend ecosystem.

**Alternatives considered**: A server-rendered Blazor application was not selected because the
stakeholder stack explicitly defines separate Web API and WebAssembly responsibilities.

## Decision: Store subscriptions in a thread-safe in-process collection

**Rationale**: The MVP allows data to be lost when the app closes and explicitly excludes
persistence. A collection registered as a singleton keeps the implementation minimal while allowing
safe access through normal API requests.

**Alternatives considered**: A database or file store was rejected because both are outside MVP
scope and introduce setup and migration work without user benefit.

## Decision: Expose list and add operations as HTTP API contracts

**Rationale**: The frontend and backend are separate projects. A list operation initializes the UI,
and an add operation changes the in-memory collection.

**Alternatives considered**: Direct frontend-only storage was rejected because the stakeholder
architecture assigns subscription storage and API operations to the backend.

## Decision: Trim input and reject blank or duplicate text

**Rationale**: Trimming removes accidental whitespace, blank rejection prevents empty list entries,
and duplicate comparison avoids repeated subscriptions. The MVP does not validate URL reachability
or RSS/Atom format.

**Alternatives considered**: Formal URL validation was rejected because the MVP requirements
assume valid feed URLs and explicitly exclude feed validation.

## Decision: Use standard API error responses for invalid requests

**Rationale**: Blank and duplicate submissions need explicit, safe feedback. A validation problem
for blank input and a conflict for a duplicate preserve clear client behavior.

**Alternatives considered**: Silent rejection was rejected because the user must receive an
explanation for unsuccessful submissions.
