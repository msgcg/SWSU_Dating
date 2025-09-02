using System.Collections.Generic;
using System.Linq;


using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Essentials;
using MongoDB.Driver.Core.Configuration;
using System.Data.SqlClient;
using System.Data;

using System.IO;
using Xamarin.Forms.Shapes;
using System.Text.RegularExpressions;
using System;



namespace DATING_Dating.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AnimationPage : ContentPage
    {
        private LinearGradientBrush gradientBrush; // Переменная для хранения градиентного фона

        public AnimationPage()
        {
            InitializeComponent();

            // Создаем градиентный фон
            SetupGradientBrush();


            Background = gradientBrush;

            // Создаем анимацию изменения цветов градиента
            var animation = new Animation(callback: d =>
            {
                // Используем синусоидальную функцию для плавного перехода цвета
                double phase = Math.Sin(d * 2 * Math.PI);

                // Изменяем цвет первого градиентного стопа
                gradientBrush.GradientStops[0].Color = Color.FromHsla((d + phase) % 1, 1, 0.5);

                // Изменяем цвет последнего градиентного стопа
                gradientBrush.GradientStops[2].Color = Color.FromHsla((d + 0.5 + phase) % 1, 1, 0.5);
            });

            // Запускаем анимацию с изменением от 0 до 1

            animation.Commit(this, "GradientAnimation", length: 75000, easing: Easing.Linear, repeat: () => true);
            Label label = new Label
            {
                Text = "Познакомимся? ",
                FontFamily = "MaxFont3",
                TextColor = Color.White,
                FontSize = 40,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.StartAndExpand
            };
           



            string text = "Dating App";
            int index = 0;
            Label label2 = new Label
            {
                FontFamily = "MaxFont2",
                TextColor = Color.Blue,
                FontSize = 90,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.EndAndExpand,
                Opacity = 0 // Начальная непрозрачность
            };

            Device.StartTimer(TimeSpan.FromMilliseconds(500), () =>
            {
                if (index < text.Length)
                {
                    label2.Text += text[index];
                    label2.FadeTo(1, 4000); // Плавное появление буквы
                    index++;
                    return true; // Продолжить таймер
                }
                else
                {
                    return false; // Остановить таймер
                }
            });
            Label label3 = new Label
            {
                Text = "Created by yourcompany",
                FontSize = 15,
                TextColor = Color.Gray,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.End,
                Padding = new Thickness(0, 0, 0, 20)
            };
            StackLayout stackLayout = new StackLayout
            {
                VerticalOptions = LayoutOptions.Center
            };

            stackLayout.Children.Add(label);
            stackLayout.Children.Add(label2);

            Grid grid = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
    {
        new RowDefinition { Height = GridLength.Star },
        new RowDefinition { Height = GridLength.Auto }
    }
            };

            grid.Children.Add(stackLayout, 0, 0);
            grid.Children.Add(label3, 0, 1);

            Content = grid;
        }   

        private void SetupGradientBrush()
        {
            gradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#00BFFF"), Offset = 0 });
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#7B68EE"), Offset = 0.5f });
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#8A2BE2"), Offset = 1 });
        }
    }

}   
//Максим Подорожный молодец, закончил страницу анимации

