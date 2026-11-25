---
phase: 03-build-pipeline-security-quality-gates
plan: 02
subsystem: ui
tags: [blazor, file-upload, concurrency, semaphoreslim, bunit, memory-safety]

# Dependency graph
requires:
  - phase: 03-build-pipeline-security-quality-gates
    provides: bUnit 2.15.2 / BunitContext test baseline from 03-03
provides:
  - Bounded asynchronous thumbnail generation in FileDropzone.razor (SemaphoreSlim(2, 2), 512 KB cap, TryGetBuffer, IAsyncDisposable)
  - FileDropzoneTests bUnit suite verifying concurrency bound, stream cap, and clear/dispose cancellation
affects: [03-04, ui-verification, release-nuget]

# Actuals (#2632)
actuals:
  tokens: 4852
  tasks: 2
  commits: 2
plan_head_before: 50ed4496dd109a31e9251a252f3ad76f5a7c034a
plan_head_after: cc2441468b83404a7a843b74b0d1e31220a85841

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "SemaphoreSlim(2, 2) + CancellationTokenSource bounded background task pattern for Blazor IBrowserFile thumbnails"
    - "MemoryStream.TryGetBuffer(out var buffer) + Convert.ToBase64String(buffer) zero-copy base64 encoding"
    - "InternalsVisibleTo + internal ImageResizer delegate hook for deterministic bUnit IBrowserFile testing"

key-files:
  created:
    - tests/TentoUI.Tests/FileDropzoneTests.cs
  modified:
    - src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor
    - src/TentoUI/TentoUI.csproj

key-decisions:
  - "Exposed internal ImageResizer delegate via InternalsVisibleTo(TentoUI.Tests) instead of adding a public parameter so FileDropzone's public API remains unchanged while allowing bUnit to intercept RequestImageFileAsync."
  - "Skipped thumbnail generation for files exceeding MaxFileSize before queuing so oversized files only report Error status without wasting resize work."

patterns-established:
  - "Bounded background UI work in Blazor components: register items immediately, invoke StateHasChanged via InvokeAsync, and cancel/dispose CancellationTokenSource in ClearAllFilesAsync and DisposeAsync."

requirements-completed: [QUAL-02]

coverage:
  - id: D1
    description: "FileDropzone registers dropped files immediately and generates image thumbnails with concurrency capped at 2 via SemaphoreSlim(2, 2)"
    requirement: "QUAL-02"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/FileDropzoneTests.cs#FileDropzone_SixConcurrentImages_CapsConcurrencyAtTwo"
        status: pass
    human_judgment: false
  - id: D2
    description: "Resized thumbnail stream reads are capped at 512 KB and encoded via MemoryStream.TryGetBuffer without ToArray() duplication"
    requirement: "QUAL-02"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/FileDropzoneTests.cs#FileDropzone_ResizedStreamExceeding512KB_GracefullyRejectsThumbnail"
        status: pass
    human_judgment: false
  - id: D3
    description: "Clearing files or disposing FileDropzone cancels in-flight thumbnail generation cleanly without ObjectDisposedException"
    requirement: "QUAL-02"
    verification:
      - kind: unit
        ref: "tests/TentoUI.Tests/FileDropzoneTests.cs#FileDropzone_ClearAllWhileThumbnailsInFlight_CancelsCleanlyWithoutThrowing"
        status: pass
      - kind: unit
        ref: "tests/TentoUI.Tests/FileDropzoneTests.cs#FileDropzone_DisposeWhileThumbnailsInFlight_CancelsCleanlyWithoutObjectDisposedException"
        status: pass
    human_judgment: false

duration: 3min
completed: 2026-11-25
status: complete
---

# Phase 03 Plan 02: FileDropzone Bounded Thumbnail Pipeline Summary

**Bounded `FileDropzone.razor` image thumbnail generation with `SemaphoreSlim(2, 2)`, a `512 KB` resized stream cap, `TryGetBuffer` base64 encoding, and `IAsyncDisposable` cancellation verified by 6 bUnit tests and all 379 `TentoUI.Tests` passing.**

## Performance

- **Duration:** 3 min
- **Started:** 2026-11-25T12:55:21Z
- **Completed:** 2026-11-25T12:57:56Z
- **Tasks:** 2
- **Files modified:** 3

