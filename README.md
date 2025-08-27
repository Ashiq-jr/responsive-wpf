# Responsive WPF Application

A comprehensive WPF application demonstrating responsive design principles that adapt to different screen sizes, DPI settings, and window dimensions. Includes a complete student management system with login and registration functionality.

## Features

### 🔐 Authentication System
- **Responsive Login Window**: Adapts size based on system display resolution and DPI
- **Student Registration**: Multi-section form with comprehensive validation
- **Form Validation**: Real-time validation with user-friendly error messages
- **Responsive Forms**: Automatically switch between single/multi-column layouts

### 🎯 Responsive Layout
- **Compact Mode** (< 800px width): Single column layout optimized for small screens
- **Medium Mode** (800-1200px width): Two-column balanced layout for tablets
- **Large Mode** (> 1200px width): Three-column layout maximizing desktop space

### 📏 DPI Awareness
- Automatic DPI detection and scaling
- Per-monitor DPI awareness (V2)
- Font sizes adapt to system DPI settings
- Margins and paddings scale proportionally

### 🎨 Adaptive UI Elements
- Dynamic font sizing based on screen size and DPI
- Responsive margins and paddings
- Scalable button styles with hover effects
- Card-based layout with drop shadows

### 🖥️ Window Management
- Fullscreen toggle functionality
- Window size and DPI information display
- Reset to default size option
- Minimum window size constraints

## Technical Implementation

### Responsive Helper
The `ResponsiveHelper` class handles:
- DPI detection and scaling calculations
- Dynamic resource updates
- Layout mode determination
- Font size adjustments

### Dynamic Content
- Content grid automatically reorganizes based on window size
- Cards reflow between 1, 2, or 3 column layouts
- Text wrapping and content adaptation

### Styling System
- Resource-based styling for consistency
- Dynamic resource updates for responsive behavior
- Centralized theme management

## Building and Running

```bash
# Build the application
dotnet build

# Run the application
dotnet run
```

## Usage

1. **Resize the window** to see layout changes between compact, medium, and large modes
2. **Change system DPI** to observe font and element scaling
3. **Use fullscreen toggle** to test maximum screen utilization
4. **Monitor the status bar** for real-time layout information

## Responsive Breakpoints

- **Compact**: < 800px width (mobile-like experience)
- **Medium**: 800-1200px width (tablet experience)
- **Large**: > 1200px width (desktop experience)

The application automatically detects and adapts to these breakpoints in real-time.
