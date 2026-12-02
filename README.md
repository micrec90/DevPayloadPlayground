# DevPayloadPlayground

> *"The JSON was definitely valid when I copied it out of Slack, and the token couldn't possibly be expired."*

A 100% client-side **JWT, JSON, Schema & Regex Playground** built with **Blazor WebAssembly**. Runs entirely in your browser so you can figure out why staging is broken without pasting sensitive tokens into a random server from 2014.

---

## What It Does

* **JWT Inspector:** Decodes headers, payloads, and `iat` / `nbf` / `exp` timestamps into readable UTC dates-so you have receipts when someone swears the token is still fresh.
* **JSON Formatter & Validator:** Prettifies, minifies, and points out the exact line where you forgot a closing brace or left a trailing comma.
* **JSON Schema Validator:** Verifies whether a payload actually follows the contract everyone agreed on and promptly ignored.
* **Regex Tester:** Live pattern matching, named/numbered capture groups, and a 500 ms timeout guard so catastrophic backtracking doesn't take your browser tab down with it.

---

## Why 100% Client-Side?

Everything runs locally in WebAssembly. Zero backend calls, zero telemetry, and zero chance I'm logging your tokens-mostly because I didn't build a backend and didn't want to pay for hosting.

---

## Under the Hood

* **.NET 10 / Blazor WebAssembly Standalone** - Client-side SPA in C#
* **`DevPayloadPlayground.Core`** - Pure C# parsing & validation services (`System.Text.Json`, `JsonSchema.Net`, `System.Text.RegularExpressions`) kept cleanly separate from UI markup
* **JS Interop (`IJSRuntime`)** - A tiny JavaScript bridge strictly for clipboard copying, because WebAssembly still isn't allowed to touch everything on its own
* **xUnit & bUnit** - Automated unit and component tests proving the UI works at least as reliably as your API does
* **GitHub Actions CI** - Builds and runs the test suite on every push so broken commits get caught immediately

---

## Running Locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/micrec90/DevPayloadPlayground.git
cd DevPayloadPlayground
dotnet run --project src/DevPayloadPlayground.Client
