# AreaRetangulo_App
ModelsRectagulo.cs
namespace AreaRectanguloApp.Models
{
    public class Rectangulo
    {
        public double Base { get; set; }
        public double Altura { get; set; }
    }
}

ViewsModelsAreaRectangulo.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRectanguloApp.Models;

namespace AreaRectanguloApp.ViewModels
{
    public partial class AreaRectanguloViewModel : ObservableObject
    {
        private readonly Rectangulo _rectangulo = new Rectangulo();

        [ObservableProperty]
        private string baseTexto;

        [ObservableProperty]
        private string alturaTexto;

        [ObservableProperty]
        private string resultado = "Resultado: (sin calcular)";

        [ObservableProperty]
        private string mensajeError = string.Empty;

        [RelayCommand]
        private void CalcularArea()
        {
            MensajeError = string.Empty;

            if (!double.TryParse(BaseTexto, out double baseVal) || baseVal <= 0)
            {
                Resultado = "Resultado: (sin calcular)";
                MensajeError = "Ingrese una BASE válida (número mayor a 0).";
                return;
            }

            if (!double.TryParse(AlturaTexto, out double alturaVal) || alturaVal <= 0)
            {
                Resultado = "Resultado: (sin calcular)";
                MensajeError = "Ingrese una ALTURA válida (número mayor a 0).";
                return;
            }

            _rectangulo.Base = baseVal;
            _rectangulo.Altura = alturaVal;

            double area = _rectangulo.Base * _rectangulo.Altura;
            Resultado = $"Resultado: {area:N2} unidades²";
        }
    }
}

ViewsAreaRectanguloPage.xaml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="AreaRectanguloApp.Views.AreaRectanguloPage"
             xmlns:viewmodels="clr-namespace:AreaRectanguloApp.ViewModels"
             Title="Área del Rectángulo"
             BackgroundColor="White">

    <ContentPage.BindingContext>
        <viewmodels:AreaRectanguloViewModel />
    </ContentPage.BindingContext>

    <ScrollView>
        <VerticalStackLayout Padding="30" Spacing="16">

            <Label Text="Calculadora de Área del Rectángulo"
                   FontSize="24"
                   FontAttributes="Bold"
                   HorizontalOptions="Center" />

            <Label Text="Base:" FontAttributes="Bold" />
            <Entry Placeholder="Ejemplo: 5"
                   Keyboard="Numeric"
                   Text="{Binding BaseTexto}" />

            <Label Text="Altura:" FontAttributes="Bold" />
            <Entry Placeholder="Ejemplo: 3"
                   Keyboard="Numeric"
                   Text="{Binding AlturaTexto}" />

            <Button Text="Calcular Área"
                    Command="{Binding CalcularAreaCommand}"
                    BackgroundColor="#007bff"
                    TextColor="White" />

            <Label Text="{Binding Resultado}"
                   FontSize="18"
                   FontAttributes="Bold"
                   TextColor="Black" />

            <Label Text="{Binding MensajeError}"
                   TextColor="Red"
                   FontAttributes="Italic" />

        </VerticalStackLayout>
    </ScrollView>
</ContentPage>

ViewsAreaRectanguloPage.xaml.cs
namespace AreaRectanguloApp.Views
{
    public partial class AreaRectanguloPage : ContentPage
    {
        public AreaRectanguloPage()
        {
            InitializeComponent();
        }
    }
}

App.xaml
<?xml version="1.0" encoding="UTF-8" ?>
<Application xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="AreaRectanguloApp.App">
    <Application.Resources>

    </Application.Resources>
</Application>

App.xaml
using AreaRectanguloApp.Views;

namespace AreaRectanguloApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new AreaRectanguloPage();
    }
}
