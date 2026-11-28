# Architectural Decisions

## 2026-11-28

### Initial Project Structure

Decision:

Use separate projects for:

- Core
- Infrastructure
- Platform
- Presentation

Reason:

Maintain clear separation of responsibilities.

---

## 2026-11-28

### Project Philosophy

Decision:

Adopt an Offline First architecture.

Reason:

Guarantee user privacy and remove dependency on external services.

---

## 2026-11-28

## Repository Reorganization

Decision:

Move the solution file to the repository root and place all source projects under the src directory.

Reason:

Improve discoverability for contributors, AI assistants and development tools.

Benefits:

- More common open source structure
- Better compatibility with AI agents
- Simpler navigation
- Clear separation between source code and documentation

---

## 2026-11-28

## Documentation Validation

Decision:

Validate project documentation using AI assistants before starting implementation.

Reason:

Ensure documentation is discoverable, consistent and usable by both humans and AI tools.

Results:

- Detected framework version inconsistency (.NET 8 vs .NET 9)
- Detected documentation path inconsistency (spec vs specs)

Outcome:

Documentation corrected before implementation phase.

---

## 2026-11-28

### Async Operations Cancellation

Decision:

All asynchronous contracts should support CancellationToken.

Reason:

Improve cancellation support, testing, and application shutdown behavior.