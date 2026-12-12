# Contributing to DWSIM

Pull requests are welcome. This file lists what a change has to do so that it fits the rest of DWSIM. The
same rules hold for an extension, a plugin or a custom unit operation that you write outside this repository.

## Texts and translations

DWSIM runs in several languages, and its texts come from gettext catalogs in `locales/`. If your change adds
or changes a text that the user sees (a label, a button, a menu, a tooltip, a column header, a message in the
log, an error), follow these rules. `locales/README.md` explains the catalogs and the tool in full.

1. **English in the code:** Write the text in English. The English text is the key of the catalogs, so the
   text doesn't need a name of its own.
2. **Texts set in the code go through `L10n.T`:** `label.Text = L10n.T("Anderson Depth")`. The extractor
   also reads the AXAML files, the WinForms designer files and a literal assigned to a text property in a
   statement of its own (`label.Text = "Depth"`), but it doesn't read the literals of an object initializer
   (`New Label With {.Text = "Depth"}`). If you use `L10n.T` for every text that the code sets, you don't
   have to remember which forms the extractor reads.
3. **Whole sentences with placeholders:** Pass the values as placeholders of one text, as in
   `L10n.T("{0}: the column did not converge ({1}).", tag, ex.Message)`. If you build the sentence by
   concatenation or with `$"..."`, the extractor leaves it out, and a translator can't put the words in the
   order of their language. For a count, use `L10n.N("One file", "{0} files", n, n)`.
4. **The user's data stays as it is:** Don't pass tags, compound names, file names or numbers through
   `L10n.T`. If a control shows the user's data with a text that the catalogs may also carry, mark it with
   `UiTranslator.NoTranslate` (Avalonia) or `WinFormsTranslator.NoTranslate` (classic).
5. **A note for the translator:** If a text can be read in more than one way, put a comment that starts with
   `L10n:` on its line or on the line above it, for example `// L10n: the verb, not the noun`.
6. **Update the templates:** Run the tool from the root of the repository and commit what it changes in
   `locales/`:

   ```
   dotnet run --project tools/DWSIM.L10n -- extract
   dotnet run --project tools/DWSIM.L10n -- merge
   ```

   The `translations` workflow runs `extract --check` on every pull request that touches the sources, and it
   fails when a template lacks a text of the sources. You don't have to translate the new texts. The
   translators fill in the catalogs, and until then DWSIM shows the English text.

### Extensions

An extension that lives outside this repository keeps its own catalogs:

- Reference `DWSIM.Localization` and write the texts as above.
- Keep an `l10n.json` of your own (start from `locales/l10n.json`) with one domain named after the extension,
  and run the tool with `--config <your l10n.json>` to write `locales/templates/<domain>.pot` and
  `locales/<language>/<domain>.po`. If your code creates its controls through functions of its own
  (`Number("Caption", ...)`, `Choice("Mode", options)`), list them in `calls` (and the arguments that hold
  lists of texts in `listArgs`), so that the extractor finds their texts. The extractor reads C# and VB.
- Install the catalogs in a `locales` folder that DWSIM reads by itself, without any code in the extension:
  `unitops\locales` or `extenders\locales` next to DWSIM, a folder one level below them
  (`unitops\<Vendor>\locales`), or `extenders\<Vendor>\locales` in the user's configuration folder. DWSIM
  loads unit operations only from the root of `unitops`, so the DLLs stay there and the vendor's folder holds
  only its catalogs. Several extensions share these folders, so each one ships only the files of its own
  domain, and the name of the file is the domain: prefix it with your name (`pt-BR\<Vendor>.<Extension>.po`)
  so that two vendors don't overwrite each other. Ship `templates\<domain>.pot` too: the pseudo-language
  `qps` is built from the templates.
- A catalog folder anywhere else is added with `L10n.AddFolder(<folder>)` when the extension loads, before it
  shows its first text.
- DWSIM reads the extensions' catalogs before its own. If an extension translates a text that DWSIM's catalogs
  also translate ("Pressure", "Tolerance"), DWSIM's translation is the one shown, everywhere. An extension's
  catalogs add the texts that DWSIM doesn't have, and they can't change the ones it has.

### What is a key and what is shown

A plug-in returns its texts in English, and some of them are keys that DWSIM and the user's simulations read
back. Translate only the text that is shown:

- **The property names (the IDs that `GetProperties` returns):** They are keys. Adjust, Specification,
  Sensitivity Analysis, Optimization, the spreadsheet, the scripts and the saved simulations refer to a
  property by its ID, so the ID stays in English and never goes through `L10n.T`. DWSIM shows a property
  through `GetTranslatedString`, which translates an ID that the catalogs carry, so give your properties
  readable English IDs ("Pressure drop", not "DP_1") and put them in your catalogs.
- **The name and the description of the unit operation (`GetDisplayName`, `GetDisplayDescription`):** Return
  them in English. The palette creates the object by its name, and it shows the translation of the name and
  of the description.
- **The names of the connection ports:** Keep them in English. The editors show them in controls that DWSIM
  translates when the window loads.
- **The captions, notes and options of the editors:** Write them in English in the code. `UiTranslator`
  (Avalonia) and `WinFormsTranslator` (classic) replace a text that the catalogs carry when the window loads.
  They leave text boxes, the cells of grids and the items of lists alone, because those hold the user's
  data. If every option of a drop-down list is in the catalogs, the list shows the options translated while
  its items stay in English, so read the choice with `SelectedItem` or `SelectedIndex`, never with `Text`.
- **The report (`GetReport`) and the messages of `Calculate` (exceptions, `FlowSheet.ShowMessage`):** DWSIM
  shows them as they come, so the plug-in translates them where it builds them. Don't translate a text that
  your code compares, parses or saves.

### Plug-ins that also run in DWSIM 10

DWSIM 10 doesn't ship `DWSIM.Localization`, so a plug-in that references it doesn't load there. A plug-in
that must run in both versions can still be translated in DWSIM 11 without that reference:

1. Translate the texts that the code builds through the flowsheet, then fill in the values:
   `String.Format(CultureInfo.CurrentCulture, FlowSheet.GetTranslatedString("{0}: the pressure drop is too high ({1} bar)."), Name, dp)`.
   DWSIM 11 translates an English text that isn't one of its own keys, and DWSIM 10 gives the text back as it
   is. Don't use a text that is also a key of DWSIM's old resources (a single word such as "Pressure"),
   because DWSIM 10 gives back its own text for it. This path doesn't have plural forms.
2. Install the catalogs in one of the plug-in folders that DWSIM reads by itself (the section "Extensions"):
   DWSIM 11 reads them, and DWSIM 10 doesn't look for them. Only a catalog folder elsewhere needs to be
   registered, by reflection when the plug-in loads, so that DWSIM 10 skips the call:

   ```csharp
   var folder = Path.Combine(Path.GetDirectoryName(typeof(MyUnitOperation).Assembly.Location), "locales");
   Type.GetType("DWSIM.Localization.L10n, DWSIM.Localization")?.GetMethod("AddFolder")?.Invoke(null, new object[] { folder });
   ```

3. Add `{ "name": "GetTranslatedString" }` to `calls` in your `l10n.json`, so that the extractor finds those
   texts.

The windows, the palette and the property names don't need step 1: once the catalogs are registered, DWSIM 11
translates them.
