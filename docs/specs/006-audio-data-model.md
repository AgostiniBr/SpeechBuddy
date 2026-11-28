# SPEC-006 Audio Data Model
Status: Planned
Owner: Agostini
Approval Mode: Automatic
Implementation: Not Started
Validation: Pending

## Objective
Define the audio data model exchanged between audio capture and speech recognition components.

## Business Goal
Provide a platform-independent representation of captured audio.

## Target Project
SpeechBuddy.Core

## Required File
Create:
AudioData.cs

Location:
SpeechBuddy.Core/Models

## Required Model

### AudioData
The implementation must create a public class named AudioData.
Required properties:
- byte[] Data
- int SampleRate
- int Channels
- DateTime Timestamp

## Required Properties

### Data
Raw audio bytes.

### SampleRate
Audio sample rate.

### Channels
Audio channel count.

### Timestamp
Capture timestamp.

## Constraints
- No implementation logic
- No external packages
- No engine-specific references

## Acceptance Criteria
- AudioData.cs exists
- AudioData class exists
- AudioData contains:
  - Data
  - SampleRate
  - Channels
  - Timestamp
- Solution compiles successfully

## Out Of Scope
- Audio processing
- Audio compression
- Audio buffering
- Vosk integration
- Whisper integration