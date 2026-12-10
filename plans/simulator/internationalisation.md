[↑ Plans](README.md)

---

# Internationalisation

*Stub.* English and Spanish from the start, switchable without a reload. Terms are in the [glossary](glossary.md). Translation keys, Spanish role names and number formats were decided on 2026-11-11 ([gaps 39 to 42](gaps-decided.md#internationalisation)).

## Rules

- **No text in code or data.** Every string on screen comes from a language file by key: `ui.panel.workers`, `role.shoemaker`, `prod.upper-leather`.
- **Scenario files hold keys, not names.** A scenario made by a user can carry its own names per language. People's names, and units' proper names, are not translated.
- **Messages use ICU MessageFormat**, so a sentence can vary by number: `{count, plural, one {# pair} other {# pairs}}`.
- **Numbers and dates** are formatted for the current language, by .NET's cultures in the console app and by the browser's `Intl` in a later web view: 3.18 in English, 3,18 in Spanish; 9 November 2026 / 9 de noviembre de 2026.
- **Units of measure are metric** in every language ([gap 23](gaps-decided.md#the-data)). A US customary display layer may come later: it converts only what is shown, never what is stored.
- English is British (`en-GB`). *To decide:* which Spanish (`es-ES`, or a Latin American variety).

## Job titles

The model holds no gender ([gap 31](gaps-decided.md#the-data)), but Spanish job titles have one (*zapatero* / *zapatera*). So in Spanish a role is named by its trade or activity, not by the person: *Zapatería*, *Docencia*, *Cuidado infantil*. Sentences about a person avoid the job noun ("Ana · Zapatería · corte", "trabaja en el corte"). The labels are in the [glossary](glossary.md#roles).

## Layout

- Spanish runs about a quarter longer than English. Panels must allow it; no fixed-width buttons.
- No text inside images or map sprites.
- Use logical CSS properties (start/end, not left/right), so a right-to-left language could be added later.

## Tooling

- **In the console app** (C#, phases 1 to 5): the language files hold ICU MessageFormat, read with a .NET library for it (MessageFormat.NET, say; check it is maintained when work starts), so that a later web view can use the same files. The language is a command-line option.
- **In a later web view:** FormatJS, `react-intl` for the panels and `@formatjs/intl` for anything outside React ([Technology](technology.md#decision)). Its CLI extracts message keys and precompiles messages, so the browser does not download the ICU parser. The chosen language is remembered in the browser.
- A test fails the build if a key is missing in either language ([Testing](testing.md)).
- Pseudo-localisation (lengthened, accented text) to find untranslated strings and cramped layouts.

---

[↑ Plans](README.md)
