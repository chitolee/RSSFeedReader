# Data Model: MVP RSS Subscriptions

## Subscription

**Purpose**: Represents one URL submitted by the local user.

| Field | Type | Required | Validation |
| --- | --- | --- | --- |
| URL | string | Yes | Trimmed to nonblank text |

**Identity**: The trimmed URL string is the subscription identity.

**Lifecycle**:

1. Created when a nonblank, nonduplicate URL is submitted.
2. Retained for the lifetime of the backend process.
3. Discarded when the backend restarts or closes.

**Rules**:

- Surrounding whitespace is removed before validation or duplicate comparison.
- Blank values are not created.
- Duplicate URL values are not created twice.
- RSS or Atom reachability and format are not checked.
- Removal and persistence are outside the MVP.

## Subscription List

**Purpose**: Holds the subscriptions for the current backend process.

**Contents**: An ordered collection of unique Subscription values.

**Rules**:

- An empty collection is valid and displayed as an empty state.
- Add operations return the updated collection or an explicit duplicate/validation result.
- List operations return the current collection without fetching feeds.
