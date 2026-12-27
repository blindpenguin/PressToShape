# LayersView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/LayersView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.LayersView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (inferred): ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.LayersViewModel maps to PressToShape.App.Views.Editor.LayersView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Editor/InspectorView.axaml:26 (src/PressToShape.App/Views/Editor/InspectorView.axaml:26)
- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (inferred): ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.LayersViewModel maps to PressToShape.App.Views.Editor.LayersView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:31 (src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:31)
- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/LayerOpacityRenderTests.cs:38)
- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/LayersViewLayerTests.cs:35)
- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/LayersViewTests.cs:33)
- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TouchSizesTests.cs:247)
- `T:PressToShape.App.ViewModels.Editor.LayersViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/LayersView.axaml:1)

## Bindings

- line 56: Button.Command = Binding `AddLayerCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.AddLayerCommand` (verified), command
- line 60: Button.Command = Binding `DuplicateLayerCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.DuplicateLayerCommand` (verified), command
- line 64: Button.Command = Binding `DeleteLayerCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.DeleteLayerCommand` (verified), command
- line 68: Button.Command = Binding `MoveLayerUpCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerUpCommand` (verified), command
- line 72: Button.Command = Binding `MoveLayerDownCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerDownCommand` (verified), command
- line 76: Button.Command = Binding `MergeLayerDownCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MergeLayerDownCommand` (verified), command
- line 80: Button.Command = Binding `MergeVisibleLayersCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MergeVisibleLayersCommand` (verified), command
- line 88: LayerOpacitySlider.Value = Binding `LayerOpacitySliderValue` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.LayerOpacitySliderValue` (verified)
- line 90: TextBox.Tag = Binding `LayerOpacity` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.LayerOpacity` (verified)
- line 90: TextBox.Text = Binding `LayerOpacity.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 98: RowList.ItemsSource = Binding `Rows` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.Rows` (verified)
- line 107: Border.Classes.selected = Binding `IsSelected` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsSelected` (verified)
- line 108: Border.Classes.current = Binding `IsCurrent` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsCurrent` (verified)
- line 109: Border.Classes.activeLayer = Binding `IsActiveLayer` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsActiveLayer` (verified)
- line 110: Border.Classes.drop = Binding `IsDropTarget` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsDropTarget` (verified)
- line 111: Border.Classes.inactive = Binding `IsEffectivelyHidden` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsEffectivelyHidden` (verified)
- line 113: Border.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.Name` (verified)
- line 115: Border.Width = Binding `Depth` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.Depth` (verified), converter StaticResource IndentConverter
- line 117: Button.Command = Binding `ToggleExpandedCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleExpandedCommand` (verified), command
- line 117: Button.IsVisible = Binding `HasChildren` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.HasChildren` (verified)
- line 120: materialIcons:MaterialIcon.IsVisible = Binding `IsExpanded` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsExpanded` (verified)
- line 121: materialIcons:MaterialIcon.IsVisible = Binding `!IsExpanded` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsExpanded` (verified)
- line 126: materialIcons:MaterialIcon.IsVisible = Binding `IsLayer` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLayer` (verified)
- line 127: materialIcons:MaterialIcon.IsVisible = Binding `IsRectangle` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsRectangle` (verified)
- line 128: materialIcons:MaterialIcon.IsVisible = Binding `IsEllipse` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsEllipse` (verified)
- line 129: materialIcons:MaterialIcon.IsVisible = Binding `IsImage` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsImage` (verified)
- line 130: materialIcons:MaterialIcon.IsVisible = Binding `IsGroup` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsGroup` (verified)
- line 131: materialIcons:MaterialIcon.IsVisible = Binding `IsLiveShape` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLiveShape` (verified)
- line 132: materialIcons:MaterialIcon.IsVisible = Binding `IsGenerator` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsGenerator` (verified)
- line 133: materialIcons:MaterialIcon.IsVisible = Binding `IsMirror` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsMirror` (verified)
- line 134: materialIcons:MaterialIcon.IsVisible = Binding `IsClippingMask` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsClippingMask` (verified)
- line 135: materialIcons:MaterialIcon.IsVisible = Binding `IsOpacityMask` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsOpacityMask` (verified)
- line 136: materialIcons:MaterialIcon.IsVisible = Binding `IsClipGroup` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsClipGroup` (verified)
- line 137: materialIcons:MaterialIcon.IsVisible = Binding `IsPath` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsPath` (verified)
- line 138: materialIcons:MaterialIcon.IsVisible = Binding `IsText` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsText` (verified)
- line 142: materialIcons:MaterialIcon.IsVisible = Binding `IsMask` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsMask` (verified)
- line 144: materialIcons:MaterialIcon.IsVisible = Binding `IsBase` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsBase` (verified)
- line 146: TextBlock.IsVisible = Binding `!IsRenaming` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsRenaming` (verified)
- line 146: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.Name` (verified)
- line 147: TextBox.IsVisible = Binding `IsRenaming` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsRenaming` (verified)
- line 147: TextBox.Text = Binding `EditText` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.EditText` (verified)
- line 150: KeyBinding.Command = Binding `CommitRenameCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CommitRenameCommand` (verified), command
- line 151: KeyBinding.Command = Binding `CancelRenameCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CancelRenameCommand` (verified), command
- line 156: Button.Command = Binding `ToggleLockCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleLockCommand` (verified), command
- line 159: materialIcons:MaterialIcon.IsVisible = Binding `IsLocked` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLocked` (verified)
- line 160: materialIcons:MaterialIcon.IsVisible = Binding `!IsLocked` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLocked` (verified)
- line 163: Button.Command = Binding `ToggleVisibilityCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleVisibilityCommand` (verified), command
- line 166: materialIcons:MaterialIcon.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsVisible` (verified)
- line 167: materialIcons:MaterialIcon.IsVisible = Binding `!IsVisible` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsVisible` (verified)

