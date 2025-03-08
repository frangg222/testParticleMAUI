namespace testParticle
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            MyWebView.Source = new UrlWebViewSource
            {
                Url = "file:///android_asset/particles.html" // Para Android
            };
            LoadLocalHtml();
        }

        private async void LoadLocalHtml()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("particles.html");
            using var reader = new StreamReader(stream);
            string htmlContent = await reader.ReadToEndAsync();

            MyWebView.Source = new HtmlWebViewSource
            {
                Html = htmlContent
            };
        }
    }

}
