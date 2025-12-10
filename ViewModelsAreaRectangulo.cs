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