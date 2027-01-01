# RotatingArtLauncher iOS — Runtime Probe

This branch contains an isolated proof-of-concept for testing the managed runtime requirements before attempting a Terraria/tModLoader port.

## Scope

- Build a minimal .NET iOS app in a macOS GitHub Actions runner.
- Check dynamic-code capability and Reflection.Emit behavior.
- Test loading a managed plugin assembly packaged with the app.
- Record results before integrating SDL, FNA3D, FAudio, or game code.

## Important

A successful app build does not prove that Terraria, tModLoader, or arbitrary mods will run on iOS. This probe is only a runtime feasibility test. The project still requires validation against the currently supported .NET SDK and Apple toolchain.

See `.github/workflows/ios-runtime-probe.yml` for the CI workflow.