# Transliteration Roadmap

This document outlines the planned delivery phases for the transliteration platform.

## Phase 1 - Uni-directional transliteration into Babylonian and Phoenician

### Goal
Deliver stable one-way transliteration from Latin input into Babylonian and Phoenician script output.

### Scope
- Accept Latin-based input as the authoring format.
- Convert supported syllables, phonemes, and lexical units into Babylonian output.
- Convert supported syllables, phonemes, and lexical units into Phoenician output.
- Establish consistent normalization rules for punctuation, spacing, and unsupported symbols.
- Define test coverage for known mappings and edge cases.

### Key work items
- Harden Babylonian transliteration dictionaries and lookup flow.
- Harden Phoenician transliteration dictionaries and lookup flow.
- Standardize input cleaning and syllable segmentation.
- Add regression tests for dictionary collisions, spacing rules, and symbol handling.
- Ensure the UI can clearly select output script and display transliterated text.

### Exit criteria
- Babylonian transliteration works reliably for supported inputs.
- Phoenician transliteration works reliably for supported inputs.
- Unsupported inputs fail predictably or degrade gracefully.
- Automated tests cover the core transliteration paths.

## Phase 2 - Audio synthesis

### Goal
Add audio generation so transliterated or normalized text can be spoken or synthesized.

### Scope
- Generate speech or synthesized pronunciation from normalized text.
- Support playback for the target linguistic forms already handled by the application.
- Integrate synthesis controls into the UI.
- Support basic effects, timing, and output shaping where needed.

### Key work items
- Build or refine synthesizer services in `Audio/Synthesizers/`.
- Define the pronunciation input format expected by synthesizers.
- Connect transliteration output to the audio pipeline.
- Add controls for playback, stopping, and possible export.
- Add tests for effect processing and basic audio generation behavior.

### Exit criteria
- Users can synthesize audio from supported text flows.
- Audio generation is stable in the desktop app.
- Synthesizer behavior is testable and documented.

## Phase 3 - Bidirectional transliteration, with Latin as an intermediary translation layer

### Goal
Enable transliteration both into and out of supported scripts by using Latin as the normalization and interchange layer.

### Scope
- Treat Latin as the canonical intermediary representation.
- Support script-to-Latin conversion for supported scripts.
- Support Latin-to-script conversion using the same normalized representation.
- Reduce duplication by reusing shared normalization, tokenization, and syllable logic.

### Key work items
- Define a canonical Latin intermediary format.
- Refactor transliterators so forward and reverse conversion share the same rules where possible.
- Add validation to ensure round-trip behavior is deterministic for supported inputs.
- Document where transliteration is lossy versus reversible.
- Expand tests to include round-trip and cross-script scenarios.

### Exit criteria
- Supported scripts can transliterate to Latin and back with known behavior.
- Shared Latin normalization rules are documented and enforced.
- Round-trip tests identify reversible and non-reversible cases clearly.

## Phase 4 - Mixing multiple scripts

### Goal
Support inputs and outputs that combine multiple writing systems in a single workflow.

### Scope
- Allow text containing more than one script in the same input.
- Detect or route segments to the correct transliteration strategy.
- Preserve delimiters, boundaries, and intentional formatting.
- Support mixed-script rendering and, where practical, mixed-script audio workflows.

### Key work items
- Define a segment model for multi-script input.
- Add strategy selection rules for mixed-script processing.
- Support inline script switching in the UI and processing pipeline.
- Preserve whitespace, punctuation, and separators consistently across script boundaries.
- Add tests for mixed-script phrases, partial conversions, and boundary edge cases.

### Exit criteria
- The application can process mixed-script input without corrupting boundaries.
- Output remains readable, deterministic, and script-aware.
- Mixed-script scenarios are covered by automated tests.

## Cross-phase concerns

These concerns apply across all phases:
- Dictionary quality and collision handling.
- Unicode correctness.
- Whitespace and punctuation normalization.
- Test coverage and regression protection.
- UI clarity for selecting source and target scripts.
- Documentation of supported versus unsupported linguistic forms.

