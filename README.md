# PDFTk GUI

[![Latest Release](https://img.shields.io/github/v/release/bained/PDFTk_Gui?label=latest%20release&color=blue)](https://github.com/bained/PDFTk_Gui/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/bained/PDFTk_Gui/total?label=downloads)](https://github.com/bained/PDFTk_Gui/releases)

📥 **Download the latest version: [PDFTk_Gui – Latest Release](https://github.com/bained/PDFTk_Gui/releases/latest)** (no installation required – just extract the ZIP and run `PDFTk_Gui.exe`)

![PDFTk Gui](./PDFTk_Gui-v2.0.png)


A Windows Forms GUI wrapper for **PDFtk** (PDF Toolkit). Provides a visual interface for joining and extracting pages from PDF files using pdftk.exe.

## Features

- **Add / Remove** PDF files to/from a list
- **Rotate** individual files (90° increments)
- **Auto-detect page count** – reads `NumberOfPages` from each PDF on add
- **Specify page ranges** for selective extraction (e.g. `1-3,5,7-9`)
- **Generate command** – builds a single `pdftk` command for all files in the list (supports both full joins and page-range extractions with rotation)
- **Run** – executes the generated command in a hidden window

## Requirements

- **Windows** (7 / 8 / 10 / 11) with **.NET Framework 4.8** (included in Windows 10/11)
- **pdftk.exe** – place it in the same directory as `PDFTk_Gui.exe`

  > Download PDFtk from: [pdftk.com](https://www.pdftk.com/) or [pdflabs.com](https://www.pdflabs.com/tools/pdftk-the-pdf-toolkit/)

- **libiconv2.dll** – place it in the same directory as `pdftk.exe` (required by pdftk.exe; without it pdftk fails to start with a "missing DLL" error)
- **pdf_icon.ico** – place it in the same directory as `PDFTk_Gui.exe` (required for the application icon)

## Building from Source

Open **Command Prompt (cmd)** in the project root directory and run:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe PDFTk_Gui.csproj /p:Configuration=Release
```

Output: `bin\Release\PDFTk_Gui.exe`

After compilation, make sure the following files are present in the output directory (`bin\Release\`):
- `PDFTk_Gui.exe` (compiled application)
- `pdftk.exe` (PDFtk command-line tool)
- `libiconv2.dll` (required by pdftk.exe)
- `pdf_icon.ico` (application icon)

## Installation

1. [Download the latest release](https://github.com/bained/PDFTk_Gui/releases/latest) or build from source (see above). The release ZIP already contains `PDFTk_Gui.exe`, `pdftk.exe`, `libiconv2.dll` and `pdf_icon.ico`.
2. Copy `pdftk.exe`, `libiconv2.dll` and `pdf_icon.ico` to the same folder as `PDFTk_Gui.exe`.
3. Run `PDFTk_Gui.exe`.

## Usage

1. Click **Add** to select one or more PDF files.
2. (Optional) Select a file and click **90°** to set rotation, or enter a page range (e.g. `1-3,5`) in the text box and click **Set Pages**.
3. Choose an **Output File** using the **...** button.
4. Click **Generate command** to build the pdftk command.
5. Click **Run** to execute.

## License

MIT License – see [LICENSE](LICENSE) for details.
