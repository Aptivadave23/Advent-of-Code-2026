# Repository Guidelines

## Project Structure & Module Organization

This repository is newly initialized and contains no source code, tests, or assets yet. Organize future Advent of Code solutions by day, keeping each solution, its input handling, and its tests easy to locate. Document any new directory layout in this guide as it becomes established.

## Build, Test, and Development Commands

No build system or development commands are configured yet. When adding a solution, document the commands needed to run it and its tests, including any required language version or dependencies. Keep setup reproducible and avoid relying on undocumented local configuration.

## Coding Style & Naming Conventions

Follow the conventions of the language and surrounding code once established. Use descriptive names and a consistent format within each solution. Prefer straightforward puzzle-solving code and avoid introducing dependencies unless they are needed.

## Testing Guidelines

No test framework or coverage requirement is currently configured. Add tests for nontrivial solution logic and include the puzzle's published examples where practical. Document how to run the tests alongside the solution; use clear test names that identify the behavior or example being checked.

## Commit & Pull Request Guidelines

Use Conventional Commits, such as `feat: add day 1 solution` or `docs: describe setup`. Include a clear body explaining substantive changes. Pull requests should describe the puzzle or change, summarize how it was verified, and link any relevant issue. Include screenshots only when a visual change makes them useful.

## Inputs and Secrets

Keep credentials, session cookies, and other secrets out of the repository. Check whether puzzle inputs may be shared before committing them; explain how to supply local inputs when they are excluded.
