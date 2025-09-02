using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System.Security.Cryptography;
using System.Net.Http;
using System.Threading;
using Xamarin.Essentials;
using SQLite;
using Xamarin.Forms.Shapes;
using Amazon.Auth.AccessControlPolicy;
using System.Runtime.CompilerServices;
using Plugin.Messaging;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;

namespace DATING_Dating.Views
{

    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AboutTHISAnketPopuP : ContentPage
    {
        AboutTHISAnketPopUpBackend AboutTHISAnketPopUpBackend = new AboutTHISAnketPopUpBackend();
        private AnketsService anketsService = new AnketsService();
        private ZodiacConverter ZodiacConverter = new ZodiacConverter();
        private LinearGradientBrush gradientBrush; // ���������� ��� �������� ������������ ����

        protected async override void OnAppearing()
        {
            await AboutTHISAnketPopUpBackend.LoadAnketAsync();
            base.OnAppearing();
            SetupGradientBrush();

            Background = gradientBrush;

            // ������� �������� ��������� ������ ���������
            var animation = new Animation(callback: d =>
            {
                // ���������� �������������� ������� ��� �������� �������� �����
                double phase = Math.Sin(d * 2 * Math.PI);

                // �������� ���� ������� ������������ �����
                gradientBrush.GradientStops[0].Color = Color.FromHsla((d + phase) % 1, 1, 0.5);

                // �������� ���� ���������� ������������ �����
                gradientBrush.GradientStops[2].Color = Color.FromHsla((d + 0.5 + phase) % 1, 1, 0.5);
            });

            // ��������� �������� � ���������� �� 0 �� 1
            animation.Commit(this, "GradientAnimation", length: 120000, easing: Easing.Linear, repeat: () => true);



            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Label label = new Label
            {
                Text = "������� ������",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };
            Label aboutanket = new Label
            {
                Text = AboutTHISAnketPopUpBackend.aboutanketinfo,
                FontAttributes = FontAttributes.Bold,

                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.Black,
            };
            Label sexlabel = new Label
            {
                Text = $"���: {AboutTHISAnketPopUpBackend.sexinfo}",
                FontAttributes = FontAttributes.Bold,

                FontSize = 9,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center,
            };
            Label nameofanket = new Label
            {
                Text = AboutTHISAnketPopUpBackend.nameofcurrent,
                FontAttributes = FontAttributes.Bold,

                FontSize = 18,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.Green,
            };
            Label interestsofanket = new Label
            {
                Text = $"��������: {AboutTHISAnketPopUpBackend.interestsanketinfo}",
                FontAttributes = FontAttributes.Italic,

                FontSize = 12,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center,
            };
            Label zodiacofanket = new Label
            {

                Text = $"���� �������: {ZodiacConverter.GetEmojiForZodiacSign(AboutTHISAnketPopUpBackend.zodiacanketinfo)}",
                FontAttributes = FontAttributes.Bold,

                FontSize = 12,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center,
            };
            Label badhabbitslabel = new Label
            {
                Text = "",
                FontAttributes = FontAttributes.None,

                FontSize = 10,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,

                HorizontalTextAlignment = TextAlignment.Center,
            };
            if (AboutTHISAnketPopUpBackend.badhabbitsofcurrent)
            {
                badhabbitslabel.TextColor = Color.Red;
                badhabbitslabel.Text = "���� ������� ��������";
            }
            else if (!AboutTHISAnketPopUpBackend.badhabbitsofcurrent)
            {
                badhabbitslabel.TextColor = Color.Green;
                badhabbitslabel.Text = "��� ������� ��������";
            };

            Xamarin.Forms.Button DisLike = new Xamarin.Forms.Button
            {
                Text = "?",
                FontSize = 22,
                BorderWidth = 1,
                BackgroundColor = Color.LightGray,
                TextColor = Color.DarkRed,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10
            };
            DisLike.Clicked += OnDisLikeClicked;
            DisLike.Background = gradientBrush;
            DisLike.Pressed += (sender, e) => ButtonPressed(sender);
            DisLike.Released += (sender, e) => ButtonReleased(sender);

            Xamarin.Forms.Button Message = new Xamarin.Forms.Button // ������� � ��������� ������ ������
            {
                Text = "???",
                FontSize = 22,
                BorderWidth = 1,
                BackgroundColor = Color.FromHex("#293133"),
                TextColor = Color.DarkBlue,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10
            };
            Message.Clicked += OnMessageClicked;
            Message.Background = gradientBrush;
            Message.Pressed += (sender, e) => ButtonPressed(sender);
            Message.Released += (sender, e) => ButtonReleased(sender);

            Xamarin.Forms.Button alert = new Xamarin.Forms.Button
            {
                Text = "������������",
                FontSize = 10,
                BorderWidth = 1,
                BackgroundColor = Color.LightPink,
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10,
            };
            alert.Clicked += OnAlertClicked;
            alert.Background = gradientBrush;
            alert.Pressed += (sender, e) => ButtonPressed(sender);
            alert.Released += (sender, e) => ButtonReleased(sender);



            var displayInfo = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo;
            double screenWidth = displayInfo.Width;
            double imageViewWidth = (screenWidth - 40) / 2;
            var image = new Image
            {
                Source = AboutTHISAnketPopUpBackend.photo,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                WidthRequest = imageViewWidth, // ������������� ������ �����������
                HeightRequest = imageViewWidth - 190
            };
            ScrollView scrollView = new ScrollView
            {
                Content = new StackLayout { Children = { label, image, nameofanket, sexlabel, aboutanket, badhabbitslabel, interestsofanket, zodiacofanket, DisLike, Message,alert } }
            };
            Content = scrollView;




        }


        private async void OnAlertClicked(object sender, System.EventArgs e)
        {
            var emailMessenger = CrossMessaging.Current.EmailMessenger;

            emailMessenger.SendEmail("faqhacks@mail.ru", $"������ �� ID: {AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}", $"����� ������� ������� ������������ {AboutTHISAnketPopUpBackend.tgusername} ID: {AboutTHISAnketPopUpBackend.identOfUserThatNowViewed} �� ��������� �������:");
            AboutTHISAnketPopUpBackend.liked = AboutTHISAnketPopUpBackend.liked.Replace($"#{AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}", String.Empty);
            AboutTHISAnketPopUpBackend.disliked = AboutTHISAnketPopUpBackend.disliked.Replace($"#{AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}", String.Empty);
            AboutTHISAnketPopUpBackend.disliked += $"#{AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}";
            //await Task.Delay(300);
            await AboutTHISAnketPopUpBackend.UpdateAnket();
            Navigation.RemovePage(new AboutTHISAnketPopuP());
            Navigation.RemovePage(new Likes());
            Navigation.PushAsync(new Likes());


        }

        private async void OnDisLikeClicked(object sender, System.EventArgs e)
        {
            Xamarin.Forms.Button DisLike = (Xamarin.Forms.Button)sender;
            
            AboutTHISAnketPopUpBackend.liked = AboutTHISAnketPopUpBackend.liked.Replace($"#{AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}", String.Empty);
            AboutTHISAnketPopUpBackend.disliked = AboutTHISAnketPopUpBackend.disliked.Replace($"#{AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}", String.Empty);
            AboutTHISAnketPopUpBackend.disliked += $"#{AboutTHISAnketPopUpBackend.identOfUserThatNowViewed}";
            //await Task.Delay(300);
            await AboutTHISAnketPopUpBackend.UpdateAnket();
            Navigation.RemovePage(new AboutTHISAnketPopuP());
            Navigation.RemovePage(new Likes());
            Navigation.PushAsync(new Likes());



        }
       
        private async void OnMessageClicked(object sender, System.EventArgs e)
        {
           
            AboutTHISAnketPopUpBackend.UpdateAnket();
            await TelegramChatHelper.OpenTelegramChat(AboutTHISAnketPopUpBackend.tgusername);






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
        private async void ButtonPressed(object sender)
        {
            Xamarin.Forms.Button button = (Xamarin.Forms.Button)sender;
            button.ScaleX = 0.8;
            button.ScaleY = 0.8;
            await Task.Delay(TimeSpan.FromSeconds(0.2));
            button.ScaleX = 1;
            button.ScaleY = 1;
        }

        private void ButtonReleased(object sender)
        {
            Xamarin.Forms.Button button = (Xamarin.Forms.Button)sender;
            button.ScaleX = 1;
            button.ScaleY = 1;
        }



    }
}

