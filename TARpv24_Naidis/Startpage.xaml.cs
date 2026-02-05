using System.Threading.Tasks;

namespace TARpv24_Naidis;

public partial class Startpage : ContentPage
{
	VarticalStackLayout vst;
	ScrollView sv;
	public List<ContentPage> Lehed = new List<ContentPage>() { new TextPage1(), new FigurePage() };
	public List<string> LehedNimed = new List<string>() { "Tekst", "Kujund" };
	public Startpage()
	{
		Title = "Avaleht";
		vst = new VerticalStackLayout { Padding = 20, Spacing = 15 };
		for (int i=0; i < Lehed.Count; i++)
		{
			Button nupp = new Button
			{
				Text = LehedNimed[i],
				FontSize = 18,
				BackgroundColor = Colors.Black,
				TextColor = Colors.Black,
				CornerRadius = 10,
				HeightRequest = 50,
				ZIndex = i
			};
			vst.Add(nupp);
			nupp.Clicked += Nupp_Clicked;
			{
				var valik = Lehed[nupp.ZIndex];
				Navigation.PushAsync(valik);
			};
		}
		sv = new ScrollView { Content = vst };
		Content = sv;
	}
}