## Accomplishments
- Decoupled file registration from thumbnail processing in `FileDropzone.razor` so dropped files appear in `Files` and fire `FilesChanged` / `OnFileSelected` immediately.
- Bounded concurrent `RequestImageFileAsync` calls with `SemaphoreSlim(2, 2)`, capped resized `OpenReadStream` reads at `512 * 1024` bytes (`MaxThumbnailReadBytes`), and replaced `ms.ToArray()` with `ms.TryGetBuffer(out var buffer)`.
- Added `@implements IAsyncDisposable` and `ResetThumbnailCancellation()` in `ClearAllFilesAsync` and `DisposeAsync` to cancel in-flight thumbnail tasks cleanly without `ObjectDisposedException`.
- Created `tests/TentoUI.Tests/FileDropzoneTests.cs` with 6 bUnit tests covering thumbnail population, `MaxFileSize` error handling, concurrency <= 2 across 6 simultaneous images, `512 KB` stream cap rejection, and clear/dispose cancellation.

## Task Commits

Each task was committed atomically:

1. **Task 1: Create FileDropzoneTests scaffold and implement bounded thumbnail pipeline in FileDropzone.razor** - `069ec87` (feat)
2. **Task 2: Expand FileDropzoneTests for concurrency bound, 512 KB stream cap, and clear/dispose cancellation** - `cc24414` (test)

## Files Created/Modified
- `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor` - Added bounded `SemaphoreSlim(2, 2)` thumbnail pipeline, `512 KB` stream cap, `TryGetBuffer` encoding, `ImageResizer` test hook, and `IAsyncDisposable` cancellation.
- `src/TentoUI/TentoUI.csproj` - Added `<InternalsVisibleTo Include="TentoUI.Tests" />` for `ImageResizer` testability.
- `tests/TentoUI.Tests/FileDropzoneTests.cs` - Added 6 bUnit tests covering thumbnail generation, oversized file rejection, concurrency cap, 512 KB stream cap, and clear/dispose cancellation.

## Decisions Made
- Exposed an `internal Func<IBrowserFile, string, int, int, ValueTask<IBrowserFile>>? ImageResizer` property via `InternalsVisibleTo("TentoUI.Tests")` because `BrowserFileExtensions.RequestImageFileAsync` is a static extension method that only supports ASP.NET Core's internal `BrowserFile` class; keeping it `internal` preserves `FileDropzone`'s public API surface.
- Skipped queuing thumbnail generation when `file.Size > MaxFileSize` so oversized files immediately report `UploadStatus.Error` without performing unnecessary resize work.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocking] Added `InternalsVisibleTo("TentoUI.Tests")` and `internal ImageResizer` hook for `RequestImageFileAsync` testability**
- **Found during:** Task 1 (Create FileDropzoneTests scaffold and implement bounded thumbnail pipeline)
- **Issue:** `IBrowserFile.RequestImageFileAsync` is a static extension method in `Microsoft.AspNetCore.Components.Forms.BrowserFileExtensions` that cannot be overridden on an `IBrowserFile` test stub in bUnit.
- **Fix:** Added `<InternalsVisibleTo Include="TentoUI.Tests" />` to `src/TentoUI/TentoUI.csproj` and an `internal Func<IBrowserFile, string, int, int, ValueTask<IBrowserFile>>? ImageResizer` property on `FileDropzone.razor` (defaulting to `file.RequestImageFileAsync("image/png", 120, 120)` when `null`).
- **Files modified:** `src/TentoUI/TentoUI.csproj`, `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor`
- **Verification:** All 6 `FileDropzoneTests` and all 379 `TentoUI.Tests` pass.
- **Committed in:** `069ec87` (part of Task 1 commit)

---

**Total deviations:** 1 auto-fixed (1 blocking)
**Impact on plan:** Essential for unit-testing `RequestImageFileAsync` concurrency, stream cap, and cancellation in bUnit without altering `FileDropzone`'s public API.

## Issues Encountered
None.

## User Setup Required
None - no external service configuration required.

## Next Phase Readiness
- `QUAL-02` is complete and verified across all 379 tests in `TentoUI.Tests`.
- Ready for remaining Phase 03 plans (`03-04`).

## Self-Check: PASSED
- `src/TentoUI/Components/DataEntry/Upload/FileDropzone.razor`: FOUND
- `src/TentoUI/TentoUI.csproj`: FOUND
- `tests/TentoUI.Tests/FileDropzoneTests.cs`: FOUND
- Commit `069ec87`: FOUND
- Commit `cc24414`: FOUND

---
*Phase: 03-build-pipeline-security-quality-gates*
*Completed: 2026-11-25*
