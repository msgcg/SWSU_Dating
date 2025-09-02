using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace DATING_Dating.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class NoInternet : ContentPage
    {
        public NoInternet()
        {
            InitializeComponent();
            Label nonet = new Label
            {
                Text = "Нет подключения к интернету",
                TextColor = Color.Red,
                FontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label)),
                HorizontalOptions = LayoutOptions.Center
            };
            Content = nonet;
        }
    }
}

private double gradientOffset = 0.2; // Начальное значение смещения градиента анимации интерфейса
private double minOffset = 0.1; // Минимальное значение смещения градиента анимации интерфейса
private double maxOffset = 0.6; // Максимальное значение смещения градиента анимации интерфейса
private LinearGradientBrush gradientBrush; // Переменная для создания градиентного фона


Text = "Проверьте подключение к сети и повторите попытку",
Text = "Повторить",

