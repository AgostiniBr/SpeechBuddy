# AI Instructions

This repository is designed to be maintained by both humans and AI assistants.

Every AI assistant working on this project must read this file before proposing changes.

## Project Mission

SpeechBuddy is an open source offline speech-to-text application focused on:

- Privacy
- Simplicity
- Cross-platform compatibility
- Low resource consumption

## Non-Negotiable Rules

### Rule 1 - Offline First

All speech recognition features must work without internet access.

### Rule 2 - No Accounts

The application must never require user registration.

### Rule 3 - No Paid Services

The application must never depend on paid APIs, subscriptions, tokens, credits or usage-based billing.

### Rule 4 - Privacy First

User audio, transcripts and configuration data must remain local whenever possible.

### Rule 5 - Cross Platform

Any feature must be evaluated for:

- Windows
- Linux
- macOS

### Rule 6 - Simplicity

Prefer the simplest solution that satisfies the requirement.

### Rule 7 - Build Before Merge

No commit may be merged to main unless the solution builds successfully.

### Rule 8 - Respect The Mission

No proposal may introduce a dependency that violates the original mission of the project.

Examples of rejected proposals:

- Cloud speech recognition
- Account creation
- Subscription plans
- Telemetry without consent
- Mandatory internet connection

## Development Philosophy

- Offline First
- Privacy First
- Open Source
- Cross Platform
- Low Resource Consumption

If any proposal conflicts with these principles, reject the proposal.

## Specification Driven Development

Features must not be implemented without a specification.

Implementation flow:

1. Create or update specification.
2. Review specification.
3. Implement code.
4. Validate build.
5. Commit.

Code should follow specification, not assumptions.

## Specification Status Management

AI assistants must not automatically change specification status.

Suggested workflow:

Draft
→ Planned
→ In Progress
→ Implemented
→ Validated

Status transitions:

Planned → In Progress
Allowed when implementation work starts.

In Progress → Implemented
Allowed only after code generation is complete.

Implemented → Validated
Allowed only after:

- Solution builds successfully
- Acceptance criteria are satisfied
- Human approval is provided

AI assistants may recommend status changes but must not apply them automatically without approval.