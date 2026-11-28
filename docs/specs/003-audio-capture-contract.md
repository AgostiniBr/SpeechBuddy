# SPEC-003 Audio Capture Contract
Status: Planned
Owner: Agostini
Approval Mode: Automatic
Implementation: Not Started
Validation: Pending

## Objective
Define the audio capture abstraction used by SpeechBuddy.

## Business Goal
Allow SpeechBuddy to receive audio data from microphones without depending on a specific platform implementation.

## Target Project
SpeechBuddy.Core

## Required Interface

### IAudioCapture
Responsibilities:
- Start audio capture
- Stop audio capture
- Notify audio chunks

## Proposed Contract
Event: AudioCaptured
Methods:
StartAsync(CancellationToken cancellationToken = default)
StopAsync(CancellationToken cancellationToken = default)

## Constraints
- No implementation
- No external packages
- Cross-platform compatible
- Offline first

## Acceptance Criteria
- Interface created
- Solution compiles successfully

## Out Of Scope
- NAudio
- ALSA
- CoreAudio
- Audio processing
- Speech recognition