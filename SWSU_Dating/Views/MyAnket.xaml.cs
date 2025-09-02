using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Plugin.Messaging;
using Xamarin.Essentials;
using Xamarin.Forms.Shapes;

namespace DATING_Dating.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyAnket : ContentPage
    {
        private LinearGradientBrush gradientBrush; // Переменная для создания градиентного фона
        MyAnketBackend MyAnketBackend = new MyAnketBackend();
        protected async override void OnAppearing()
        {
            base.OnAppearing();
            InitializeComponent();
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
        
            await MyAnketBackend.LoadMYAnketAsync();
            Label label = new Label
            {
                FontFamily = "Font1",
                Text = $"{MyAnketBackend.name} (id:{MyAnketBackend.id})",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };
            string pro = MyAnketBackend.name;

            if (pro.StartsWith("??"))
            {
                label.FontFamily = "MaxFont2";
            }
            else if (pro.StartsWith("?"))
            {
                label.FontFamily = "MaxFont3";
            }
            else
            {
                label.FontFamily = "Font1";
            }


            Label labeldown = new Label
            {
                Text = "Приветствую!\nЗаполните по желанию свои данные чтобы упростить поиск партнёра в сети.\nДля получения доступа к полному функционалу приобретите подписку.",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 7,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                HorizontalTextAlignment = TextAlignment.Center,
                TextColor = Color.FromHex("#008080"),
            };
            StackLayout stackLayout = new StackLayout();

            var displayInfo = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo;
            double screenWidth = displayInfo.Width;
            double imageViewWidth = (screenWidth - 40) / 2.5;

            Image image = new Image
            {
                Source = MyAnketBackend.photoUrl,
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                WidthRequest = imageViewWidth, // Устанавливаем ширину изображения
                HeightRequest = imageViewWidth - 190,
                
            };

            Button editButton = new Button
            {
                Text = "?????",
                BackgroundColor = Color.FromHex("#999999"), // Серый цвет
                Opacity = 0.9, // Полупрозрачность
                
                HorizontalOptions = LayoutOptions.End,
                CornerRadius = 10,
            };
            editButton.Background = gradientBrush;
            editButton.Pressed += (sender, e) => ButtonPressed(sender);
            editButton.Released += (sender, e) => ButtonReleased(sender);

            CheckBox badhabbitsMark = new CheckBox
            {
                Color = Color.Black,
                IsChecked = Convert.ToBoolean(MyAnketBackend.badhabbits)
            };

       
            badhabbitsMark.CheckedChanged += async (sender, e) =>
            {
                MyAnketBackend.badhabbits = e.Value ? "true" : "false"; // Установить переменную badhabbits
                // �������� ��������
                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
            };

            Label badhabbitslabel = new Label
            {
                Text = "Вредные привычки:",
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                FontAttributes = FontAttributes.Bold,
                FontSize = 10
            };

            
            /*Grid centergrid = new Grid();
            centergrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
           centergrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            centergrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
           centergrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            centergrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            centergrid.Children.Add(badhabbitslabel, 0, 0);
            centergrid.Children.Add(badhabbitsMark, 1, 0);
            centergrid.Children.Add(editButton, 1, 0);*/
            

            StackLayout centergrid = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.CenterAndExpand
            };
            centergrid.Children.Add( badhabbitslabel );
            centergrid.Children.Add(badhabbitsMark);
            centergrid.Children.Add(editButton);


            StackLayout editbut = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.CenterAndExpand
            };
            Button editNameButton = new Button
            {
                Text = "���",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.Gray,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,

            };
            editNameButton.Background = gradientBrush;
            editNameButton.Pressed += (sender, e) => ButtonPressed(sender);
            editNameButton.Released += (sender, e) => ButtonReleased(sender);


            Button ExitButton = new Button
            {
                Text = "�����",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.Red,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,

            };
            ExitButton.Background = gradientBrush;
            ExitButton.Pressed += (sender, e) => ButtonPressed(sender);
            ExitButton.Released += (sender, e) => ButtonReleased(sender);

            Button clearButton = new Button
            {
                Text = "�������� �������",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.Red,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
                WidthRequest = 125,
                HeightRequest = 25,

            };
            clearButton.Background = gradientBrush;
            clearButton.Pressed += (sender, e) => ButtonPressed(sender);
            clearButton.Released += (sender, e) => ButtonReleased(sender);


            Button deleteButton = new Button
            {
                Text = "������� �������",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.LightPink,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
                WidthRequest = 125,
                HeightRequest = 25,

            };
            deleteButton.Background = gradientBrush;
            deleteButton.Pressed += (sender, e) => ButtonPressed(sender);
            deleteButton.Released += (sender, e) => ButtonReleased(sender);

            StackLayout badbuttons = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.CenterAndExpand
            };
            Button passbutton = new Button
            {
                Text = "�������\n������",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.Gray,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
                WidthRequest = 100,
                HeightRequest = 20,
            };
            passbutton.Background = gradientBrush;
            passbutton.Pressed += (sender, e) => ButtonPressed(sender);
            passbutton.Released += (sender, e) => ButtonReleased(sender);

            Button sexbutton = new Button
            {
                Text = "���",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.Gray,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
            };
            sexbutton.Background = gradientBrush;
            sexbutton.Pressed += (sender, e) => ButtonPressed(sender);
            sexbutton.Released += (sender, e) => ButtonReleased(sender);

            Button tgbutton = new Button
            {
                Text = "Tg\nUsername",
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.Gray,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
            };
            tgbutton.Background = gradientBrush;
            tgbutton.Pressed += (sender, e) => ButtonPressed(sender);
            tgbutton.Released += (sender, e) => ButtonReleased(sender);


            Button font = new Button
            {
                Text = "����� �����",
                FontSize = 10,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
                WidthRequest = 100,
                HeightRequest = 20,
                FontAttributes = FontAttributes.Bold,

            };
            font.Background = gradientBrush;
            font.Pressed += (sender, e) => ButtonPressed(sender);
            font.Released += (sender, e) => ButtonReleased(sender);
            /*Button font2 = new Button
            {
                Text = "����� ?",
                FontSize = 13,
                TextColor = Color.Black,
                CornerRadius = 10,
                HorizontalOptions = LayoutOptions.Center,
                WidthRequest = 500,
                HeightRequest = 100

            };*/

            editbut.Children.Add(tgbutton);
            editbut.Children.Add(editNameButton);
            editbut.Children.Add(sexbutton);
            editbut.Children.Add(passbutton);

            badbuttons.Children.Add(clearButton);
            badbuttons.Children.Add(ExitButton);
            badbuttons.Children.Add(deleteButton);
            

            Label Font1 = new Label
            {
                Text = "���� PRO ����� �������� ����� �����! ",
                FontSize = 13,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center
            };
            if (MyAnketBackend.subscribe)
            {
                centergrid.Children.Add(font);

            }
            else
            {
                centergrid.Children.Add(Font1);

            }
            /*Label Font2 = new Label
            {
                Text = "����� ����� Pro ?",
                FontSize = 13,
            };
            if (MyAnketBackend.subscribe)
            {
                centergrid.Children.Add(font2, 3, 0);

            }
            else
            {
                centergrid.Children.Add(Font2, 3, 0);

            }*/


            Entry editabout = new Entry
            {
                TextColor = Color.Black,
                PlaceholderColor = Color.Gray,
                HorizontalTextAlignment = TextAlignment.Center,
                Placeholder = MyAnketBackend.aboutMe // ����������� - �����, ������������ �� ����� �������������
            };
            Label aboutlabel = new Label
            {
                Text = "��� ���",
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };
            Entry editinterests = new Entry
            {
                TextColor = Color.Black,
                PlaceholderColor = Color.Gray,
                HorizontalTextAlignment = TextAlignment.Center,
                Placeholder = MyAnketBackend.interests // ����������� - �����, ������������ �� ����� �������������
            };
            Label interestslabel = new Label
            {
                Text = "��������",
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };
            Entry editzodiac = new Entry
            {
                TextColor = Color.Gray,
                PlaceholderColor = Color.Gray,
                HorizontalTextAlignment = TextAlignment.Center,
                Placeholder = MyAnketBackend.zodiac // ����������� - �����, ������������ �� ����� �������������
            };
            Label zodiaclabel = new Label
            {
                Text = "���� �������",
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };
                Button buy = new Button
                {
                    Text = "������ Pro (350?)",
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                    BackgroundColor = Color.LightPink,
                    TextColor = Color.Black,
                    BorderRadius = 10

                };
                Label subscribepassed = new Label
                {
                    Text = "Pro �������",
                    FontAttributes = FontAttributes.Bold,
                    VerticalOptions = LayoutOptions.Start,
                    HorizontalOptions = LayoutOptions.Center,
                    TextColor = Color.Pink,
                };
            // �������� ������� ��������� ������ � ������ ���������
            editabout.TextChanged += OnAboutTextChanged;
            editinterests.TextChanged += OnInterestsTextChanged;
            editzodiac.TextChanged += OnZodiacTextChanged;

            tgbutton.Clicked += tgButton_Clicked;
            sexbutton.Clicked += sexButton_Clicked;
            ExitButton.Clicked += ExitButton_Clicked;
            editButton.Clicked += EditButton_Clicked;
            passbutton.Clicked += passbutton_Clicked;
            editNameButton.Clicked += EditNameButton_Clicked;
            buy.Clicked += Buy_Clicked;
            font.Clicked += Font_Clicked;
            //font2.Clicked += Font2_Clicked;



            clearButton.Clicked += clrButton_Clicked;
            deleteButton.Clicked += delButton_Clicked;

            StackLayout full = new StackLayout();


            
            full.Children.Add(image);
            full.Children.Add(centergrid);
            full.Children.Add(editbut);
            full.Children.Add(editabout);
            full.Children.Add(aboutlabel);
            full.Children.Add(editinterests);
            full.Children.Add(interestslabel);
            full.Children.Add(editzodiac);
            full.Children.Add(zodiaclabel);
            if (!MyAnketBackend.subscribe)
            {
                full.Children.Add(buy);

            }
            else
            {
                full.Children.Add(subscribepassed);

            }
            full.Children.Add(badbuttons);


            stackLayout.Children.Add(label);
            stackLayout.Children.Add(labeldown);
            stackLayout.Children.Add(full);

            ScrollView scrollView = new ScrollView
            {
                Content = stackLayout
            };
            Content = scrollView;


        }

       /* private async void Font1_Clicked(object sender, EventArgs e)
        {
            
            MyAnketBackend.name = MyAnketBackend.name.Replace("??", String.Empty).Replace("?", String.Empty);
            MyAnketBackend.name = "??" + MyAnketBackend.name + "??";
            
            
            await MyAnketBackend.UpdateAnket();
            Navigation.RemovePage(new MyAnket());
            Navigation.PushAsync(new MyAnket());
           

        }
        private async void Font2_Clicked(object sender, EventArgs e)
        {
            
            MyAnketBackend.name = MyAnketBackend.name.Replace("??",String.Empty).Replace("?", String.Empty);
            MyAnketBackend.name = "?" + MyAnketBackend.name + "?";
            
            
           
            await MyAnketBackend.UpdateAnket();
            Navigation.RemovePage(new MyAnket());
            Navigation.PushAsync(new MyAnket());
            

        }*/
        private async void Font_Clicked(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet("������ �����!", "�������", null, "����� ??", "����� ?");

            if (action == "����� ??")
            {
                MyAnketBackend.name = MyAnketBackend.name.Replace("??", String.Empty).Replace("?", String.Empty);
                MyAnketBackend.name = "??" + MyAnketBackend.name + "??";


                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
                DisplayAlert("����� �������!" ,"", "��");
            }
            else if (action == "����� ?")
            {
                MyAnketBackend.name = MyAnketBackend.name.Replace("??", String.Empty).Replace("?", String.Empty);
                MyAnketBackend.name = "?" + MyAnketBackend.name + "?";



                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
                DisplayAlert("����� �������!", "", "��");
            }
          
        }

        /*private Grid panel;
        private async void Font_Clicked(object sender, System.EventArgs e)
        {
            Grid panel = new Grid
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
                Margin = new Thickness(0, 8, 16, 8)
            };

            // ��������� ���������� ������� �� ������
            closeButton.Clicked += CloseButton_Clicked;
            closeButton.Pressed += (sender, e) => ButtonPressed(sender);
            closeButton.Released += (sender, e) => ButtonReleased(sender);

            // ��������� �������� � ������� ������
            topPanel.Children.Add(helpLabel, 0, 0);
            topPanel.Children.Add(closeButton, 1, 0);

            

            // ��������� ������� ������ � scrollable content � panel
            panel.Children.Add(topPanel, 0, 0);
            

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
            AbsoluteLayout.SetLayoutBounds(panel, new Xamarin.Forms.Rectangle(0.5, 0.5, 0.5, 0.5));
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
            //await panel.FadeTo(0, 1000);

            // ������� ������ �� ����������
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new MyAnket());


        }
        */


        private async void EditButton_Clicked(object sender, EventArgs e)
        {
            // ��� ����� �������������� �����������
            string userInput = await DisplayPromptAsync("Загрузка фотографии", "Нужна прямая ссылка на фото.\nЕсли фото из ВК,\nв настройках фото в интернете,\nнажать правой кнопкой\nи скопировать адресную строку вида sun9.userapi...\nПодробнее по ссылке " + Dating.Config.GetReadmeUrl(), "Сохранить", "Отмена", "https://photo.net/photo.jpg");

            if (!string.IsNullOrEmpty(userInput))
            {
                // ��������� �������� ���������� ���������
                MyAnketBackend.photoUrl = userInput;

                // �������� ��������
                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
            }
        }
        private async void EditNameButton_Clicked(object sender, EventArgs e)
        {
            // ��� ����� �������������� �����������
            string userInput = await DisplayPromptAsync("�������� ���", "�� ������ �� ��?", "���������", "������", "������ ���������");

            if (!string.IsNullOrEmpty(userInput))
            {
                // ��������� �������� ���������� ���������
                MyAnketBackend.name = userInput.Replace("??", String.Empty).Replace("?", String.Empty); ;
                
                // �������� ��������
                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
            }
        }
        private async void tgButton_Clicked(object sender, EventArgs e)
        {
            // ��� ����� �������������� �����������
            string userInput = await DisplayPromptAsync("�������� ������� Telegram", "����� ���������� username", "���������", "������", $"{MyAnketBackend.tgusername}");

            if (!string.IsNullOrEmpty(userInput))
            {
                // ��������� �������� ���������� ���������
                MyAnketBackend.tgusername = userInput.Replace("@", String.Empty); ;

                // �������� ��������
                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
            }
        }
        private async void sexButton_Clicked(object sender, EventArgs e)
        {
            // ��� ����� �������������� �����������
            string userInput = await DisplayPromptAsync("�������� ������������ ���", "����� ���� ��������� ���", "���������", "������", "�������/�������");

            if (!string.IsNullOrEmpty(userInput))
            {
                // ��������� �������� ���������� ���������
                MyAnketBackend.sex = userInput;

                // �������� ��������
                await MyAnketBackend.UpdateAnket();
                Navigation.RemovePage(new MyAnket());
                Navigation.PushAsync(new MyAnket());
            }
        }
        private async void passbutton_Clicked(object sender, EventArgs e)
        {
            // ��� ����� ������������
            string userInput = await DisplayPromptAsync("����� ����� ������", $"�������: {MyAnketBackend.password}", "���������", "������", "popakota");

            if (!string.IsNullOrEmpty(userInput))
            {
                // ��������� �������� ���������� ���������
                MyAnketBackend.password = userInput;

                // �������� ��������
                await MyAnketBackend.UpdateAnket();
            }
        }
        

        private async void ExitButton_Clicked(object sender, EventArgs e)
        {
            var action = await DisplayActionSheet(
                 "����� �� �������� ��� ��������� ������?",
                 null,
                 null,
                 "�����",
                 "������"
             );

            // ������������ ����� ������������
            if (action == "�����")
            {
                GlobalVariables.MyID = -1;
                GlobalVariables.MyDoc = 0;
                GlobalVariables.Mytg = "";
                GlobalVariables.Age = "";
                GlobalVariables.Aboutme = "";
                GlobalVariables.Zodiac = "";
                GlobalVariables.Interests = "";
                GlobalVariables.Password = "";
                GlobalVariables.Photourl = "";
                GlobalVariables.Name = "";
                GlobalVariables.Mysex = "";
                GlobalVariables.BadHabbits = "";
                GlobalVariables.OFFPass = "";
                Filters.agefromf = -1;
                Filters.agetof = -1;
                Filters.badhabfilter = "-1";
                Filters.disinteres = "-1";
                Filters.sexfilter = "-1";
                Filters.zodiacf = "-1";
                GlobalVariables.JustFilt = false;
            }

        }
        private async void clrButton_Clicked(object sender, EventArgs e)
        {
            var action = await DisplayActionSheet(
                 "�������� ��� �����, ����, �������� � ����?",
                 "��",
                "������",
                 null,
                 null
             );

            // ������������ ����� ������������
            if (action == "��")
            {
                MyAnketBackend.liked = "";
                MyAnketBackend.disliked = "";
                MyAnketBackend.banned = "";
                MyAnketBackend.chatWith = "";
                await MyAnketBackend.UpdateAnket() ;
            }

        }


        private async void delButton_Clicked(object sender, EventArgs e)
        {
            var action = await DisplayActionSheet(
                 "������� ��� �������?",
                 null,
                null,
                 "�������",
                 "������"
             );

            // ������������ ����� ������������
            if (action == "�������")
            {
                AnketsService AnketsService = new AnketsService();
                // ���������� ��� ����� ��� ��������� ������ �� id
                await AnketsService.DeleteAnketAsync(GlobalVariables.MyID);
                GlobalVariables.MyID = -1;
                GlobalVariables.MyDoc = 0;
                GlobalVariables.Mytg = "";
                GlobalVariables.Age = "";
                GlobalVariables.Aboutme = "";
                GlobalVariables.Zodiac = "";
                GlobalVariables.Interests = "";
                GlobalVariables.Password = "";
                GlobalVariables.Photourl = "";
                GlobalVariables.Name = "";
                GlobalVariables.Mysex = "";
                GlobalVariables.BadHabbits = "";
                GlobalVariables.OFFPass = "";
                Filters.agefromf = -1;
                Filters.agetof = -1;
                Filters.badhabfilter = "-1";
                Filters.disinteres = "-1";
                Filters.sexfilter = "-1";
                Filters.zodiacf = "-1";
                GlobalVariables.JustFilt = false;
                DisplayAlert("������� ������ � �������� ������������!", "��� ����������� ���������� ��������� ��������� �����������", "��");
            }

        }
        void OnAboutTextChanged(object sender, TextChangedEventArgs e)
        {
            MyAnketBackend.aboutMe = e.NewTextValue;
            MyAnketBackend.UpdateAnket() ;
        }
        void OnInterestsTextChanged(object sender, TextChangedEventArgs e)
        {
            MyAnketBackend.interests = e.NewTextValue;
            MyAnketBackend.UpdateAnket();
        }
        void OnZodiacTextChanged(object sender, TextChangedEventArgs e)
        {
            MyAnketBackend.zodiac = e.NewTextValue;
            MyAnketBackend.UpdateAnket();
        }
        private async void Buy_Clicked(object sender, EventArgs e)
        {


            bool readed = await DisplayAlert("��������!", "Pro �������� ������� � ������� ������� � ���� �����������:\n\n1) ������������� ������ �����.\n2) ������ ���������� �� ������������.\n\n����������� ���������� � ����������� ������ �������� ��������, ��� ����� ���� ���, ����, �����!\n����������� ����������� ������� �� ����� �������: ������ ���������� �� �����!\n����� ������ ��������� � ����������, ��������� ������ � ��������� ��������� ����.", "��������","������");
            if (readed)
            {

                Device.OpenUri(new Uri("https://yoomoney.ru/to/xxxxxx"));

                bool payed = await DisplayAlert("������", "�� ��������?", "��", "���");
                if (payed)
                {
                    var emailMessenger = CrossMessaging.Current.EmailMessenger;

                    emailMessenger.SendEmail("faqhacks@mail.ru", $"Get Pro for TGusername {MyAnketBackend.tgusername}", $"Пожалуйста, проверьте оплату от указанного аккаунта и активируйте статус Pro для TGusername={MyAnketBackend.tgusername}");


                }

            }
            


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

