# Copilot instructions

## Repository purpose

This repository implements an NMOS 6502 emulator in C# and will later add a
separate cross-platform desktop GUI for inspecting and running the emulator.
The CPU library must remain independent from all GUI code.

## Architecture

- Keep CPU behavior in `LA6502`.
- Use `IBus` for CPU memory access; do not add GUI or presentation dependencies
  to the CPU project.
- `Memory` is the default 64 KB bus implementation.
- Preserve NMOS 6502 behavior, including decimal-mode flag semantics, zero-page
  wrapping, the indirect `JMP ($xxFF)` page-wrap bug, stack wrapping, and
  documented cycle rules.
- Hardware interrupts are part of the CPU scope: IRQ is level-sensitive and
  masked by `I`, NMI is request-based and higher priority, and both use the
  documented vectors and seven-cycle entry sequence.
- Official opcodes are in `LA6502\Types.cs`; execution dispatch is in
  `LA6502\CPU.cs`. Keep opcode metadata and dispatch consistent.
- Undocumented opcodes are out of scope unless the completion plan is explicitly
  changed. Unsupported opcodes must fail deterministically rather than silently
  acting as NOPs.

## Testing and validation

- Run the full suite from the repository root:

  ```powershell
  dotnet test .\6502.sln --no-restore --verbosity minimal
  ```

- Windows Application Control may need to be disabled in the development
  environment for NUnit to load generated test assemblies.
- Add focused tests for every behavior introduced or fixed, including registers,
  flags, PC, SP, memory effects, cycles, wrapping, and bus access where
  applicable.
- Prefer existing NUnit patterns and keep tests grouped by instruction family
  or concern.
- Run `git diff --check` after edits.

## Change discipline

- Inspect existing code and tests before editing.
- Make surgical changes and preserve unrelated working-tree changes.
- Do not use destructive Git commands or create commits unless explicitly
  requested.
- Keep public APIs and the `IBus` boundary stable unless the change is required
  by the implementation plan.
- Avoid broad exception handling, silent fallbacks, and behavior that hides
  unsupported instructions.

## Completion plan

`CPU_COMPLETION_PLAN.md` is the source of truth for staged CPU completion.
After completing a meaningful stage:

1. Update its progress section and completion checklist accurately.
2. Record the exact validation command and passing test count.
3. Add remaining risks or known limitations instead of claiming completion
   based only on unit-test coverage.

The CPU must be completed and externally validated before starting the GUI.
The future GUI should be a separate project that uses public CPU APIs and
modular services for loading programs, run/pause/reset/single-step control,
register and flag inspection, memory inspection/editing, and cycle display.
