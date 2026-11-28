# Architecture

Current architecture follows a simplified Clean Architecture approach.

## Projects

### SpeechBuddy.Core

Contains:

- Business rules
- Interfaces
- Models
- Domain services

### SpeechBuddy.Infrastructure

Contains:

- Speech engines
- File access
- Logging
- Configuration

### SpeechBuddy.Platform

Contains:

- Operating system integrations
- Keyboard injection
- Global hotkeys

### SpeechBuddy.Console

Temporary console application used during development and testing.

Future:

### SpeechBuddy.UI

Cross-platform graphical interface.