# UnoMarkupApp

[![CI](https://github.com/jpnurmi/UnoMarkupApp/actions/workflows/ci.yml/badge.svg)](https://github.com/jpnurmi/UnoMarkupApp/actions/workflows/ci.yml)
[![codecov](https://codecov.io/gh/jpnurmi/UnoMarkupApp/graph/badge.svg?token=DElqCDr5UM)](https://codecov.io/gh/jpnurmi/UnoMarkupApp)

[Uno Platform C# Markup](https://platform.uno/c-markup/) template app for setting up GitHub Actions CI
for unit, runtime, and UI tests with highest possible code coverage.

- https://platform.uno/docs/articles/uno-development/creating-ui-tests.html
- https://github.com/unoplatform/uno.ui.runtimetests.engine

```
dotnet new unoapp \
  -platforms desktop \
  -platforms wasm \
  -markup csharp \
  -di \
  -presentation mvvm \
  -nav regions \
  -tests unit \
  -tests ui \
  -ci github
```
