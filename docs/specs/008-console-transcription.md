# SPEC-008 Console Transcription
Status: Planned
Owner: Agostini
Approval Mode: Automatic
Implementation: Not Started
Validation: Pending

## Objective
Display recognized speech in the console.

## Business Goal
Provide the first end-to-end validation of the SpeechBuddy pipeline.

## Target Project
SpeechBuddy.Console

## Required Files
- Program.cs

## Required Behaviour
The application shall:
1. Start audio capture.
2. Send audio to the speech recognizer.
3. Receive SpeechResult.
4. Display recognized text.

Example:
Listening...

User speaks:
Hello SpeechBuddy

Console output:
Hello SpeechBuddy

## Constraints
- Console only
- No GUI
- No active window typing
- No hotkeys

## Acceptance Criteria
- Console application starts successfully
- Recognized text appears in console
- Solution compiles successfully

## Out Of Scope
- Avalonia UI
- System tray
- Text injection
- Multiple recognizers