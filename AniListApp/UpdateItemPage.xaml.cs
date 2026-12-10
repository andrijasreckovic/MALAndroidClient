using AniListApp.BusinessLayer.DTO;
using AniListApp.Common;
using Newtonsoft.Json;
using RestSharp;
using System.Collections.ObjectModel;
using static AniListApp.BusinessLayer.ApiClasses.ItemDetails;

namespace AniListApp;

public partial class UpdateItemPage : ContentPage
{
    public string Title { get; set; }
    public string Image { get; set; }
    public ObservableCollection<string> ItemScore { get; set; }
    public string SelectedScore { get; set; }
    public ObservableCollection<string> ItemStatus { get; set; }
    public string SelectedStatus { get; set; }
    public string BtnType { get; set; }
    public int ItemId { get; set; }
    public string ItemType { get; set; }
    public CProp<bool> Deleteable { get; set; } = new CProp<bool>();

    public UpdateItemPage(int id, string type)
	{
        ItemId = id;
        ItemType = type;

        AccessToken token = SecureStorage.Default.GetToken();
        string endPoint = $"https://api.myanimelist.net/v2/{type}/{id}?fields=my_list_status";

        RestRequest request = new RestRequest(endPoint, Method.Get);
        request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

        var response = Api.Client.Execute(request);

        var animeListJson = response.Content;
        Roota podaci = JsonConvert.DeserializeObject<Roota>(animeListJson);

        Title = podaci.title;
        Image = podaci.main_picture.medium;
        ItemScore = new ObservableCollection<string>(["1", "2", "3", "4", "5", "6", "7", "8", "9", "10"]);
        
        if(type == "anime")
        {
            ItemStatus = new ObservableCollection<string>(["Watching","Completed","On hold","Dropped","Planning to watch"]);
        }
        else
        {
            ItemStatus = new ObservableCollection<string>(["Reading","Completed","On hold","Dropped","Planning to read"]);
        }


        if(podaci.my_list_status != null)
        {
            BtnType = "Update";
            SelectedScore = podaci.my_list_status.score.ToString();
            SelectedStatus = podaci.my_list_status.status switch
            {
                "watching" => "Watching",
                "completed" => "Completed",
                "on_hold" => "On hold",
                "dropped" => "Dropped",
                "plan_to_watch" => "Planning to watch",
                "reading" => "Reading",
                "plan_to_read" => "Planning to read"
            };

            Deleteable.Value = true;
        }
        else
        {
            BtnType = "Add";
            Deleteable.Value = false;
        }

        InitializeComponent();
	}

    private void EditItem(object sender, EventArgs e)
    {
        SelectedStatus = SelectedStatus switch
        {
            "Watching" => "watching",
            "Completed" => "completed",
            "On hold" => "on_hold",
            "Dropped" => "dropped",
            "Planning to watch" => "plan_to_watch",
            "Reading" => "reading",
            "Planning to read" => "plan_to_read"
        };

        AccessToken token = SecureStorage.Default.GetToken();
        string endPoint = $"https://api.myanimelist.net/v2/{ItemType}/{ItemId}/my_list_status";
        
        RestRequest request = new RestRequest(endPoint, Method.Put);
        request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");
        request.AddParameter("status", SelectedStatus);
        request.AddParameter("score", SelectedScore);

        var response = Api.Client.Execute(request);

        var animeListJson = response.Content;
        Roota podaci = JsonConvert.DeserializeObject<Roota>(animeListJson);

        App.Current.MainPage.Navigation.PopModalAsync();

    }
    private void CancelEdit(object sender, EventArgs e)
    {
        App.Current.MainPage.Navigation.PopModalAsync();
    }
    private void DeleteItem(object sender, EventArgs e)
    {
        AccessToken token = SecureStorage.Default.GetToken();
        string endPoint = $"https://api.myanimelist.net/v2/{ItemType}/{ItemId}/my_list_status";

        RestRequest request = new RestRequest(endPoint, Method.Delete);
        request.AddHeader("Authorization", $"{token.TokenType} {token.Token}");

        var response = Api.Client.Execute(request);

        var animeListJson = response.Content;

        App.Current.MainPage.Navigation.PopModalAsync();

        int a = 2;
    }

}