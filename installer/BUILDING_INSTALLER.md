# VelocityFS Installer

This directory contains the [Inno Setup](https://jrsoftware.org/isinfo.php) script required to build the Windows installer for VelocityFS.

## How to Build the Installer

1. **Publish a Self-Contained Build:**
   Open a terminal in the root of the repository and run the following command to generate a self-contained single-file executable:
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
   ```

2. **Download Inno Setup:**
   Download and install the **Inno Setup Compiler** from [jrsoftware.org](https://jrsoftware.org/isdl.php).

3. **Compile the Script:**
   - Open `VelocityFS.iss` in the Inno Setup Compiler.
   - Click **Build > Compile** (or press Ctrl+F9).
   
4. **Retrieve the Installer:**
   Once compiled, the setup executable (`VelocityFS-Setup.exe`) will be generated in the `installer/Output/` directory. You can upload this file to your GitHub Releases page!
