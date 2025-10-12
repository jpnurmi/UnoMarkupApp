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

Tests (AI-generated with focus on coverage, not test quality :smile:)
- Unit tests: [`UnoMarkupApp.Tests`](https://github.com/jpnurmi/UnoMarkupApp/tree/main/UnoMarkupApp.Tests) + [CI](https://github.com/jpnurmi/UnoMarkupApp/blob/ef42703da288ed373b086b6a7866cb01d2044922/.github/workflows/ci.yml#L40-L77)
- Runtime tests: [`UnoMarkupApp.RuntimeTests`](https://github.com/jpnurmi/UnoMarkupApp/tree/main/UnoMarkupApp.RuntimeTests) + [Host](https://github.com/jpnurmi/UnoMarkupApp/tree/main/UnoMarkupApp.RuntimeTests.Host) + [CI](https://github.com/jpnurmi/UnoMarkupApp/blob/ef42703da288ed373b086b6a7866cb01d2044922/.github/workflows/ci.yml#L124-L168)
- UI tests: [`UnoMarkupApp.UITests`](https://github.com/jpnurmi/UnoMarkupApp/tree/main/UnoMarkupApp.UITests) + [CI](https://github.com/jpnurmi/UnoMarkupApp/blob/ef42703da288ed373b086b6a7866cb01d2044922/.github/workflows/ci.yml#L79-L114) (WASM)

> [!NOTE]
> Coverlet 6.0.x fails to collect coverage for [binding expressions](https://platform.uno/docs/articles/external/uno.extensions/doc/Reference/Markup/Binding101.html) using the convenience syntax.
>
> ```csharp
> new Control()
>   .Foo(() => vm.Foo) // ❌
>   .Bar(x => x.Binding(() => vm.Bar)) // ✅
> ```
>
> <details><summary>Example</summary>
> 
> ```diff
> diff --git a/UnoMarkupApp/Presentation/MainPage.cs b/UnoMarkupApp/Presentation/MainPage.cs
> index 66759b5..1e402ef 100644
> --- a/UnoMarkupApp/Presentation/MainPage.cs
> +++ b/UnoMarkupApp/Presentation/MainPage.cs
> @@ -11,7 +11,7 @@ public sealed partial class MainPage : Page
>                  .RowDefinitions("Auto,*")
>                  .Children(
>                      new TextBlock()
> -                        .Text(() => vm.Title)
> +                        .Text(x => x.Binding(() => vm.Title))
>                          .HorizontalAlignment(HorizontalAlignment.Center),
>                      new StackPanel()
>                          .Grid(row: 1)
> @@ -25,7 +25,7 @@ public sealed partial class MainPage : Page
>                              new Button()
>                                  .Content("Go to Second Page")
>                                  .AutomationProperties(automationId: "SecondPageButton")
> -                                .Command(() => vm.GoToSecond)
> +                                .Command(x => x.Binding(() => vm.GoToSecond))
>                                  ))));
>      }
> 
> diff --git a/UnoMarkupApp/Presentation/SecondPage.cs b/UnoMarkupApp/Presentation/SecondPage.cs
> index 624068d..1ad95f5 100644
> --- a/UnoMarkupApp/Presentation/SecondPage.cs
> +++ b/UnoMarkupApp/Presentation/SecondPage.cs
> @@ -12,7 +12,7 @@ public sealed partial class SecondPage : Page
>                      .Text("Second Page")
>                      .HorizontalAlignment(HorizontalAlignment.Center),
>                  new TextBlock()
> -                    .Text(() => vm.Entity.Name)
> +                    .Text(x => x.Binding(() => vm.Entity.Name))
>                      .HorizontalAlignment(HorizontalAlignment.Center)
>                      .VerticalAlignment(VerticalAlignment.Center))));
>      }
> ```
>
> Codecov: [+2.44%](https://app.codecov.io/gh/jpnurmi/UnoMarkupApp/commit/ef42703da288ed373b086b6a7866cb01d2044922)
> </details>
