namespace Notelo.App.Services.Navigation;

using Notelo.App.Bases;

public class RouteBuilder<TPage, TViewModel> : RouteFactory
	where TPage : BaseContentPage<TViewModel>
	where TViewModel : BaseViewModel
{
	private readonly IServiceProvider serviceProvider;
	private TPage? pageToShow;

	public RouteBuilder(IServiceProvider serviceProvider)
	{
		this.serviceProvider = serviceProvider;
	}

	public override Element GetOrCreate()
	{
		var page = GetPage();
		pageToShow = null;

		return page;
	}

	public override Element GetOrCreate(IServiceProvider serviceProvider)
	{
		return GetOrCreate();
	}

	public TPage GetPage()
	{
		return pageToShow ??= serviceProvider.GetRequiredService<TPage>();
	}

}