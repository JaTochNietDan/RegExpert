# RegExpert

A Windows Forms regular expression workbench. Type a pattern and some test text, then select a match or capture group in the tree to highlight the corresponding characters. The settings form changes the highlight colours.

**The sample text and last expression are saved locally. Use disposable test data. The original matching code runs on the UI thread without a timeout.**

## Building on Windows

Open the solution in Visual Studio with the .NET desktop workload. The original project targets .NET Framework 4.5. The verification workflow builds against the 4.8 targeting pack. From a Visual Studio Developer PowerShell, run the following in the repository root.

```powershell
msbuild (Get-ChildItem *.sln).FullName /restore /p:Configuration=Release /p:TargetFrameworkVersion=v4.8
```

## Archive notes

The project file was called Regular FExpert.csproj. The archive uses the original assembly name instead. Unavailable resource files and an unverified icon were omitted. The toolbar uses text labels in their place.

The first commit is a reconstructed snapshot. Its author date comes from the last application source edit in the backup. The commit was created during the 2026 recovery. Visual Studio resource and settings inputs that could not be recovered were omitted. Generated C# settings are retained.

Archived by Robert O’Leary in 2026. MIT licence for the project code. Third-party libraries retain their own licences.

## Windows preview

![RegExpert running on Windows with sample text and expanded capture groups.](docs/preview.png)

RegExpert running on Windows with sample text and expanded capture groups.
