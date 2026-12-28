# GalleryView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/GalleryView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.GalleryView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.GalleryViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/GalleryViewTests.cs:50)
- `T:PressToShape.App.ViewModels.Tablet.GalleryViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:61 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:61)
- `T:PressToShape.App.ViewModels.Tablet.GalleryViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/GalleryView.axaml:1)

## Bindings

- line 43: StackPanel.IsVisible = Binding `IsSelecting` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsSelecting` (verified)
- line 44: SelectAllButton.Command = Binding `SelectAllCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.SelectAllCommand` (verified), command
- line 45: DeleteButton.Command = Binding `DeleteSelectedCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.DeleteSelectedCommand` (verified), command
- line 46: CancelButton.Command = Binding `CancelSelectionCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.CancelSelectionCommand` (verified), command
- line 48: StackPanel.IsVisible = Binding `!IsSelecting` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsSelecting` (verified)
- line 49: SelectButton.Command = Binding `SelectCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.SelectCommand` (verified), command
- line 50: SelectButton.IsVisible = Binding `CanSelect` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.CanSelect` (verified)
- line 51: NewButton.Command = Binding `NewCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.NewCommand` (verified), command
- line 52: ImportButton.Command = Binding `ImportCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.ImportCommand` (verified), command
- line 55: TextBlock.IsVisible = Binding `!IsSelecting` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsSelecting` (verified)
- line 56: SelectionCount.Text = Binding `SelectionText` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.SelectionText` (verified)
- line 57: SelectionCount.IsVisible = Binding `IsSelecting` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsSelecting` (verified)
- line 63: EmptyText.IsVisible = Binding `IsEmpty` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsEmpty` (verified)
- line 66: ItemsControl.ItemsSource = Binding `Items` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.Items` (verified)
- line 77: MenuItem.Command = Binding `RenameCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.RenameCommand` (verified), command
- line 78: MenuItem.Command = Binding `DuplicateCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.DuplicateCommand` (verified), command
- line 79: MenuItem.Command = Binding `SaveCopyCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.SaveCopyCommand` (verified), command
- line 80: MenuItem.Command = Binding `DeleteCommand` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.DeleteCommand` (verified), command
- line 84: Button.Classes.selected = Binding `IsSelected` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.IsSelected` (verified)
- line 85: Button.AutomationProperties.Name = Binding `AccessibleName` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.AccessibleName` (verified)
- line 89: Image.Source = Binding `Thumbnail` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.Thumbnail` (verified), converter x:Static tablet:PngToBitmapConverter.Instance
- line 91: TextBlock.IsVisible = Binding `!IsReadable` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.IsReadable` (verified)
- line 95: icons:MaterialIcon.IsVisible = Binding `IsSelected` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.IsSelected` (verified)
- line 98: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.Name` (verified)
- line 99: TextBlock.Text = Binding `DateText` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.DateText` (verified)
- line 103: MoreButton.IsVisible = Binding `!IsSelecting` -> `P:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel.IsSelecting` (verified)

## Resource references

- line 15: Setter.MinHeight = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 20: Setter.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 30: Setter.BorderBrush = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 33: Setter.MinHeight = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 37: Grid.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 40: Border.Background = DynamicResource `ToolbarBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Light` (verified)
- line 41: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 41: Border.Height = DynamicResource `ToolbarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarHeight` (verified)
- line 63: EmptyText.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 66: ItemsControl.Margin = DynamicResource `GalleryPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryPadding` (verified)
- line 74: Tile.Margin = DynamicResource `GalleryTileMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryTileMargin` (verified)
- line 74: Tile.Width = DynamicResource `GalleryTileWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryTileWidth` (verified)
- line 87: Border.Background = DynamicResource `CanvasBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CanvasBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CanvasBackgroundBrush@Light` (verified)
- line 87: Border.Height = DynamicResource `GalleryThumbnailHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GalleryThumbnailHeight` (verified)
- line 91: TextBlock.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 94: icons:MaterialIcon.Foreground = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 99: TextBlock.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 104: MoreButton.Height = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 104: MoreButton.Width = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)

## Styles

- line 14: `Button.galleryAction`, sets MinHeight, Padding, VerticalContentAlignment, uses ToolbarButtonSize
- line 19: `Button.tile`, sets Background, BorderThickness, HorizontalContentAlignment, Padding, uses ControlBackgroundBrush
- line 26: `Button.tile /template/ ContentPresenter#PART_ContentPresenter`, sets BorderBrush
- line 29: `Button.tile.selected /template/ ContentPresenter#PART_ContentPresenter`, sets BorderBrush, uses AppAccentBrush
- line 32: `MenuItem`, sets MinHeight, uses ToolbarButtonSize

## Templates

- line 73: DataTemplate for `vm:GalleryItemViewModel` (`T:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel`)

## Event handlers

- line 85: Button.Click = `OnTileClick` -> `M:PressToShape.App.Views.Tablet.GalleryView.OnTileClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 105: MoreButton.Click = `OnMoreClick` -> `M:PressToShape.App.Views.Tablet.GalleryView.OnMoreClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
