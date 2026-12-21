# Browser Controls for ego lite

A [Logi Options+](https://www.logitech.com/software/logi-options-plus.html) plugin that adds
browser actions for ego lite, a Chromium-based browser, on macOS. Put them on
the Actions Ring of an MX Master 4, or on any other device Options+ lets you assign plugin
actions to.

The Chrome plugin that ships with Options+ only attaches to Google Chrome. This plugin attaches
to ego lite instead, so the Actions Ring switches to your ego lite profile when the browser is in
front.

## Actions

| Group | Action | What it sends |
|---|---|---|
| Tabs and Windows | New Tab | ⌘T |
| | Close Tab | ⌘W |
| | Reopen Closed Tab | ⇧⌘T |
| | Next Tab / Previous Tab | ⌃Tab / ⌃⇧Tab |
| | New Window | ⌘N |
| | New Incognito Window | ⇧⌘N |
| | Switch Tab (dial) | ⌃Tab / ⌃⇧Tab per step |
| Navigation | Back / Forward | ⌘[ / ⌘] |
| | Reload | ⌘R |
| | Hard Reload | ⇧⌘R |
| | Focus Address Bar | ⌘L |
| | Back and Forward (dial) | ⌘[ / ⌘] per step |
| | Open URL | Opens the address you type in the action's settings |
| Page | Find in Page | ⌘F |
| | Print Page | ⌘P |
| | Save Page | ⌘S |
| | Zoom In / Zoom Out / Reset Zoom | ⌘= / ⌘- / ⌘0 |
| | Zoom (dial, press to reset) | ⌘= / ⌘- per step |
| | Full Screen | ⌃⌘F |
| Bookmarks and History | Bookmark Tab | ⌘D |
| | Bookmarks Bar | ⇧⌘B |
| | Bookmark Manager | ⌥⌘B |
| | History | ⌘Y |
| | Downloads | ⇧⌘J |
| | Clear Browsing Data | ⇧⌘⌫ |
| Tools | Developer Tools | ⌥⌘I |
| | JavaScript Console | ⌥⌘J |
| | View Source | ⌥⌘U |
| | Settings | ⌘, |
| Open Profile Window | One action per ego lite profile | Opens a new window with that profile |

Most actions press ego lite's own keyboard shortcut, so they act on the ego lite window that is
in front. Open URL and Open Profile Window start ego lite through macOS and also work when
another app is in front.

The profile list is read when the plugin loads. After you add or rename a profile in ego lite,
restart Logi Plugin Service (Options+ settings) to see the change.

## Requirements

- macOS
- Logi Options+ with Logi Plugin Service 6.4 or later
- ego lite

## Install

Download the `.lplug4` file from the
[releases page](https://github.com/SeyoungCho/logi-ego-lite-plugin/releases) and open it. Logi
Plugin Service installs it and the actions appear in Options+ under the installed plugins.

A plugin that does not come from the Logi Marketplace is not loaded until you approve it. In
Options+, open the Actions Ring customization, open the plugin's menu in the list of installed
plugins, choose its settings and approve it there.

If you already added ego lite to Options+ as a custom application, remove that entry so the
plugin's own ego lite profile is the one that becomes active.

## Build from source

The toolchain is pinned with [mise](https://mise.jdx.dev).

```sh
mise install            # .NET SDK 10
mise exec -- dotnet tool restore
mise exec -- dotnet build -c Debug
```

A Debug build writes a `.link` file into the Logi Plugin Service `Plugins` folder and asks the
service to reload the plugin, so the build output is what Options+ runs.

To make a package:

```sh
mise exec -- dotnet build -c Release
mise exec -- dotnet logiplugintool pack ./bin/Release ./EgoLite_1_0_0.lplug4
mise exec -- dotnet logiplugintool verify ./EgoLite_1_0_0.lplug4
```

### Layout

- `src/Actions` — the actions, grouped by category. `ShortcutCommand` is the base class for an
  action that sends one keyboard shortcut.
- `src/Helpers` — starting ego lite and reading its profile list.
- `src/package` — files copied into the plugin package: metadata, action icons, the Korean
  translation.
- `assets/plugin-icon.svg` — source of `src/package/metadata/Icon256x256.png`.
- `assets/action-icons` — the action icons as line drawings. Options+ fills every shape of an
  icon, so the package holds filled outlines made from them:

  ```sh
  mise exec -- dotnet run tools/outline-icons.cs -- assets/action-icons src/package/actionicons
  ```

- `local/Icon256x256.png` — optional and not in the repository. When the file exists, a Debug
  build shows it as the plugin icon on your own computer. A Release build never uses it.

Logi Plugin Service asks for approval again whenever the content of an unverified plugin
changes, so expect to approve the plugin after each build that changes it.

## Privacy

The plugin collects nothing and makes no network connections. It reads the directory and name of
each profile from ego lite's `Local State` file on your computer to build the profile list.

## License

[MIT](LICENSE). See also the [end user license agreement](EULA.md).

This is an independent project. It is not affiliated with or endorsed by the makers of ego lite
or by Logitech.
