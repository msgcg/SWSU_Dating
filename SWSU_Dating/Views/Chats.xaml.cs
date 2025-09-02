using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using MongoDB.Driver.Core.Configuration;
using Plugin.Messaging;
using Rg.Plugins.Popup.Extensions;
using DATING_Dating.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;

namespace DATING_Dating.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]

    public partial class Chats : ContentPage
    {
        int id;
        int ident;
        int currentident;
        string name;
        int age;
        string zodiac;
        string interests;
        string aboutMe;
        string photoUrl;
        string liked;
        string disliked;
        string banned;
        string chatWith;
        bool subscribe;
        private double gradientOffset = 0.2; // Начальное значение смещения градиента анимации интерфейса
        private double minOffset = 0.1; // Минимальное значение смещения градиента анимации интерфейса
        private double maxOffset = 0.6; // Максимальное значение смещения градиента анимации интерфейса
        private LinearGradientBrush gradientBrush; // Переменная для создания градиентного фона
        Dictionary<string, int> urlToIdMap = new Dictionary<string, int>();
        Dictionary<string, string> urlToNameMap = new Dictionary<string, string>();
        private AnketsService anketsService = new AnketsService();
        private async Task LoadMYAnketAsync()
        {
            AnketsService AnketsService = new AnketsService();
            // Получаем анкет и проверим его параметры Ankets
            var anket = await AnketsService.GetAnketByIdAsync(GlobalVariables.MyID);


            // Получаем анкет и проверим его параметры Ankets
            id = anket.id;
            name = anket.name;
            age = anket.age;
            zodiac = anket.zodiac;
            interests = anket.interests;
            aboutMe = anket.aboutMe;
            photoUrl = anket.photoUrl;
            liked = anket.liked;
            disliked = anket.disliked;
            banned = anket.banned;
            chatWith = anket.chatWith;
            subscribe = anket.subscribe;


        }
        private async Task UpdateAnket()
        {
            // ����� �������� �� ������
            Ankets anketup = new Ankets();
            int MYID = GlobalVariables.MyID; // ��������� �������� ���������� ����������
            anketup.id = MYID;
            anketup.name = name;
            anketup.age = age;
            anketup.zodiac = zodiac;
            anketup.interests = interests;
            anketup.aboutMe = aboutMe;
            anketup.photoUrl = photoUrl;
            anketup.liked = liked;
            anketup.disliked = disliked;
            anketup.banned = banned;
            anketup.chatWith = chatWith;
            anketup.subscribe = subscribe;

            await anketsService.UpdateAnketAsync(anketup);


        }
        private void Back()
        {


            // ������� ����������� ���, ��� ��� ���� ������
            gradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(1, 0),
                EndPoint = new Point(1, 1)
            };
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#00BFFF"), Offset = 0 });
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#4169E1"), Offset = (float)gradientOffset });
            //gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#9370DB"), Offset = (float)0.85 });
            //gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#EE82EE"), Offset = 1 });

            Background = gradientBrush;

        }
        ObservableCollection<string> imageUrls = new ObservableCollection<string>();
        protected async override void OnAppearing()
        {
            base.OnAppearing();
            InitializeComponent();
            Back();
            await LoadMYAnketAsync();
            




            // ������� ��������� ��� �������� URL-������� �����������


            /// ������ ����������� � ����� ���� ������ SQL �������
            string photourlQuery = $"SELECT photourl FROM ANKETS WHERE chatwith LIKE '%#{GlobalVariables.MyID}%'";
            string idQuery = $"SELECT id FROM ANKETS WHERE chatwith LIKE '%#{GlobalVariables.MyID}%'";
            string nameQuery = $"SELECT tgusername FROM ANKETS WHERE chatwith LIKE '%#{GlobalVariables.MyID}%'";

            string connectionString = Dating.Config.GetConnectionString() + ";MultipleActiveResultSets=True"; // Строка подключения

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open(); // ��������� ����������

                SqlCommand photourlCommand = new SqlCommand(photourlQuery, connection);
                SqlDataReader photourlReader = photourlCommand.ExecuteReader();

                SqlCommand nameCommand = new SqlCommand(nameQuery, connection);
                SqlDataReader nameReader = nameCommand.ExecuteReader();

                SqlCommand idCommand = new SqlCommand(idQuery, connection);
                SqlDataReader idReader = idCommand.ExecuteReader();

                // ������ ���������� �� ����� ��������
                while (idReader.Read() && photourlReader.Read() && nameReader.Read())
                {
                    int ident = (int)idReader["id"];
                    string url = photourlReader["photourl"].ToString();
                    string name = nameReader["tgusername"].ToString();
                    // ��������� �������� �� ������� ident � ������ disliked � ���� (�� �� �������� � �� ��������)
                    if (!(disliked.Contains($"#{ident}")) && !(banned.Contains($"#{ident}")))
                    {

                        if (!urlToIdMap.ContainsKey(url))
                        {
                            urlToIdMap.Add(url, ident);
                            urlToNameMap.Add(url, name);
                        }

                        if (!imageUrls.Contains(url))
                        {
                            imageUrls.Add(url);
                        } // ��������� url � imageUrls



                    }
                }

                photourlReader.Close();
                idReader.Close();
                nameReader.Close();
            }
            // ������� CollectionView ��� ����������� �������
            // �������� ������� ������
            var displayInfo = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo;
            double screenWidth = displayInfo.Width;
            double imageViewWidth = (screenWidth - 40) / 3; // ����� �� 3, ��� ��� � ��� ��� ����������� � ������, 40 - ��� ���� ��������, ��������

            CollectionView collectionView = new CollectionView
            {
                ItemsLayout = new GridItemsLayout(3, ItemsLayoutOrientation.Vertical), // ����������, ��� ����� ���������� 3 ���������� � ������
                ItemTemplate = new DataTemplate(() =>
                {
                    StackLayout layout = new StackLayout
                    {
                        Padding = new Thickness(5),
                        Spacing = 1,
                        VerticalOptions = LayoutOptions.CenterAndExpand,
                        HorizontalOptions = LayoutOptions.CenterAndExpand
                    };
                    Image image = new Image();
                    image.SetBinding(Image.SourceProperty, ".");
                    image.Aspect = Aspect.AspectFill;
                    image.WidthRequest = imageViewWidth;
                    image.HeightRequest = imageViewWidth - 190;

                    TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
                    tapGestureRecognizer.Tapped += OnImageTapped;
                    image.GestureRecognizers.Add(tapGestureRecognizer);

                    Label namer = new Label
                    {
                        Text = "����� �� ����������,\n ����� ������� ���", //������� ��� ���� �������� � �������
                        CharacterSpacing = 2,
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 8,
                        VerticalOptions = LayoutOptions.CenterAndExpand,
                        HorizontalOptions = LayoutOptions.CenterAndExpand,
                        HorizontalTextAlignment = TextAlignment.Center,
                        TextColor = Color.Black,
                    };
                    layout.Children.Add(image);
                    layout.Children.Add(namer);


                    Frame frame = new Frame
                    {
                        Content = layout,
                        CornerRadius = 10,
                        Margin = new Thickness(5),
                    };

                    return new Grid
                    {
                        Children = { frame }
                    };
                }),
                ItemsSource = imageUrls // ������������� �������� ������ ��� ����������� �����������

            };

            string text = "�������� ����";
            int index = 0;
            Label label = new Label
            {


                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                Opacity = 0 // ��������� ��������������

            };

            Device.StartTimer(TimeSpan.FromMilliseconds(200), () =>
            {
                if (index < text.Length)
                {
                    label.Text += text[index];
                    label.FadeTo(1, 3000);
                    index++;
                    return true; // ���������� ������
                }
                else
                {
                    return false; // ���������� ������
                }
            });

            /*Label label = new Label
            {
                Text = "�������� ����",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };*/
            Xamarin.Forms.Button floatingButton = new Xamarin.Forms.Button
            {
                Text = "?",
                FontSize = 18,
                TextColor = Color.White,
                //BackgroundColor = Color.FromHex("#808080"), // ����� ����
                BackgroundColor = Color.Transparent, // ���������� ���
                Opacity = 1,
                BorderRadius = 40, // ������� �����
                WidthRequest = 50,
                HeightRequest = 50,




            };
            floatingButton.Clicked += OnfloatingButtonClicked;
            floatingButton.Pressed += (sender, e) => ButtonPressed(sender);
            floatingButton.Released += (sender, e) => ButtonReleased(sender);







            AbsoluteLayout floatingButtonLayout = new AbsoluteLayout();
            floatingButtonLayout.Children.Add(floatingButton, new Xamarin.Forms.Rectangle(1, 1, -1, -1), AbsoluteLayoutFlags.PositionProportional);

            Grid Max = new Grid
            {

            };
            //Max.Children.Add(image, 0, 0);
            Max.Children.Add(floatingButtonLayout, 0, 0);
            Max.Children.Add(label, 0, 0);

            AbsoluteLayout.SetLayoutBounds(floatingButton, new Xamarin.Forms.Rectangle(1, 0.05, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));
            AbsoluteLayout.SetLayoutFlags(floatingButton, AbsoluteLayoutFlags.PositionProportional);

            // �������� ������ ������


            // ��������� ��������� ������ �� ������ ������� ������
            var animation = new Animation();
            animation.Add(0, 1, new Animation(v => AbsoluteLayout.SetLayoutBounds(floatingButton, new Xamarin.Forms.Rectangle(1 - v * 0.05, 0.05, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize)), 0.0, 1.0, Easing.SinOut));
            animation.Commit(this, "FloatingButtonAnimation", length: 1000);

            Content = new StackLayout { Children = { Max, collectionView } };
            ScrollView scrollView = new ScrollView
            {
                Content = collectionView
            };

            scrollView.Scrolled += OnScrollViewScrolled;

            // ��� ��� �������� �������� ���������

            gradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(1, 0),
                EndPoint = new Point(1, 1)
            };
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#00BFFF"), Offset = 0 });
            gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#4169E1"), Offset = (float)gradientOffset });
            //gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#9370DB"), Offset = (float)0.85 });
            //gradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#EE82EE"), Offset = 1 });

            Background = gradientBrush;

            // ��������� ���������� ������� ��� �������� ������ �� ��������

            var panGestureRecognizer = new PanGestureRecognizer();
            //panGestureRecognizer.PanUpdated += OnPanUpdated;
            scrollView.Content.GestureRecognizers.Add(panGestureRecognizer);
            this.Content.GestureRecognizers.Add(panGestureRecognizer);
            Content = new StackLayout { Children = { Max, scrollView } };
            void OnScrollViewScrolled(object sender, ScrolledEventArgs e)
            {
                double scrollY = e.ScrollY;
                double maxScroll = scrollView.ContentSize.Height - scrollView.Height;

                double newOffset = scrollY / maxScroll;
                newOffset = Math.Max(0.2, Math.Min(1, newOffset));

                Animation animation = new Animation();
                animation.Add(0, 1, new Animation(v => gradientBrush.GradientStops[1].Offset = (float)v, gradientBrush.GradientStops[1].Offset, newOffset));

                animation.Commit(this, "GradientAnimation", 16, 250, Easing.Linear, null);
            }


        }

        private async void OnImageTapped(object sender, EventArgs e)
        {
            Image tappedImage = (Image)sender;

            string index = Convert.ToString(tappedImage.Source).Replace("Uri: ", String.Empty);
            int index2 = urlToIdMap[index];
            string index3 = urlToNameMap[index];
            //DisplayAlert("DEBUG", index2, "GO!");
            GlobalVariables.LikesCurrentID = index2;
            GlobalVariables.GlobalTgUsername = index3;
            await HandleImageTapAsync();
        }
        // ����� ��� ��������� ������� �� �����������
        private async Task HandleImageTapAsync()
        {
            var action = await DisplayActionSheet(
                 "��� �� ������ �������?",
                 null,
                 null,
                 "������� ���",
                 "�������������",
                 "������������"
             );

            if (action == "������� ���")
            {
                // ������� ��������� ������
                await TelegramChatHelper.OpenTelegramChat(GlobalVariables.GlobalTgUsername);
            }

            if (action == "�������������")
            {
                banned = banned.Replace($"#{GlobalVariables.LikesCurrentID}", String.Empty);
                banned += $"#{GlobalVariables.LikesCurrentID}";
                disliked = disliked.Replace($"#{GlobalVariables.LikesCurrentID}", String.Empty);
                disliked += $"#{GlobalVariables.LikesCurrentID}";

                await UpdateAnket();
                Navigation.RemovePage(new Chats());
                Navigation.PushAsync(new Chats());


            }
            if (action == "������������")
            {
                var emailMessenger = CrossMessaging.Current.EmailMessenger;

                emailMessenger.SendEmail("faqhacks@mail.ru", $"������ �� ID: {GlobalVariables.LikesCurrentID}", $"����� ������� ������� ������������ {GlobalVariables.GlobalTgUsername} ID: {GlobalVariables.LikesCurrentID} �� ��������� �������:");
                banned = banned.Replace($"#{GlobalVariables.LikesCurrentID}", String.Empty);
                banned += $"#{GlobalVariables.LikesCurrentID}";
                disliked = disliked.Replace($"#{GlobalVariables.LikesCurrentID}", String.Empty);
                disliked += $"#{GlobalVariables.LikesCurrentID}";

                await UpdateAnket();
                Navigation.RemovePage(new Chats());
                Navigation.PushAsync(new Chats());
            }


        }
        private Grid panel;
        private
             AbsoluteLayout absoluteLayout;
        private async void OnfloatingButtonClicked(object sender, System.EventArgs e)
        {
            panel = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
    {
        new RowDefinition { Height = new GridLength(60) }, // ������ ������� ������
        new RowDefinition { Height = new GridLength(1, GridUnitType.Star) } // ������ ScrollView
    },
                BackgroundColor = Color.FromRgba(0, 0, 0, 0.5),
                Opacity = 0
            };

            // ������� ������� ������ � ������� � �������
            Grid topPanel = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
        {
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) }
        },
                BackgroundColor = Color.FromHex("#333333"),
                Opacity = 0.8,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.FillAndExpand

            };

            // ������� Label � ������� "������"
            /*string text = "����������� ??";
            int index = 0;
            Label helpLabel = new Label
            {
                
               
                FontSize = 20,
                TextColor = Color.White,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Margin = new Thickness(16, 8, 0, 8),
                
            };

            Device.StartTimer(TimeSpan.FromMilliseconds(100), () =>
            {
                if (index < text.Length)
                {
                    helpLabel.Text += text[index];
                    
                    index++;
                    return true; // ���������� ������
                }
                else
                {
                    return false; // ���������� ������
                }
            });*/
            Label helpLabel = new Label
            {
                Text = "����������� ??",
                FontSize = 20,
                TextColor = Color.White,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Margin = new Thickness(16, 8, 0, 8)
            };

            // ������� ������ ��� �������� ������
            Xamarin.Forms.Button closeButton = new Xamarin.Forms.Button
            {
                Text = "�������",
                TextColor = Color.White,
                BackgroundColor = Color.Gray,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,
                Margin = new Thickness(0, 8, 16, 8),
                CornerRadius = 10,
                BorderColor = Color.White,
                BorderWidth = 3
            };

            // ��������� ���������� ������� �� ������
            closeButton.Clicked += CloseButton_Clicked;
            closeButton.Pressed += (sender, e) => ButtonPressed(sender);
            closeButton.Released += (sender, e) => ButtonReleased(sender);

            // ��������� �������� � ������� ������
            topPanel.Children.Add(helpLabel, 0, 0);
            topPanel.Children.Add(closeButton, 1, 0);

            ScrollView contentScrollView = new ScrollView
            {
                Content = new StackLayout
                {

                    Children =
            {
                new Label
                {
                    Text = "��� ����������� ��������� ���, ��� �������� � �����������. " +
                           "����� �� ������� ���������� � ��������� ��������, " +
                           "���������� �� ������������� � ������ �� ����� ���������� �������."+  Environment.NewLine  + Environment.NewLine  + "�� ���������� �� �������� ����"+ Environment.NewLine  + Environment.NewLine  +"����� �� ������ ������� ������ �������������, � �������� �������������!"+ Environment.NewLine  +"����� �� ������, ����� ������� ��� � ������������� � telegram"+ Environment.NewLine +Environment.NewLine+"������ ������? ���� �� ����� faqhacks@mail.ru",
                    TextColor = Color.White
                }
            }
                }
            };

            // ��������� ������� ������ � scrollable content � panel
            panel.Children.Add(topPanel, 0, 0);
            panel.Children.Add(contentScrollView, 0, 1);

            // ������� ����� StackLayout ��� ���������� ������
            AbsoluteLayout absoluteLayout = new AbsoluteLayout
            {
                Children =
        {
            this.Content,
            panel
        }
            };

            // ������������� ������� ������
            AbsoluteLayout.SetLayoutBounds(panel, new Xamarin.Forms.Rectangle(0, 0, 1, 1));
            AbsoluteLayout.SetLayoutFlags(panel, AbsoluteLayoutFlags.All);

            // ������������� ����� AbsoluteLayout � �������� Content
            this.Content = absoluteLayout;

            // ��������� ��������� ������
            await panel.FadeTo(1, 1000);
        }
        private async void CloseButton_Clicked(object sender, EventArgs e)
        {
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Red;
            await Task.Delay(TimeSpan.FromSeconds(0.2));
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Gray;
            // ��������� ������������ ������
            await panel.FadeTo(0, 1000);

            // ������� ������ �� ����������
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Chats());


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



Text = "Чаты",
Text = "Назад",
Text = "Нет чатов",
Text = "Начните общение с пользователями",
Text = "Начать общение",
Text = "Удалить чат",
Text = "Удалить",
Text = "Отмена",
Text = "Чат удален",
Text = "Ок",


