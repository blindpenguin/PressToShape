# GalleryView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/GalleryView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.GalleryView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.GalleryViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/GalleryViewTests.cs:52)
- `T:PressToShape.App.ViewModels.Tablet.GalleryViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:43 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:43)
- `T:PressToShape.App.ViewModels.Tablet.GalleryViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/GalleryView.axaml:1)

## Bindings

- line 37: NewButton.Command = Binding `NewCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.NewCommand` (verified), command
- line 38: ImportButton.Command = Binding `ImportCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.ImportCommand` (verified), command
- line 45: EmptyText.IsVisible = Binding `IsEmpty` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsEmpty` (verified)
- line 48: ItemsControl.ItemsSource = Binding `Items` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.Items` (verified)
- line 59: MenuItem.Command = Binding `RenameCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.RenameCommand` (verified), command
- line 60: MenuItem.Command = Binding `DuplicateCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.DuplicateCommand` (verified), command
- line 61: MenuItem.Command = Binding `SaveCopyCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.SaveCopyCommand` (verified), command
- line 62: MenuItem.Command = Binding `DeleteCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.DeleteCommand` (verified), command
- line 66: Button.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.Name` (verified)
- line 70: Image.Source = Binding `Thumbnail` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.Thumbnail` (verified), converter x:Static tablet:PngToBitmapConverter.Instance
- line 72: TextBlock.IsVisible = Binding `!IsReadable` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.IsReadable` (verified)
- line 76: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.Name` (verified)
- line 77: TextBlock.Text = Binding `DateText` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.DateText` (verified)

## Resource references

- line 15: Setter.MinHeight = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 20: Setter.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 26: Setter.MinHeight = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 30: Grid.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 33: Border.Background = DynamicResource `ToolbarBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Light` (verified)
- line 34: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 34: Border.Height = DynamicResource `ToolbarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarHeight` (verified)
- line 45: EmptyText.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 48: ItemsControl.Margin = DynamicResource `GalleryPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryPadding` (verified)
- line 56: Tile.Margin = DynamicResource `GalleryTileMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryTileMargin` (verified)
- line 56: Tile.Width = DynamicResource `GalleryTileWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryTileWidth` (verified)
- line 68: Border.Background = DynamicResource `CanvasBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CanvasBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CanvasBackgroundBrush@Light` (verified)
- line 68: Border.Height = DynamicResource `GalleryThumbnailHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryThumbnailHeight` (verified)
- line 72: TextBlock.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 77: TextBlock.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 82: MoreButton.Height = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 82: MoreButton.Width = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)

## Styles

- line 14: `Button.galleryAction`, sets MinHeight, Padding, VerticalContentAlignment, uses ToolbarButtonSize
- line 19: `Button.tile`, sets Background, BorderThickness, HorizontalContentAlignment, Padding, uses ControlBackgroundBrush
- line 25: `MenuItem`, sets MinHeight, uses ToolbarButtonSize

## Templates

- line 55: DataTemplate for `vm:GalleryItemViewModel` (`T:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel`)

## Event handlers

- line 66: Button.Click = `OnTileClick` -> `M:PressToShape.App.Views.Tablet.GalleryView.OnTileClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 83: MoreButton.Click = `OnMoreClick` -> `M:PressToShape.App.Views.Tablet.GalleryView.OnMoreClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