## Resource references

- line 20: Setter.MinWidth = DynamicResource `RowButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowButtonSize` (verified)
- line 21: Setter.MinHeight = DynamicResource `RowButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowButtonSize` (verified)
- line 29: Setter.Background = DynamicResource `ControlHoverBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlHoverBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlHoverBrush@Light` (verified)
- line 33: Setter.Background = DynamicResource `ControlPressedBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlPressedBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlPressedBrush@Light` (verified)
- line 36: Setter.Background = DynamicResource `SelectedItemBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SelectedItemBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SelectedItemBrush@Light` (verified)
- line 43: Setter.BorderBrush = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 46: Setter.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 50: DockPanel.Margin = StaticResource `PanelPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelPadding` (verified)
- line 58: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 58: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 62: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 62: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 66: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 66: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 70: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 70: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 74: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 74: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 78: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 78: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 82: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 82: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 89: TextBox.Width = DynamicResource `LayerOpacityFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/LayerOpacityFieldWidth` (verified)
- line 112: Border.MinHeight = DynamicResource `LayerRowMinHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/LayerRowMinHeight` (verified)
- line 116: Panel.MinWidth = DynamicResource `RowButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowButtonSize` (verified)
- line 120: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 120: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 121: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 121: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 126: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 126: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 127: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 127: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 128: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 128: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 129: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 129: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 130: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 130: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 131: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 131: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 132: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 132: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 133: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 133: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 134: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 134: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 135: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 135: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 136: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 136: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 137: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 137: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 138: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 138: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 141: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 141: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 143: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 143: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 159: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 159: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 160: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 160: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 166: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 166: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 167: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 167: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)

## Resources defined

- line 14: `IndentConverter` (views:ObjectIndentConverter)

## Styles

- line 19: `Button.rowButton`, sets MinHeight, MinWidth, uses RowButtonSize
- line 23: `Border.objectRow`, sets Background, BorderBrush, BorderThickness
- line 28: `Border.objectRow:pointerover`, sets Background, uses ControlHoverBrush
- line 32: `Border.objectRow.current`, sets Background, uses ControlPressedBrush
- line 35: `Border.objectRow.selected`, sets Background, uses SelectedItemBrush
- line 39: `Border.objectRow.activeLayer TextBlock`, sets FontWeight
- line 42: `Border.objectRow.drop`, sets BorderBrush, uses AppAccentBrush
- line 45: `Border.objectRow.inactive TextBlock`, sets Foreground, uses TextSecondaryBrush

## Templates

- line 105: DataTemplate for `vm:ObjectRowViewModel` (`T:PressToShape.App.ViewModels.Editor.ObjectRowViewModel`)
