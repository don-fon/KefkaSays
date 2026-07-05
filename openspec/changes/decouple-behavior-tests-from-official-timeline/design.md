## Context

The official timeline file is both product data and an active authoring surface. Behavior tests currently use it as fixture data for unrelated service behavior.

## Goals / Non-Goals

**Goals:**
- Make service and view-model behavior tests independent of production timeline edits.
- Preserve a small set of official timeline validation tests.
- Keep helper config data compact and readable.

**Non-Goals:**
- No changes to runtime configuration loading.
- No changes to official timeline content.
- No broad test framework replacement.

## Decisions

- Add per-test-project `TestTimelineConfigFactory` helpers rather than sharing test binaries across projects.
- Use simple constructors/object initializers for minimal configs.
- Keep `TimelineConfigValidatorTests.OfficialTimelineConfigValidates` and explicit official timeline content tests as the official config coverage.

## Risks / Trade-offs

- Some helper data is duplicated between Core and App tests. This keeps the refactor local and avoids new cross-project test infrastructure.
