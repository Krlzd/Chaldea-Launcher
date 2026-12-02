using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace FGOLocalPlatform;

public partial class MainWindow
{
	private void PlayMenuButton_OnClick(object sender, RoutedEventArgs e)
	{
		PillStartServerItem.IsEnabled = !localToolMissing;
		PillStopServerItem.IsEnabled = !localToolMissing;
		PillUpdateLaterItem.Visibility = (nextStep == NextStep.Install) ? Visibility.Visible : Visibility.Collapsed;
		ContextMenu menu = PlayMenuButton.ContextMenu;
		menu.PlacementTarget = PlayMenuButton;
		menu.Placement = PlacementMode.Top;
		menu.VerticalOffset = -8;
		menu.IsOpen = true;
	}

	private void EditDeckButton_OnClick(object sender, RoutedEventArgs e)
	{
		SectionTabs.SelectedItem = CardsTab;
	}
}
