# SPEC-004 Domain Events
Status: Planned
Owner: Agostini
Approval Mode: Automatic
Implementation: Not Started
Validation: Pending

## Objective
Define the event model used by SpeechBuddy.

## Business Goal
Provide a standardized mechanism for communication between components.

## Target Project
SpeechBuddy.Core

## Required Folder
Events

## Future Events
The following events are expected in future specifications:
- SpeechRecognitionStarted
- SpeechRecognitionStopped
- TextRecognized
- AudioCaptured

## Constraints
- No implementations required
- No external dependencies
- No infrastructure concerns

## Acceptance Criteria
- Events folder exists
- Solution compiles successfully

## Out Of Scope
- Event handlers
- Message buses
- Dependency injection
- Infrastructure integration