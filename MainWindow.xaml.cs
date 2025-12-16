using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.Threading.Tasks;

namespace ImageViewer
{
    public partial class MainWindow : Window
    {
        private Image? LeftImage;
        private Image? RightImage;
        private Button? LeftButton;
        private Button? RightButton;
        
        private Bitmap? _originalBitmap;
        private DispatcherTimer? _leftPixelationTimer;
        private bool _isLeftPixelationActive = false;
        private int _leftPixelationLevel = 1;
        
        public MainWindow()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
            LeftImage = this.FindControl<Image>("LeftImage");
            RightImage = this.FindControl<Image>("RightImage");
            LeftButton = this.FindControl<Button>("LeftButton");
            RightButton = this.FindControl<Button>("RightButton");
        }

        private async void OnUploadImageClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null)
                return;

            // Configure file picker options
            var fileType = new FilePickerFileType("Image Files")
            {
                Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.gif" },
                AppleUniformTypeIdentifiers = new[] { "public.image" },
                MimeTypes = new[] { "image/*" }
            };

            var options = new FilePickerOpenOptions
            {
                Title = "Select an Image",
                FileTypeFilter = new[] { fileType },
                AllowMultiple = false
            };

            // Open file picker dialog
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(options);
            
            if (files.Count > 0 && files[0] is IStorageFile file)
            {
                await LoadImageAsync(file);
            }
        }

        private async Task LoadImageAsync(IStorageFile file)
        {
            try
            {
                await using var stream = await file.OpenReadAsync();
                _originalBitmap = new Bitmap(stream);
                
                // Display the image in both frames
                if (LeftImage != null)
                    LeftImage.Source = _originalBitmap;
                if (RightImage != null)
                    RightImage.Source = _originalBitmap;
                    
                // Reset pixelation state
                _leftPixelationLevel = 1;
                _isLeftPixelationActive = false;
                if (_leftPixelationTimer != null)
                {
                    _leftPixelationTimer.Stop();
                }
            }
            catch (System.Exception)
            {
                // Error handling - image loading failed
            }
        }
        
        private void OnLeftButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (_originalBitmap == null || LeftImage == null)
                return;
                
            _isLeftPixelationActive = !_isLeftPixelationActive;
            
            if (_isLeftPixelationActive)
            {
                // Start continuous pixelation
                _leftPixelationLevel = 1;
                if (_leftPixelationTimer == null)
                {
                    _leftPixelationTimer = new DispatcherTimer
                    {
                        Interval = TimeSpan.FromMilliseconds(100)
                    };
                    _leftPixelationTimer.Tick += (s, args) => ApplyLeftPixelation();
                }
                _leftPixelationTimer.Start();
                if (LeftButton != null)
                    LeftButton.Content = "Stop Change";
            }
            else
            {
                // Stop pixelation but keep current image as is
                if (_leftPixelationTimer != null)
                    _leftPixelationTimer.Stop();
                // Don't restore original - keep the current pixelated image
                if (LeftButton != null)
                    LeftButton.Content = "Change Pixels (Continuous)";
            }
        }
        
        private void OnRightButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (_originalBitmap == null || RightImage == null)
                return;
                
            // Apply pixelation effect once
            ApplyRightPixelation();
        }
        
        private void ApplyLeftPixelation()
        {
            if (_originalBitmap == null || LeftImage == null)
                return;
                
            _leftPixelationLevel++;
            if (_leftPixelationLevel > 50)
                _leftPixelationLevel = 1;
                
            var pixelated = CreatePixelatedBitmap(_originalBitmap, _leftPixelationLevel);
            LeftImage.Source = pixelated;
        }
        
        private void ApplyRightPixelation()
        {
            if (_originalBitmap == null || RightImage == null)
                return;
                
            // Random pixelation level for variety
            var random = new Random();
            var level = random.Next(2, 20);
            
            var pixelated = CreatePixelatedBitmap(_originalBitmap, level);
            RightImage.Source = pixelated;
        }
        
        private Bitmap CreatePixelatedBitmap(Bitmap original, int pixelSize)
        {
            if (pixelSize <= 1)
                return original;
                
            try
            {
                var width = original.PixelSize.Width;
                var height = original.PixelSize.Height;
                
                // Calculate new dimensions (smaller) - this creates the pixelation effect
                var newWidth = Math.Max(1, width / pixelSize);
                var newHeight = Math.Max(1, height / pixelSize);
                
                // Step 1: Create a smaller render target and draw the original scaled down
                using (var smallRenderTarget = new Avalonia.Media.Imaging.RenderTargetBitmap(
                    new Avalonia.PixelSize(newWidth, newHeight)))
                {
                    using (var smallContext = smallRenderTarget.CreateDrawingContext())
                    {
                        // Draw original image scaled down to smaller size
                        smallContext.DrawImage(original, new Avalonia.Rect(0, 0, newWidth, newHeight));
                    }
                    
                    // Step 2: Create final render target with original size
                    using (var finalRenderTarget = new Avalonia.Media.Imaging.RenderTargetBitmap(
                        new Avalonia.PixelSize(width, height)))
                    {
                        using (var finalContext = finalRenderTarget.CreateDrawingContext())
                        {
                            // Draw the small image scaled back up to original size (creates pixelation)
                            finalContext.DrawImage(smallRenderTarget, new Avalonia.Rect(0, 0, width, height));
                        }
                        
                        // Convert to regular bitmap
                        using (var memoryStream = new System.IO.MemoryStream())
                        {
                            finalRenderTarget.Save(memoryStream);
                            memoryStream.Position = 0;
                            return new Bitmap(memoryStream);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback: return original if pixelation fails
                System.Diagnostics.Debug.WriteLine($"Pixelation error: {ex.Message}");
                return original;
            }
        }
    }
}

