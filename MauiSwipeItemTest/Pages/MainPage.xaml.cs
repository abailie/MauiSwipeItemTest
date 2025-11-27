using MauiSwipeItemTest.PageModels;

namespace MauiSwipeItemTest.Pages

{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel pageModel)
        {
            BindingContext = pageModel;
            InitializeComponent();
        }
    }
}
