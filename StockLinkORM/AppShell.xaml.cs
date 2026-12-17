namespace StockLinkORM;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Shell.SetBackgroundColor(this, Color.FromArgb("#1F3541"));
		Shell.SetForegroundColor(this, Color.FromArgb("#F5EFE2"));
		Shell.SetTitleColor(this, Color.FromArgb("#F5EFE2"));

		Shell.SetTabBarBackgroundColor(this, Color.FromArgb("#1F3541"));
		Shell.SetTabBarForegroundColor(this, Color.FromArgb("#C59B5F"));
		Shell.SetTabBarTitleColor(this, Color.FromArgb("#C59B5F"));
		Shell.SetTabBarUnselectedColor(this, Color.FromArgb("#B8C4C8"));
	}
}
