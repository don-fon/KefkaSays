# Project Context

KefkaSays is a Windows-only WPF overlay for a fixed FFXIV combat timeline. It displays boss mechanics, accepts player observations, and calculates later player actions without reading game memory, network data, or combat logs.

## Stack

- C# / .NET 10 / WPF
- CommunityToolkit.Mvvm
- System.Text.Json
- Win32 low-level keyboard hook (`WH_KEYBOARD_LL`)
- PowerShell as the default local shell

## Architecture Rules

- Core timeline, input, output, synchronization, logging, and replay logic must be independent from WPF controls.
- WPF windows bind to view models and call service boundaries; they do not own business decisions.
- Time-dependent code must use replaceable clock abstractions so tests can use virtual time.
- Configuration errors must be detected at startup validation.
- Session logs must be sufficient to replay and reconstruct final state.

## OpenSpec Rules

- Use `openspec/changes/<change-id>/` for proposed work.
- Keep spec requirements testable with concrete scenarios.
- Keep current behavior in canonical specs under `openspec/specs/`.
- Before archiving a completed change, merge its delta requirements into `openspec/specs/` and validate specs strictly.
- Before adding a new canonical capability, check existing specs and merge into the closest existing capability when the behavior shares the same owner or runtime boundary.
- Treat `openspec/changes/archive/` as historical record only; do not rely on archived changes as the current product spec.
- Run `openspec validate <change-id> --strict --no-interactive` before implementation and before committing spec changes.
