WINDOWS PRANK SIMULATOR — C# EDITION

This project is a harmless visual-only simulation.
It does not execute CMD commands, change settings, modify files,
disable Windows input, or restart the computer.

BUILD THE STANDALONE EXE (Windows 10/11, 64-bit)
1. Install the .NET 10 SDK from:
   https://dotnet.microsoft.com/en-us/download/dotnet/10.0
   Choose SDK > Windows > x64 installer.
2. Extract this ZIP.
3. Open the extracted folder in File Explorer.
4. Click the address bar, type cmd, and press Enter.
5. Run:
   dotnet --version
   If a version number appears, the SDK is installed.
6. Build the EXE:
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
7. Find the output under:
   bin\Release\net10.0-windows\win-x64\publish\
   The app is WindowsPrankSimulator.exe.

The EXE includes the .NET runtime, so the recipient does not need to install
Python or .NET. It is intended for 64-bit Windows.

CONTROLS
- Press ESC at any time to close the simulation.
- The CMD panels, black screen, blue screen, and restart screen are animations only.
- The app does not run shell commands or perform a real restart.
