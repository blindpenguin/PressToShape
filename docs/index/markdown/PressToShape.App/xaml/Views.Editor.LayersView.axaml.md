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
- line 60: Button.Command = Binding `AddSketchLayerCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.AddSketchLayerCommand` (verified), command
- line 64: Button.Command = Binding `DuplicateLayerCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.DuplicateLayerCommand` (verified), command
- line 68: Button.Command = Binding `DeleteLayerCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.DeleteLayerCommand` (verified), command
- line 72: Button.Command = Binding `MoveLayerUpCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerUpCommand` (verified), command
- line 76: Button.Command = Binding `MoveLayerDownCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerDownCommand` (verified), command
- line 80: Button.Command = Binding `MergeLayerDownCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MergeLayerDownCommand` (verified), command
- line 84: Button.Command = Binding `MergeVisibleLayersCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.MergeVisibleLayersCommand` (verified), command
- line 92: LayerOpacitySlider.Value = Binding `LayerOpacitySliderValue` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.LayerOpacitySliderValue` (verified)
- line 94: TextBox.Tag = Binding `LayerOpacity` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.LayerOpacity` (verified)
- line 94: TextBox.Text = Binding `LayerOpacity.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 100: StackPanel.IsVisible = Binding `ShowReference` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.ShowReference` (verified)
- line 103: Button.Command = Binding `LoadReferenceCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.LoadReferenceCommand` (verified), command
- line 107: Button.Command = Binding `AdjustReferenceCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.AdjustReferenceCommand` (verified), command
- line 111: Button.Command = Binding `RemoveReferenceCommand` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.RemoveReferenceCommand` (verified), command
- line 116: Grid.IsVisible = Binding `HasReference` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.HasReference` (verified)
- line 118: ReferenceOpacitySlider.Value = Binding `ReferenceOpacitySliderValue` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.ReferenceOpacitySliderValue` (verified)
- line 120: TextBox.Tag = Binding `ReferenceOpacity` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.ReferenceOpacity` (verified)
- line 120: TextBox.Text = Binding `ReferenceOpacity.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 129: RowList.ItemsSource = Binding `Rows` -> `P:PressToShape.App.ViewModels.Editor.LayersViewModel.Rows` (verified)
- line 138: Border.Classes.selected = Binding `IsSelected` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsSelected` (verified)
- line 139: Border.Classes.current = Binding `IsCurrent` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsCurrent` (verified)
- line 140: Border.Classes.activeLayer = Binding `IsActiveLayer` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsActiveLayer` (verified)
- line 141: Border.Classes.drop = Binding `IsDropTarget` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsDropTarget` (verified)
- line 142: Border.Classes.inactive = Binding `IsEffectivelyHidden` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsEffectivelyHidden` (verified)
- line 144: Border.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.Name` (verified)
- line 146: Border.Width = Binding `Depth` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.Depth` (verified), converter StaticResource IndentConverter
- line 148: Button.Command = Binding `ToggleExpandedCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleExpandedCommand` (verified), command
- line 148: Button.IsVisible = Binding `HasChildren` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.HasChildren` (verified)
- line 151: materialIcons:MaterialIcon.IsVisible = Binding `IsExpanded` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsExpanded` (verified)
- line 152: materialIcons:MaterialIcon.IsVisible = Binding `!IsExpanded` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsExpanded` (verified)
- line 157: materialIcons:MaterialIcon.IsVisible = Binding `IsShapeLayer` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsShapeLayer` (verified)
- line 158: materialIcons:MaterialIcon.IsVisible = Binding `IsSketch` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsSketch` (verified)
- line 160: materialIcons:MaterialIcon.IsVisible = Binding `IsRectangle` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsRectangle` (verified)
- line 161: materialIcons:MaterialIcon.IsVisible = Binding `IsEllipse` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsEllipse` (verified)
- line 162: materialIcons:MaterialIcon.IsVisible = Binding `IsImage` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsImage` (verified)
- line 163: materialIcons:MaterialIcon.IsVisible = Binding `IsGroup` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsGroup` (verified)
- line 164: materialIcons:MaterialIcon.IsVisible = Binding `IsLiveShape` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLiveShape` (verified)
- line 165: materialIcons:MaterialIcon.IsVisible = Binding `IsGenerator` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsGenerator` (verified)
- line 166: materialIcons:MaterialIcon.IsVisible = Binding `IsMirror` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsMirror` (verified)
- line 167: materialIcons:MaterialIcon.IsVisible = Binding `IsClippingMask` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsClippingMask` (verified)
- line 168: materialIcons:MaterialIcon.IsVisible = Binding `IsOpacityMask` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsOpacityMask` (verified)
- line 169: materialIcons:MaterialIcon.IsVisible = Binding `IsClipGroup` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsClipGroup` (verified)
- line 170: materialIcons:MaterialIcon.IsVisible = Binding `IsPath` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsPath` (verified)
- line 171: materialIcons:MaterialIcon.IsVisible = Binding `IsText` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsText` (verified)
- line 175: materialIcons:MaterialIcon.IsVisible = Binding `IsMask` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsMask` (verified)
- line 177: materialIcons:MaterialIcon.IsVisible = Binding `IsBase` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsBase` (verified)
- line 179: TextBlock.IsVisible = Binding `!IsRenaming` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsRenaming` (verified)
- line 179: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.Name` (verified)
- line 180: TextBox.IsVisible = Binding `IsRenaming` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsRenaming` (verified)
- line 180: TextBox.Text = Binding `EditText` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.EditText` (verified)
- line 183: KeyBinding.Command = Binding `CommitRenameCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CommitRenameCommand` (verified), command
- line 184: KeyBinding.Command = Binding `CancelRenameCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CancelRenameCommand` (verified), command
- line 189: Button.Command = Binding `ToggleLockCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleLockCommand` (verified), command
- line 192: materialIcons:MaterialIcon.IsVisible = Binding `IsLocked` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLocked` (verified)
- line 193: materialIcons:MaterialIcon.IsVisible = Binding `!IsLocked` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsLocked` (verified)
- line 196: Button.Command = Binding `ToggleVisibilityCommand` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleVisibilityCommand` (verified), command
- line 199: materialIcons:MaterialIcon.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsVisible` (verified)
- line 200: materialIcons:MaterialIcon.IsVisible = Binding `!IsVisible` -> `P:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.IsVisible` (verified)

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
- line 86: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 86: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 93: TextBox.Width = DynamicResource `LayerOpacityFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/LayerOpacityFieldWidth` (verified)
- line 105: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 105: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 109: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 109: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 113: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 113: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 119: TextBox.Width = DynamicResource `LayerOpacityFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/LayerOpacityFieldWidth` (verified)
- line 143: Border.MinHeight = DynamicResource `LayerRowMinHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/LayerRowMinHeight` (verified)
- line 147: Panel.MinWidth = DynamicResource `RowButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowButtonSize` (verified)
- line 151: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 151: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 152: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 152: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 157: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 157: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 158: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 158: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 160: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 160: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 161: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 161: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 162: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 162: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 163: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 163: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 164: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 164: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 165: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 165: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 166: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 166: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 167: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 167: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 168: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 168: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 169: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 169: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 170: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 170: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 171: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 171: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 174: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 174: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 176: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 176: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 192: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 192: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 193: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 193: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 199: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 199: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 200: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 200: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)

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

- line 136: DataTemplate for `vm:ObjectRowViewModel` (`T:PressToShape.App.ViewModels.Editor.ObjectRowViewModel`)
