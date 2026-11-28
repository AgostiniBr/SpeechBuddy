# SPEC-005 Speech Recognizer Contract
Status: Planned
Owner: Agostini
Approval Mode: Automatic
Implementation: Not Started
Validation: Pending

## Objective
Define the abstraction responsible for converting audio data into text.

## Business Goal
Allow SpeechBuddy to support different speech recognition engines without affecting the rest of the application.

## Target Project
SpeechBuddy.Core

## Required Interface

### ISpeechRecognizer
Responsibilities:
- Receive audio data
- Process audio data
- Produce recognition results
- Notify recognized text

## Inputs
Audio data received from audio capture services.

## Outputs
SpeechResult instances.

## Constraints
- No implementation
- No external packages
- No engine-specific references
- No Vosk references
- No Whisper references

## Acceptance Criteria
- Interface exists
- Solution compiles successfully
- No implementation classes created

## Out Of Scope
- Vosk
- Whisper
- Audio processing
- Audio buffering
- Language models