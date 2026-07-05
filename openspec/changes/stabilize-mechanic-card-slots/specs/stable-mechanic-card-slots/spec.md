## ADDED Requirements

### Requirement: Mechanic regions preserve card slots
Mechanic regions SHALL reserve a fixed number of card slots and keep surviving visible cards in their existing slot when other cards disappear.

#### Scenario: Surviving lower card remains in lower slot
- **WHEN** two mechanic cards are visible and the upper card leaves the visible window while the lower card remains visible
- **THEN** the remaining card stays in its previous lower slot

#### Scenario: Empty slots reserve layout space
- **WHEN** a mechanic card slot has no visible card
- **THEN** the slot remains in the layout as an invisible placeholder

#### Scenario: Newly visible cards fill available slots
- **WHEN** a new mechanic card becomes visible and an empty slot is available
- **THEN** the new card is assigned to an empty slot without moving already visible cards
