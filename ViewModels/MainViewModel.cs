using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Examen_Mvvm.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // ----------------------------
        // VARIABLES OBSERVABLES
        // ----------------------------
        [ObservableProperty]
        private decimal producto1;

        [ObservableProperty]
        private decimal producto2;

        [ObservableProperty]
        private decimal producto3;

        [ObservableProperty]
        private decimal subtotal;

        [ObservableProperty]
        private int descuento;  // porcentaje (0, 10, 20, 30)

        [ObservableProperty]
        private decimal total;

        // ----------------------------
        // COMANDO: Calcular
        // ----------------------------
        [RelayCommand]
        private void Calcular()
        {
            try
            {
                Subtotal = Producto1 + Producto2 + Producto3;

                // Determinar el descuento según el rango
                if (Subtotal >= 1000 && Subtotal <= 4999.99m)
                    Descuento = 10;
                else if (Subtotal >= 5000 && Subtotal <= 9999.99m)
                    Descuento = 20;
                else if (Subtotal >= 10000 && Subtotal <= 19999.99m)
                    Descuento = 30;
                else
                    Descuento = 0;

                // Aplicar el descuento
                Total = Subtotal - (Subtotal * Descuento / 100);
            }
            catch (Exception)
            {
                // Si algo falla, reseteamos
                Subtotal = 0;
                Descuento = 0;
                Total = 0;
            }
        }

        // ----------------------------
        // COMANDO: Limpiar
        // ----------------------------
        [RelayCommand]
        private void Limpiar()
        {
            Producto1 = 0;
            Producto2 = 0;
            Producto3 = 0;
            Subtotal = 0;
            Descuento = 0;
            Total = 0;
        }
    }
}