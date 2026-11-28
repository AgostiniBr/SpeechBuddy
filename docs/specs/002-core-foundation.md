# SPEC-002 Core Foundation
Status: Planned
Owner: Agostini
Approval Mode: Automatic
Implementation: Not Started
Validation: Pending

## Objective
Create the initial foundation of the SpeechBuddy.Core project.
This specification defines the minimum domain structure required before implementing speech recognition features.

## Business Goal
Provide a stable and maintainable foundation for future development.

## Target Project
SpeechBuddy.Core

## Required Folders
The following folders must exist:
- Interfaces
- Models
- Services
- Events

## Required Interfaces

### ISpeechEngine
Responsibilities:
- Start speech recognition
- Stop speech recognition
- Notify recognized text
- apply cancellation token

## Required Models

### SpeechResult
Properties:
- Text
- Timestamp

## Future Extensions
The following components are expected in future specifications:
- IAudioCapture
- ISpeechRecognizer
- ITextInjector
These components are not part of the current implementation.

## Acceptance Criteria
- Required folders exist
- ISpeechEngine exists
- SpeechResult exists
- Solution compiles successfully
- No implementation classes created
- No external packages added

## Constraints
Must follow:
- AI_INSTRUCTIONS.md
- PRINCIPLES.md
- SPEC.md
Must remain:
- Offline
- Cross-platform
- Open source
- Low complexity

## Out Of Scope
- Vosk integration
- Audio capture
- UI
- Active window typing
- Global hotkeys