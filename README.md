

# Image Viewer – Avalonia UI App

A simple C# desktop application built with **.NET 7** and **Avalonia UI** that lets users upload and display an image in two side-by-side views with pixelation effects.

## Features

* Simple UI with two image panels
* Upload images (JPG, PNG, etc.)
* Image appears in both panels simultaneously
* Pixelation effects:

  * **Left button:** Start/stop continuous pixelation
  * **Right button:** Apply pixelation once
* Works on **macOS**

## Requirements

* .NET 7 SDK or later
* macOS

## How to Run

### Using Terminal

```bash

dotnet run
```

### Using VS Code / Cursor

* Open the project folder
* Open Terminal
* Run:

```bash
dotnet run
```

### Using Visual Studio

* Open `ImageViewer.csproj`
* Press **F5** or **Run**

## Usage

1. Click **Upload Image**
2. Select an image file
3. Image appears in both panels
4. Use buttons to apply pixelation effects

## Project Files

* `Program.cs` – Entry point
* `App.xaml` – App configuration
* `MainWindow.xaml` – UI & logic
* `ImageViewer.csproj` – Project settings

## Notes

* Uses async image loading
* Pixelation is done by scaling the image down and back up
* Optimized for macOS

