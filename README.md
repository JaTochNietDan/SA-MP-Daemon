# SA-MP Daemon

A C# watchdog that monitored server_log.txt for PHP fatal errors. The original handler logged each error and restarted the server. A timer reset the failure counter every five seconds. The third failure within a timer interval stopped the restart loop.

Run without arguments for an offline replay. It tests the original detection expression against fictional log lines and illustrates restart decisions. The capture script displays the console output in a Windows preview window.

The historical process controller is opt-in via --live and a trusted executable path. It requires an existing server_log.txt and can terminate the process it launches. Only the offline replay was tested.

## Build

Open the solution in Visual Studio on Windows with the .NET desktop workload and .NET Framework 4.8 targeting pack. From a Developer PowerShell in the repository root run

    msbuild (Get-ChildItem *.sln).FullName /p:Configuration=Release

## Provenance

The first commit reconstructs selected source files using the 15 April 2014 modification time of Program.cs as the author date. The committer date records the 2026 recovery. The project file and offline preview were prepared during recovery. No original binaries are included.

MIT licence for the project code.

## Windows preview

![Console output from an offline replay with three sample PHP fatal errors.](docs/preview.png)

Console output from an offline replay with three sample PHP fatal errors.
