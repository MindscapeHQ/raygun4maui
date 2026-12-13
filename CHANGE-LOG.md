# Full Change Log for Raygun4Maui package

### v4.0.0
- #22 - Depend on `Raygun4Net.NetCore.Common` instead of `Raygun4Net.NetCore`, matching the other Raygun4Net providers
- **Breaking:** `RaygunMauiClient` now extends `RaygunClientBase` instead of the `Raygun4Net.NetCore` `RaygunClient`
- **Breaking:** `Raygun4MauiSettings` now extends `RaygunSettingsBase`; the nested `RaygunSettings` property is removed
  - Configuration moves up a level: `Raygun4MauiSettings:RaygunSettings:ApiKey` becomes `Raygun4MauiSettings:ApiKey`
  - `AddRaygun` throws an `InvalidOperationException` at startup if the old `Raygun4MauiSettings:RaygunSettings` section is still present
  - Code moves up a level: `options.RaygunSettings.ApiKey` becomes `options.ApiKey`
- **Breaking:** The built-in `ILogger` provider is removed, along with `RaygunLoggerConfiguration` and the `Raygun4Net.RaygunLogger` and `Raygun4Net.BuildPlatforms` namespaces
  - To keep sending logs to Raygun, add `Mindscape.Raygun4Net.Extensions.Logging` and call `builder.Logging.AddRaygunLogger()`
  - `AddRaygun` throws an `InvalidOperationException` at startup if the old `Raygun4MauiSettings:RaygunLoggerConfiguration` section is still present
  - The built-in logger replaced logged exceptions with a new exception holding only the log message, so their type and stack trace were lost; `Extensions.Logging` sends the original exception
  - `Extensions.Logging` only sends log entries that carry an exception by default; set `OnlyLogExceptions = false` to also send entries without one
  - Raygun4Maui no longer registers a logger on its own, so apps that send `ILogger` logs through Serilog's Raygun sink no longer report each error twice
- `RaygunMauiClient` is registered with the service provider as `RaygunClientBase` as well, so packages built on it share the same client
- **Breaking:** `RaygunMauiOfflineStore` now extends `OfflineStoreBase` directly; `FileSystemCrashReportStore` is part of `Raygun4Net.NetCore` and is no longer available through Raygun4Maui
  - Crash reports saved offline by earlier versions are still found and sent, as the storage location and file format are unchanged
  - `RaygunMauiOfflineStore` keeps `CrashReportStoreEntry` for Native AOT, the same fix as `FileSystemCrashReportStore` in `Raygun4Net.NetCore` `11.2.9`
- **Breaking:** Raygun4Maui no longer brings in `Raygun4Net.NetCore`; apps that use its types directly must reference `Mindscape.Raygun4Net.NetCore` themselves
- `Serilog.Sinks.Raygun` users should update to `8.2.0` or later
  - `8.2.0` resolves `Raygun4Net.NetCore` `11.1.0` next to `Raygun4Net.NetCore.Common` `11.2.9`, which is compatible
  - Older sinks resolve to `Raygun4Net.NetCore` `8.0.0-pre-1`
- Version bump to `Raygun4Net.NetCore.Common v11.2.9`
  - Fixes a hang in `Build()` when a user provider or message builder depends on `ILogger<T>` and the app calls `AddRaygunLogger`
  - Use `Mindscape.Raygun4Net.Extensions.Logging` `11.2.8` or later, which fixes a hang of the UI thread when `LogCritical` is called and a message builder awaits

### v3.0.1
- Fix: #45 - `FileLoadException` when the app uses `Raygun4Net.NetCore` 11.2.2 or later
  - Raygun4Net 11.2.1 was the only release stamped with AssemblyVersion `11.2.1.0`; all later 11.2.x releases ship `11.2.0.0`
- Version bump to `Raygun4Net.NetCore v11.2.6`
  - Fixes `maxWorkers` not being respected in `ThrottledBackgroundMessageProcessor`
  - Improves thread safety in `ThrottledBackgroundMessageProcessor`
  - Adds `DynamicDependency` declarations to preserve types under trimming on iOS, MacCatalyst, Android and Windows

### v3.0.0
- Migrate to .NET 10
- **Breaking:** iOS and MacCatalyst minimum platform raised to `15.0` (was `14.2` and `14.0` respectively)
- Centralize NuGet package versioning across `Raygun4Maui` and `Raygun4Maui.Platform`
  - Both packages now release in lockstep; `Raygun4Maui.Platform` jumps from `1.1.0` to `3.0.0` to match
  - **Breaking:** consumers with a version pin in the `[1.x, 2.x)` range on `Raygun4Maui.Platform` will need to update manually

### v2.4.0
- Generate dSYM for `RaygunNetworkMonitor`

### v2.3.0
- Add app versioning reporting

### v2.2.3
- Raise min log level to `Error` for the Raygun4Maui ILogger
  - This is to prevent spamming of irrelevant log to Raygun

### 2.2.2
- Fix Attempting to JIT compile method while in AOT only mode for Swizzled Apple Native Timings

### 2.2.1
* Bump to v11.1.2 of Raygun4Net and add example of UnobservedTaskException
  * UnobservedTaskException is now automatically unwrapped if there is only one exception in the AggregateException
  * UnobservedTaskExceptions are now tagged as UnobservedTaskException instead of UnhandledException

