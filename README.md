# Image Viewer - Avalonia UI Application

A simple C# desktop application built with .NET 7 and Avalonia UI that allows users to upload and display images in two side-by-side frames with pixelation effects.

## Features

- Clean and simple UI with two image frames
- File picker dialog for selecting images (JPG, PNG, etc.)
- Displays the selected image in both frames simultaneously
- Pixelation effects:
  - Left button: Continuous pixelation (start/stop)
  - Right button: Single pixelation effect per click
- Fully compatible with macOS

## Requirements

- .NET 7 SDK or later
- macOS (tested on macOS)

## كيفية تشغيل المشروع (How to Run the Project)

### الطريقة الأولى: من Terminal (الأسهل)

1. **افتح Terminal** (Terminal.app على Mac)

2. **انتقل إلى مجلد المشروع:**
   ```bash
   cd /Users/farhan/Desktop/CCC
   ```

3. **استعادة المكتبات (اختياري - عادة يتم تلقائياً):**
   ```bash
   dotnet restore
   ```

4. **بناء المشروع (اختياري - للتأكد من عدم وجود أخطاء):**
   ```bash
   dotnet build
   ```

5. **تشغيل التطبيق:**
   ```bash
   dotnet run
   ```

### الطريقة الثانية: من VS Code أو Cursor

1. **افتح المجلد** `/Users/farhan/Desktop/CCC` في VS Code أو Cursor

2. **افتح Terminal** داخل المحرر (Terminal → New Terminal)

3. **اكتب الأمر:**
   ```bash
   dotnet run
   ```

### الطريقة الثالثة: من Visual Studio (إذا كان مثبت)

1. افتح `ImageViewer.csproj` في Visual Studio
2. اضغط F5 أو Run

## Usage

1. Click the "Upload Image" button
2. Select an image file (JPG, PNG, etc.) from the file picker dialog
3. The selected image will be displayed in both image frames side by side
4. **Left Button**: Click to start/stop continuous pixelation effect
5. **Right Button**: Click to apply pixelation effect once

## Project Structure

- `Program.cs` - Application entry point
- `App.xaml` / `App.xaml.cs` - Application configuration
- `MainWindow.xaml` / `MainWindow.xaml.cs` - Main window UI and logic
- `ImageViewer.csproj` - Project file with dependencies

## Troubleshooting

إذا واجهت مشاكل:

1. **تأكد من تثبيت .NET 7 SDK:**
   ```bash
   dotnet --version
   ```
   يجب أن يظهر `7.x.x` أو أعلى

2. **إذا لم يكن مثبت، حمّله من:**
   https://dotnet.microsoft.com/download/dotnet/7.0

3. **إذا كان هناك أخطاء في البناء:**
   ```bash
   dotnet clean
   dotnet restore
   dotnet build
   ```

## Notes

- The application uses async file loading for better performance
- Image files are loaded using Avalonia's `Bitmap` class
- The file picker is configured to work properly on macOS with appropriate file type filters
- Pixelation effect is created by scaling images down and back up

