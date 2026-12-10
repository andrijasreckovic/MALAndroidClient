namespace AniListApp.Components;

public partial class ItemComponent : ContentView
{
	public static BindableProperty ImageProperty =
		BindableProperty.Create(nameof(Image), typeof(string), typeof(ItemComponent), "/", BindingMode.OneWay);
	
	public static BindableProperty TitleProperty =
		BindableProperty.Create(nameof(Title), typeof(string), typeof(ItemComponent), "/", BindingMode.OneWay);

	public static BindableProperty ScoreProperty =
		BindableProperty.Create(nameof(Score), typeof(string), typeof(ItemComponent), "/", BindingMode.OneWay);

    public static BindableProperty StatusProperty =
        BindableProperty.Create(nameof(Status), typeof(string), typeof(ItemComponent), "", BindingMode.OneWay);

    public static BindableProperty RankProperty =
        BindableProperty.Create(nameof(Rank), typeof(int), typeof(ItemComponent), 0, BindingMode.OneWay);
	
	public static BindableProperty IdProperty =
		BindableProperty.Create(nameof(Id), typeof(int), typeof(ItemComponent), 0, BindingMode.OneWay);

    public static BindableProperty ItemTypeProperty =
		BindableProperty.Create(nameof(ItemType), typeof(string), typeof(ItemComponent), "/", BindingMode.OneWay);

    public ItemComponent()
	{
		InitializeComponent();
	}

	public string Image
	{
		get => (string)GetValue(ImageProperty);
		set => SetValue(ImageProperty, value);
	}
	public string Title
	{
		get => (string)GetValue(TitleProperty);
		set => SetValue(TitleProperty, value);
	}
	public string Score
	{
		get => (string)GetValue(ScoreProperty);
		set => SetValue(ScoreProperty, value);
	}
	public string Status
	{
		get => (string)GetValue(StatusProperty);
		set => SetValue(StatusProperty, value);
	}
	public int Rank
	{
		get => (int)GetValue(RankProperty);
		set => SetValue(RankProperty, value);
	}
	public int Id
	{
		get => (int)GetValue(IdProperty);
		set => SetValue(IdProperty, value);
	}
	public string ItemType
	{
        get => (string)GetValue(ItemTypeProperty);
        set => SetValue(ItemTypeProperty, value);
    }

	private void ItemInfo(object sender, EventArgs e)
	{
		App.Current.MainPage.Navigation.PushModalAsync(new ItemDetailsPage(Id, ItemType));
	}
}