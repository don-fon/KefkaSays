## ADDED Requirements

### Requirement: Clean App Process Lifecycle
The app SHALL not leave lingering same-path `KefkaSays.App` processes after the overlay has been closed.

#### Scenario: Closing completes process termination
- **WHEN** shutdown cleanup has written the final session state
- **THEN** the app terminates the current process

#### Scenario: Startup removes stale same-path instances
- **WHEN** a new app instance starts
- **AND** older `KefkaSays.App` processes are running from the same executable path
- **THEN** the new instance terminates those older same-path processes
- **AND** startup continues without using a single-instance mutex
