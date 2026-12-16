﻿namespace Notelo.App;

using Notelo.App.Features.Main;
using Notelo.Logic.Services.Analytics;

public partial class App : Application
{
	private readonly IAnalyticsService analyticsService;
	private readonly IServiceProvider serviceProvider;

	public App(IServiceProvider serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		this.serviceProvider = serviceProvider;

		UserAppTheme = AppTheme.Light;
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(serviceProvider.GetRequiredService<AppShell>());
	}

	protected override void OnStart()
	{
		base.OnStart();
		analyticsService.SendEvent(EventEnum.AppStart);
	}

	protected override void OnResume()
	{
		base.OnResume();
		analyticsService.SendEvent(EventEnum.AppResume);
	}

	protected override void OnSleep()
	{
		base.OnSleep();
		analyticsService.SendEvent(EventEnum.AppSleep);
	}
}