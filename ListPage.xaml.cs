namespace HozaArianaLab7;
using HozaArianaLab7.Models;
public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing() {
		base.OnAppearing();
		var shopl = (ShopList)BindingContext;
		listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
	}
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;

        if (product == null)
        {
            await DisplayAlert("Info", "Selectează mai întâi un produs din listă.", "OK");
            return;
        }

        var shopl = (ShopList)BindingContext;

        // ștergem produsul din lista de cumpărături curentă
        await App.Database.DeleteListProductAsync(shopl.ID, product.ID);

        // reîncărcăm lista de produse atașate listei curente
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnSaveButtonClicked(object sender, EventArgs e) {
		var slist = (ShopList)BindingContext;
		slist.Date = DateTime.UtcNow;
		await App.Database.SaveShopListAsync(slist);
		await Navigation.PopAsync();
	}
    async void OnDeleteButtonClicked(object sender, EventArgs e) {
		var slist = (ShopList)BindingContext;
		await App.Database.DeleteShopListAsync(slist);
		await Navigation.PopAsync();
	}
    async void OnChooseButtonClicked(object sender, EventArgs e) { 
		await Navigation.PushAsync(new ProductPage((ShopList)this.BindingContext)
		{ BindingContext = new Product() }); 
	}
}