### v2.2.0
- Version bump to `Raygun4Net.NetCore v11.1.0`
  - Implements dynamic thread allocation when error spikes occurs
    - Fixes static thread allocation which caused performance issues on .NET Core and MAUI apps
  - Removes errors stuck in a 4xx loop when stored in the offline storage 
    - Edge case allowed for errors that should have been 4xx to put into offline storage and infinitely loop
    - Large errors would also make concurrent GC heap freed messages in the console

### v2.1.2
- Version bump to `Raygun4Net.NetCore v11.0.3`
  - Fixes the null signature issue when Debug Symbols are set to None and the application is built in Release mode.

### v2.1.1
- Version bump to `Raygun4Net.NetCore v11.0.1`
  - This marks the synchronous `Send()` methods as `Obsolete` which can cause deadlocks in MAUI if sending on the UI Thread
- Added support for reading PDB debug information from Android Assembly Store
  - This completes the portable pdb support for MAUI, and Android targets are fully compatible
- Introduce dependency on `K4os.Compression.LZ4@1.3.8` for Android
  - This is to support decompression of LZ4 binaries in the Assembly Blob Store

### v2.1.0
- Version bump to `Raygun4Net.NetCore v11.0.0`
- Added support for capturing debug information for PDB symbolication
  - This is automatically captured for supported platforms
  - Currently, there is limited Android support, due to the changes with single file assembly stores
- Added support for storing crash reports offline when exceptions fail to send to the Raygun API
  - See [README.md](https://github.com/MindscapeHQ/raygun4maui/blob/master/README.md#offline-storage) for more information and usage documentation

### v2.0.1
Version bump to Raygun4Net.NetCore v10.1.2
- Fix issue where uncaught exceptions could sometimes not be reported to Raygun
  - See: https://github.com/MindscapeHQ/raygun4net/pull/529
  - Keeps a strong reference to the `OnApplicationUnhandledException` delegate in the client so that reference is alive as long as the client is

### v2.0.0
Adds support for Real User Monitoring (RUM) for Windows, Android, iOS, and MacCatalyst

#### Implemented RUM Features:
- Page Tracking
- Page Load Times
  - Time between PageDisappearing and PageAppearing 
- Session Tracking
- Custom Timings
- Native iOS Timings
  - iOS/MacCatalyst specific
- Network Timings
  - See [README.md](https://github.com/MindscapeHQ/raygun4maui/blob/master/README.md) for support information

#### Provider Changes
- `Raygun4MauiSettings` no longer inherits from `RaygunLoggerConfiguration`
  - `RaygunSettings` and `RaygunLoggerConfiguration` are now child elements
  - `RaygunLoggerConfiguration` no longer inherits `RaygunSettings`
- Changes `.AddRaygun4Maui` to `.AddRaygun`
  - Introduces `appsettings.json` style configuration options
  - Adds overload for `appsettings.json` configuration method with an `Action<Raygun4MauiSettings>` to change settings at runtime
  - Keeps overload for `.AddRaygun(Raygun4MauiSettings)` - other two are more recommended
- Adds more configuration options for RUM features
  - `IgnoredViews` a list of views to ignore when tracking
  - `IgnoredUrls` a list of URLs to ignore when tracking
  - `RumApiEndpoint` endpoint to where the RUM data is sent
  - `EnableRealUserMonitoring` to enable RUM - defaults to `false`
  - `RumFeatureFlags` a enum flag to enable specific RUM features, (e.g. RumFeatures.Page | RumFeatures.Network)
- Adds `Raygun4MauiSettings` to service provider for DI dependent services to edit it
- Includes fixes from Raygun4Maui 1.4.1 and 1.4.2 
  - 1.4.1
    - Fixes Android native crash due to concurrent access to environment information
  - 1.4.2 
    - Fixes issues on iOS when sending a crash report on another thread
    - Fixes Android crash when ILogger is spammed with logs/errors
- Minor version bump for Raygun4Net.NetCore to 8.2.0
  - Raygun4Net.NetCore now handles the unhandled exceptions
  - Introduces `ThrottledBackgroundMessageProcessor`
- Major version bump for Raygun4Net.NetCore to v10.0.0 see [changes](https://github.com/MindscapeHQ/raygun4net/blob/master/CHANGE-LOG.md)
  - Brings in IRaygunUserProvider which we wrap in an abstract class called RaygunMauiUserProvider
  - Obsoletes `User` and `UserInfo` in the Raygun client
    - `User` and `UserInfo` are no longer supported in Raygun4Maui
  - Fixes uninstantiated fields in Raygun message causing null pointers
  - Fixes situations where Raygun client settings did not reflect the `RaygunSettings` object
- Minor version bump for Raygun4Net.NetCore v10.1.0
  - Allows environment variables to be included in the crash report see [changes](https://github.com/MindscapeHQ/raygun4net/pull/523)


### v1.4.2
- Fixed issue with SendInBackground where environment variables are collected on the wrong thread causing it to fail silently

### v1.4.1
- Fixed issue with resource locking of device environment information on Android causing app to crash

### v1.4.0
- Dependency update to Raygun4Net 8.0.0

### v1.3.0
- Dependency update to Raygun4Net 7.1.0
