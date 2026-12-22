# Tasks: MVP RSS Subscriptions

**Input**: Design documents from `/specs/001-mvp-rss-subscriptions/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

**Tests**: Focused backend tests are included because the project constitution requires test coverage.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the solution and project structure

- [ ] T001 Create the solution and add it to `.gitignore` in `RSSFeedReader.sln`
- [ ] T002 Create the ASP.NET Core Web API project in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`
- [ ] T003 Create the Blazor WebAssembly project in `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`
- [ ] T004 [P] Add both projects to `RSSFeedReader.sln`
- [ ] T005 [P] Remove demo pages and demo navigation from `frontend/RSSFeedReader.UI/Pages/` and `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`
- [ ] T006 [P] Configure backend and frontend launch ports in `backend/RSSFeedReader.Api/Properties/launchSettings.json` and `frontend/RSSFeedReader.UI/Properties/launchSettings.json`
- [ ] T007 [P] Create the API base URL setting in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure required before either user story

**CRITICAL**: No user story work can begin until this phase is complete

- [ ] T008 Create the `Subscription` model with the `Subscription.URL` field from `data-model.md` in `backend/RSSFeedReader.Api/Models/Subscription.cs`
- [ ] T009 Create the in-memory subscription service for `Subscription List` in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`
- [ ] T010 Register the subscription service and configure API routing in `backend/RSSFeedReader.Api/Program.cs`
- [ ] T011 Configure backend CORS for the frontend origin in `backend/RSSFeedReader.Api/Program.cs`
- [ ] T012 [P] Configure the frontend `HttpClient` from `ApiBaseUrl` in `frontend/RSSFeedReader.UI/Program.cs`
- [ ] T013 [P] Create the frontend subscription API service in `frontend/RSSFeedReader.UI/Services/SubscriptionApiService.cs`
- [ ] T014 [P] Create the subscription test project in `backend/tests/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: Allow a local user to submit a feed URL and add it to the in-memory list

**Independent Test**: Start with an empty list, submit a URL, and verify that the URL appears and
blank or duplicate submissions do not create extra entries

### Tests for User Story 1

- [ ] T015 [P] [US1] Add service tests for blank and duplicate handling of `Subscription.URL` in `backend/tests/RSSFeedReader.Api.Tests/SubscriptionServiceTests.cs`
- [ ] T016 [P] [US1] Add API contract tests for `POST /api/subscriptions` in `backend/tests/RSSFeedReader.Api.Tests/SubscriptionsApiTests.cs`

### Implementation for User Story 1

- [ ] T017 [US1] Implement trimmed, nonblank, unique `Subscription.URL` handling from `data-model.md` in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`
- [ ] T018 [US1] Implement `POST /api/subscriptions` from `contracts/openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`
- [ ] T019 [P] [US1] Add the URL entry form and submit action to `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T020 [US1] Integrate the submit action with the subscription API in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T021 [US1] Show blank and duplicate submission messages in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Story 1 should add subscriptions and show user-facing error outcomes independently

---

## Phase 4: User Story 2 - View the Subscription List (Priority: P1)

**Goal**: Show all subscriptions from the current backend process or a clear empty state

**Independent Test**: With no subscriptions, verify the empty state; add subscriptions and verify
every URL remains visible after list reload

### Tests for User Story 2

- [ ] T022 [P] [US2] Add API contract tests for `GET /api/subscriptions` in `backend/tests/RSSFeedReader.Api.Tests/SubscriptionsApiTests.cs`
- [ ] T023 [P] [US2] Add UI integration coverage for populated and empty subscription states in `frontend/tests/RSSFeedReader.UI.Tests/SubscriptionsPageTests.cs`

### Implementation for User Story 2

- [ ] T024 [US2] Implement `GET /api/subscriptions` from `contracts/openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`
- [ ] T025 [US2] Load the subscription list when the page initializes in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T026 [P] [US2] Render each subscription URL as a simple list in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T027 [US2] Render an explicit empty-state message in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T028 [US2] Refresh the displayed list after a successful submission in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Stories 1 and 2 should work independently and together

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Complete routing, startup, and final validation

- [ ] T029 [P] Set `Subscriptions.razor` as the only root route in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T030 [P] Remove unused template assets and navigation entries in `frontend/RSSFeedReader.UI/`
- [ ] T031 Verify clean backend and frontend builds in `backend/RSSFeedReader.Api/` and `frontend/RSSFeedReader.UI/`
- [ ] T032 Run the focused backend tests in `backend/tests/RSSFeedReader.Api.Tests/`
- [ ] T033 Start both applications and validate CORS, API URL, and browser routing
- [ ] T034 Run the end-to-end scenarios in `specs/001-mvp-rss-subscriptions/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup (Phase 1): No dependencies
- Foundational (Phase 2): Depends on Setup and blocks all user stories
- User Story 1 (Phase 3): Depends on Foundational
- User Story 2 (Phase 4): Depends on Foundational; uses the same API service but is independently testable
- Polish (Phase 5): Depends on both user stories

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Phase 2 with no dependency on User Story 2
- **User Story 2 (P1)**: Can start after Phase 2 and does not require User Story 1 implementation

### Within Each User Story

- Tests must be written and fail before implementation
- Models and services precede endpoints
- Core implementation precedes frontend integration
- Each story checkpoint is validated before advancing

---

## Parallel Opportunities

- T005-T007 can run in parallel during Setup
- T012-T014 can run in parallel after the foundational backend structure exists
- T015-T016 can run in parallel for User Story 1 tests
- T019 can proceed independently from T017-T018
- T022-T023 can run in parallel for User Story 2 tests
- T026 is independent of T024-T025 once the API contract is available

## Parallel Example: User Story 1

```text
T015: SubscriptionServiceTests.cs
T016: SubscriptionsApiTests.cs
T019: URL entry form in Subscriptions.razor
```

## Parallel Example: User Story 2

```text
T022: GET contract tests
T023: UI populated and empty-state tests
T026: Subscription list rendering
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: User Story 1
4. STOP and validate add-subscription behavior independently
5. Use User Story 2 to complete full MVP list visibility

### Incremental Delivery

1. Complete Setup and Foundational
2. Add User Story 1 and verify it independently
3. Add User Story 2 and verify the complete MVP
4. Run cross-cutting startup and quickstart validation

### Parallel Team Strategy

1. Complete Setup and Foundational together
2. After Phase 2:
   - Developer A: User Story 1 backend and API
   - Developer B: User Story 1 frontend
   - Developer C: User Story 2 API and UI tests
3. Recombine for Polish and end-to-end validation

---

## Notes

- [P] tasks are in different files or have no dependency on incomplete tasks
- [Story] labels map tasks to specification user stories
- Every constrained `Subscription.URL` implementation cites `data-model.md`
- No persistence, removal, authentication, feed fetch, or feed parsing tasks are included
