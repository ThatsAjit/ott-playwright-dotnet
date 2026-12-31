# OTT Platform UI Automation (Playwright + C#, Reqnroll BDD, AI-assisted)

[![UI tests](https://github.com/ThatsAjit/ott-playwright-dotnet/actions/workflows/ui-tests.yml/badge.svg)](https://github.com/ThatsAjit/ott-playwright-dotnet/actions/workflows/ui-tests.yml)

Playwright / Reqnroll / NUnit framework (.NET 8) for a streaming (OTT) application: the **StreamBox** demo
at https://thatsajit.github.io/demo/ott/ (a static app published with this portfolio; its data lives in the
browser and every scenario opens it with `?reset=1`, so runs are independent and deterministic). Covers
catalogue search, genre/type filters and sorting, title details, My List, playback with saved progress
(Continue watching), the kids profile, and subscription plans that lock or unlock Premium titles.

The framework carries the same AI layer as [ai-assisted-playwright-dotnet](https://github.com/ThatsAjit/ai-assisted-playwright-dotnet),
built on the official Anthropic C# SDK: self-healing selectors (a broken selector plus the element's intent
and the live DOM go to Claude, the proposal is verified, cached and logged), failure triage attached to
the test results, and a scenario drafter that writes Gherkin from a plain-English requirement using only
existing steps. Without an `ANTHROPIC_API_KEY` it runs offline with heuristic fallbacks, so CI stays green.

Scenarios are written in Gherkin under `Features/`. Step definitions drive one page object (`StreamBoxPage`,
the app is a single page with tabs) and share a per-scenario `ScenarioState` through Reqnroll context
injection. Failed scenarios keep a Playwright trace, a screenshot and a triage note.

Matching frameworks for the OTT domain: `ott-selenium-java` and `ott-restassured-java`.

## Features and scenarios (41)

| Feature (tag) | Scenario |
|---|---|
| browse (`@browse`) | The catalogue lists every title, best rated first |
| browse | Searching by title or cast filters the catalogue |
| browse | Filtering by genre and type narrows the catalogue |
| browse | Sorting by newest puts the 2025 releases first |
| browse | A search with no matches shows an empty message |
| browse | Opening a title shows its details |
| browse | The kids profile only shows titles rated for all ages |
| watching (`@watching`) | Adding a title to My List shows it there |
| watching | Removing a title from My List empties it |
| watching | Stopping playback saves the position to Continue watching |
| watching | Finishing a title removes it from Continue watching |
| downloads (`@downloads`) | Downloads are not available on the Basic plan |
| downloads | The Standard plan allows two downloads and refuses a third |
| downloads | A download can be removed from the Downloads tab |
| downloads | A Premium title cannot be downloaded on the Standard plan |
| plans (`@plans`) | A Premium title is locked on the Basic plan |
| plans | Upgrading to Premium unlocks Premium titles |
| plans | Choosing the Standard plan does not unlock Premium titles |
| ai-assisted (`@ai`) | A search field whose locator no longer matches is healed or served from cache and the filter still works |
| ai-assisted | Two broken locators are healed while saving a title and opening the plans |
| ai-assisted | A healed locator is cached and reused instead of being healed again |
| details (`@details`) | The plans compare price, screens, picture quality and downloads |
| details | Only the current plan's button is disabled |
| details | A movie's details show its year, genre, age rating, plan, cast and running time |
| details | A series' details show the episode length and count |
| details | Catalogue cards summarise type, genre, year, rating and age |
| details | Sorting by title lists the catalogue from A to Z |
| details | Moving the position slider shows the percentage before saving |
| details | Resetting the demo restores the Basic plan and an empty My List |
| ratings (`@ratings`) | A title starts without a rating |
| ratings | Rating a title confirms it and shows the rating |
| ratings | The rating shows on the catalogue card |
| ratings | Rating again replaces the earlier rating |
| ratings | Clearing a rating returns the title to not rated |
| ratings | The Rated tab starts empty |
| ratings | The Rated tab lists rated titles, highest first, with the average |
| ratings | Sorting by my rating puts the titles I rated first |
| ratings | A locked Premium title cannot be rated |
| ratings | Upgrading to Premium lets a Premium title be rated |
| ratings | The kids profile only lists ratings of all-ages titles |
| ratings | Resetting the demo clears every rating |

NUnit runs scenarios alphabetically and the heal cache lives for the run, so the `@ai` assertions are
written to be order-independent (cache contents rather than counts where a selector is shared).

## Running

Requirements: .NET 8 SDK; Playwright browsers (`pwsh bin/Debug/net8.0/playwright.ps1 install chromium` after the first build).

```powershell
dotnet build; dotnet test
```

By tag, or with Claude:

```powershell
dotnet test --filter "TestCategory=plans"
$env:ANTHROPIC_API_KEY = "<your key>"; dotnet test --filter "TestCategory=ai"
```

| Setting | Env var | Default |
|---|---|---|
| Base URL, browser, headless, trace | `BASE_URL`, `BROWSER`, `HEADLESS`, `PW_TRACE` (`appsettings.json`) | demo URL, chromium, true, retain-on-failure |
| AI on/off, model | `AI_ENABLED`, `AI_MODEL` | on, `claude-opus-5-5` |

Artifacts under `bin/<config>/net8.0/test-artifacts/`: `ai/heals.json`, per-scenario heal logs and triage
notes, screenshots and traces on failure.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the suite on every push, passing the
`ANTHROPIC_API_KEY` secret when configured, and uploads the results and artifacts.

## Layout

```
StreamBoxTests.csproj            Playwright, Reqnroll.NUnit, NUnit, Anthropic
Support/AiAssistant.cs           Anthropic SDK wrapper, online/offline switch, usage summary
Support/SelfHealingLocators.cs   heal with Claude or heuristics, run cache, heals.json; DomSnapshot
Support/FailureTriage.cs         Markdown diagnosis of a failed scenario
Support/ScenarioDrafter.cs       requirement -> .feature using existing steps (Explicit NUnit test)
Support/Hooks.cs                 browser lifecycle, heal log, screenshot + trace + triage on failure
Support/ScenarioState.cs         per-scenario state and table helpers
Pages/StreamBoxPage.cs           catalogue, detail panel and player, My List, Continue watching, plans
Steps/                           StreamBoxSteps, AiSteps
Features/                        browse, watching, downloads, plans, ai-assisted
```
