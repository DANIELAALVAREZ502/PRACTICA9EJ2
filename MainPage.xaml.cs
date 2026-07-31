namespace Ejercicio2PRACT9_6439050
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            (sender as Button).Text = "Presioname de nuevo";
        }
    }
}
