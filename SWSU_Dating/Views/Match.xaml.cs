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

using System.Globalization;
using Amazon.Runtime.Documents;
using Plugin.Messaging;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;




namespace DATING_Dating.Views
{
    /*


    Используй identOfUserThatNowViewed как айди анкеты.
    private AnketRandom anketRandom = new AnketRandom(); получает данные из sql.
    #id#id#id в таком формате идет разделитель



    */
    [XamlCompilation(XamlCompilationOptions.Compile)]

    

    public partial class Match : ContentPage
    {
        
        //Filters Filters = new Filters();
        
        private LinearGradientBrush gradientBrush; // Переменная для хранения градиентного фона
        private LinearGradientBrush buttonGradientBrush;

        public ZodiacConverter ZodiacConverter = new ZodiacConverter();
        public MatchBackend MatchBackend = new MatchBackend();
        private Grid Max;
        private ScrollView scrollView;
        private Image image;

        private Slider YearSlider;
        private Label _valueLabel;//от какого возраста(в YearSlider.Value)

        private Slider YearSlider2;
        private Label _valueLabel2;// до какого возраста(в YearSlider2.Value)

        private Picker _picker;//пол в _picker.SelectedIndex

        private Picker _picker2;//вредные привычки в _picker2.SelectedIndex

        

        private Picker _picker3;//знак зодиака в _picker3.SelectedIndex

        private Xamarin.Forms.Entry _entry; // исключающтй интерес
        
        

        public Match()
        {
            InitializeComponent();

            SetupGradientBrush();

            Background = gradientBrush;

            GradientAnimationHelper.StartGradientAnimation(gradientBrush, this);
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
        private void SetupButtonGradientBrush()
        {
            buttonGradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1)
            };
            buttonGradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#FF0000"), Offset = 0 });
            //buttonGradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#7B68EE"), Offset = 0.5f });
            buttonGradientBrush.GradientStops.Add(new GradientStop { Color = Color.FromHex("#8E0606"), Offset = 1 });
        }

        protected async override void OnAppearing()
        {
            
            await MatchBackend.LoadRandomAnketAsync();
            base.OnAppearing();
            if (GlobalVariables.mysubscribecheck)
            {
                await MatchBackend.GetFormattedDistanceAsync(MatchBackend.viewanketlatitude, MatchBackend.viewanketlongtitude);
            }

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            string text = "Знакомства" ;
            int index = 0;
            Label label = new Label
            {
                FontFamily = "MaxFont3",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.White,
                Opacity = 0 // Начальная непрозрачность
            };

            Device.StartTimer(TimeSpan.FromMilliseconds(200), () =>
            {
                if (index < text.Length)
                {
                    label.Text += text[index];
                    label.FadeTo(1, 4000); // Плавное появление буквы
                    index++;
                    return true; // Продолжить таймер
                }
                else
                {
                    return false; // Остановить таймер
                }
            });
            /*Label label = new Label
            {
                Text="Знакомства" + Environment.NewLine,
                
                FontFamily = "MaxFont3",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.White,
            };*/
            Label aboutanket = new Label
            {
                
                Text = MatchBackend.aboutanketinfo,
                FontAttributes = FontAttributes.Bold,

                FontSize = 30,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                HorizontalTextAlignment = TextAlignment.Center,
                TextColor = Color.Black,
            };

            Label lengthto = new Label
            {
                Text = "",
                FontAttributes = FontAttributes.Bold,

                FontSize = 15,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center
            };
            if (!GlobalVariables.mysubscribecheck)
            {
                lengthto.Text = "Для отображения расстояния до этого пользователя\nкупи Pro в разделе своей анкеты.";
                lengthto.FontAttributes = FontAttributes.None;
            }
            else
            {
                if (!(MatchBackend.distanceto == null)) //костыль, чтобы давать уведомление о местоположении даже при обнулении этой настройки после обновления приложения.
                {
                    lengthto.Text = $"{MatchBackend.distanceto} до тебя";
                }
                else
                {
                    lengthto.Text = "Открой доступ к местоположению,\nчтобы видеть расстояние!\n(если уже открыт, пролистни анкету)";
                    
                }
            }

            Label badhabbitslabel = new Label
            {
                Text = "",
                FontAttributes = FontAttributes.None,

                FontSize = 15,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                
                HorizontalTextAlignment = TextAlignment.Center,
            };
            if (MatchBackend.viewanketbadhabbits)
            {
                badhabbitslabel.TextColor = Color.Red;
                badhabbitslabel.Text = "Есть вредные привычки";
            }
            else if (!MatchBackend.viewanketbadhabbits)
            {
                badhabbitslabel.TextColor = Color.Green;
                badhabbitslabel.Text = "Без вредных привычек";
            };

            Label sexlabel = new Label
            {
                Text = $"Пол: {MatchBackend.sexinfo}",
                FontAttributes = FontAttributes.Bold,

                FontSize = 15,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center,
            };

            
            Label nameofanket = new Label
            {
                //FontFamily = "MaxFont2",
                Text = $"{MatchBackend.nameofcurrent}, {MatchBackend.CalculateAge(MatchBackend.ageOfUserThatNowViewed)} ",
                FontAttributes = FontAttributes.Bold,

                FontSize = 40,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.Black,
            };
            string pro = MatchBackend.nameofcurrent;

            if (pro[0] == '⚔')
            {
                nameofanket.FontFamily = "MaxFont2";
            }
            else if (pro[0] == '✨')
            {
                nameofanket.FontFamily = "MaxFont3";
            }
           


            Label interestsofanket = new Label
            {
                Text =$"Интересы: {MatchBackend.interestsanketinfo}" ,
                FontAttributes = FontAttributes.Bold,

                FontSize = 15,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center,
            };

            Label zodiacofanket = new Label
            {
                
                Text = $"Знак зодиака: {ZodiacConverter.GetEmojiForZodiacSign(MatchBackend.zodiacanketinfo)}",
                FontAttributes = FontAttributes.Bold,

                FontSize = 15,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                HorizontalTextAlignment = TextAlignment.Center,
            };
            Grid buttonLayout = new Grid
            {
                ColumnDefinitions =
    {
        new ColumnDefinition { Width = GridLength.Auto },
        
       
        new ColumnDefinition { Width = GridLength.Auto }
    },
                RowDefinitions =
    {
        new RowDefinition { Height = GridLength.Auto }
    },
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.End
            };

            Xamarin.Forms.Button DisLike = new Xamarin.Forms.Button
            {
                Text = "👎",
                FontSize = 30,
                BorderWidth = 1,
                BackgroundColor = Color.LightGray,
                TextColor = Color.DarkRed,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10,
                WidthRequest = 100,
                HeightRequest = 100
            };
           // SetupButtonGradientBrush();
            DisLike.Background = gradientBrush;
           // GradientAnimationHelper.StartGradientAnimation(buttonGradientBrush, this);


            DisLike.Clicked += OnDisLikeClicked;
            DisLike.Pressed += (sender, e) => ButtonPressed(sender);
            DisLike.Released += (sender, e) => ButtonReleased(sender);


            Xamarin.Forms.Button Message = new Xamarin.Forms.Button // Создаем и добавляем третью кнопку
            {
                Text = "🗨️",
                FontSize = 22,
                BorderWidth = 1,
                BackgroundColor = Color.FromHex("#293133"),
                TextColor = Color.DarkBlue,
                BorderRadius = 10
            };
            Message.Background = gradientBrush;
            Message.Clicked += OnMessageClicked;
            Message.Pressed += (sender, e) => ButtonPressed(sender);
            Message.Released += (sender, e) => ButtonReleased(sender);

            Xamarin.Forms.Button Like = new Xamarin.Forms.Button
            {
                Text = "❤️‍🔥",
                FontSize = 30,
                BorderWidth = 1,
                BackgroundColor = Color.LightGray,
                TextColor = Color.DarkRed,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10,
                WidthRequest = 100,
                HeightRequest = 100
            };
            Like.Background = gradientBrush;
            Like.Clicked +=OnLikeClicked;
            Like.Pressed += (sender, e) => ButtonPressed(sender);
            Like.Released += (sender, e) => ButtonReleased(sender);


            Xamarin.Forms.Button Next = new Xamarin.Forms.Button
            {
                Text = "➡️",
                FontSize = 22,
                BorderWidth = 1,
                BackgroundColor = Color.FromHex("#293133"),
                TextColor = Color.DarkRed,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10
            };
            Next.Background = gradientBrush;
            Next.Clicked += OnNextClicked;
            Next.Pressed += (sender, e) => ButtonPressed(sender);
            Next.Released += (sender, e) => ButtonReleased(sender);


            Xamarin.Forms.Button alert = new Xamarin.Forms.Button
            {
                Text = "Пожаловаться",
                FontSize = 10,
                BorderWidth = 1,
                BackgroundColor = Color.LightPink,
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Center,
                BorderRadius = 10,
            };
            SetupButtonGradientBrush();
            alert.Background = buttonGradientBrush;

            alert.Clicked += OnAlertClicked;
            alert.Pressed += (sender, e) => ButtonPressed(sender);
            alert.Released += (sender, e) => ButtonReleased(sender);


            Xamarin.Forms.Button floatingButton = new Xamarin.Forms.Button
            {
                Text = "❓",
                FontSize = 18,
                TextColor = Color.White,
                //BackgroundColor = Color.FromHex("#808080"), // Серый цвет
                BackgroundColor = Color.Transparent, // Прозрачный фон
                Opacity = 1,
                BorderRadius = 40, // Круглая форма
                WidthRequest = 50,
                HeightRequest = 50,
               



            };
            floatingButton.Clicked += OnfloatingButtonClicked;
            floatingButton.Pressed += (sender, e) => ButtonPressed(sender);
            floatingButton.Released += (sender, e) => ButtonReleased(sender);

            Xamarin.Forms.Button Filtr = new Xamarin.Forms.Button
            {
                Text = "⚙️",
                FontSize = 18,
                
                //BackgroundColor = Color.FromHex("#808080"), // Серый цвет
                BackgroundColor = Color.Transparent, // Прозрачный фон
                Opacity = 1,
                BorderRadius = 40, // Круглая форма
                WidthRequest = 50,
                HeightRequest = 50,
            };

            Filtr.Clicked += OnFiltrClicked;
            Filtr.Pressed += (sender, e) => ButtonPressed(sender);
            Filtr.Released += (sender, e) => ButtonReleased(sender);







            AbsoluteLayout floatingButtonLayout = new AbsoluteLayout();
            floatingButtonLayout.Children.Add(floatingButton, new Xamarin.Forms.Rectangle(1, 1, -1, -1), AbsoluteLayoutFlags.PositionProportional);
            floatingButtonLayout.Children.Add(Filtr, new Xamarin.Forms.Rectangle(1, 1, -1, -1), AbsoluteLayoutFlags.PositionProportional);


            buttonLayout.Children.Add(DisLike, 0, 0); // DisLike в первую колонку
            buttonLayout.Children.Add(Message, 1, 1); // Message во вторую колонку
            buttonLayout.Children.Add(Like, 1, 0);
            buttonLayout.Children.Add(Next, 0, 1);


            var displayInfo = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo;
            double screenWidth = displayInfo.Width;
            double screenHeight = displayInfo.Height;

            var image = new Image
            {
                Source = MatchBackend.photo,
                Aspect = Aspect.AspectFill,
                VerticalOptions = LayoutOptions.FillAndExpand,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };


            Grid Max = new Grid
            {
                
            };
            //Max.Children.Add(image, 0, 0);
            Max.Children.Add(floatingButtonLayout, 0, 0);
            Max.Children.Add(label, 0, 0);
            
            


            ScrollView scrollView = new ScrollView { };
            StackLayout stackLayout;

            if (MatchBackend.nameofcurrent == "Анкеты закончились")
            {
                stackLayout = new StackLayout { Children = {  image, nameofanket, aboutanket } };
            }
            else
            {
                stackLayout = new StackLayout { Children = { image, nameofanket, aboutanket, sexlabel, lengthto,  badhabbitslabel, zodiacofanket, interestsofanket, buttonLayout, alert } };
            }

            // Добавляем floatingButtonGrid в stackLayout
            //stackLayout.Children.Add(floatingButtonLayout);
            // Устанавливаем начальное положение кнопки за пределами экрана
            AbsoluteLayout.SetLayoutBounds(floatingButton, new Xamarin.Forms.Rectangle(1, 0.05, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));
            AbsoluteLayout.SetLayoutFlags(floatingButton, AbsoluteLayoutFlags.PositionProportional);

            // Получаем ширину экрана
            

            // Анимируем появление кнопки из правой стороны экрана
            var animation = new Animation();
            animation.Add(0, 1, new Animation(v => AbsoluteLayout.SetLayoutBounds(floatingButton, new Xamarin.Forms.Rectangle(1 - v * 0.05, 0.05, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize)), 0.0, 1.0, Easing.SinOut));
            animation.Commit(this, "FloatingButtonAnimation", length: 1000);





            AbsoluteLayout.SetLayoutBounds(Filtr, new Xamarin.Forms.Rectangle(0, 0.05, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));
            AbsoluteLayout.SetLayoutFlags(Filtr, AbsoluteLayoutFlags.PositionProportional);

            // Получаем ширину экрана


            // Анимируем появление кнопки из лев стороны экрана
            var filtrAnimation = new Animation();
            filtrAnimation.Add(0, 1, new Animation(v => AbsoluteLayout.SetLayoutBounds(Filtr, new Xamarin.Forms.Rectangle(0 + v * 0.05, 0.05, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize)), 0.0, 1.0, Easing.SinOut));
            filtrAnimation.Commit(this, "FiltrAnimation", length: 1000);

            scrollView.Content = stackLayout;
           
            Content = new StackLayout { Children = { Max, scrollView} };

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
        new RowDefinition { Height = new GridLength(60) }, // Высота верхней панели
        new RowDefinition { Height = new GridLength(1, GridUnitType.Star) } // Высота ScrollView
    },
                BackgroundColor = Color.FromRgba(0, 0, 0, 0.5),
                Opacity = 0
            };

            // Создаем верхнюю панель с текстом и кнопкой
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

            // Создаем Label с текстом "Помощь"
            /*string text = "Руководство 🧐";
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
                    return true; // Продолжить таймер
                }
                else
                {
                    return false; // Остановить таймер
                }
            });*/
            Label helpLabel = new Label
            {
                Text = "Руководство 🧐",
                FontSize = 20,
                TextColor = Color.White,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Margin = new Thickness(16, 8, 0, 8)
            };

            // Создаем кнопку для закрытия панели
            Xamarin.Forms.Button closeButton = new Xamarin.Forms.Button
            {
                Text = "Закрыть",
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

           
            // Добавляем обработчик нажатия на кнопку
            closeButton.Clicked += CloseButton_Clicked;
            closeButton.Pressed += (sender, e) => ButtonPressed(sender);
            closeButton.Released += (sender, e) => ButtonReleased(sender);

            // Добавляем элементы в верхнюю панель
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
                    Text = "Это руководство расскажет вам, как работать с приложением. " +
                           "Здесь вы найдете информацию о различных функциях, " +
                           "инструкции по использованию и ответы на часто задаваемые вопросы."+ Environment.NewLine + Environment.NewLine+"ТЫ находишься на главной странице!"+ Environment.NewLine + Environment.NewLine +"Эта страница используется для просмотра анкет других пользователей."+ Environment.NewLine +" Вверху ты можешь видеть фотографию другого пользователя. Под ней расположена информация, которую оставил о себе пользователь."+ Environment.NewLine+ "Включи геолокацию, чтобы увидеть расстояние до этого пользователя! Если у тебя нет подписки PRO, ты не увидишь расстояние до этого пользователя."+ Environment.NewLine+ Environment.NewLine+"1. Кнопка ❤️‍🔥 - ты лайкаешь анкету пользователя и она будет отображаться на странице Мои Лайки."+ Environment.NewLine+"2. Кнопка 👎 - ты дизлайкаешь анкету пользователя."+ Environment.NewLine+"3. Кнопка 🗨️ - открывается чат в telegram с пользователем."+ Environment.NewLine+"4. Кнопка ➡️ - ты пропускаешь анкету этого пользователя. Он еще может тебе попасться! " + Environment.NewLine+"3. Кнопка ⚙️ - открываются фильтры поиска"+ Environment.NewLine+"5. Кнопка пожаловаться - ты отправляешь жалобу на этого пользователя. Не делай это без причины!"+ Environment.NewLine +Environment.NewLine+"Возник вопрос? Пиши на почту faqhacks@mail.ru"
                           ,
                    FontSize = 16,
                    TextColor = Color.White
                }
            }
                }
            };

            // Добавляем верхнюю панель и scrollable content в panel
            panel.Children.Add(topPanel, 0, 0);
            panel.Children.Add(contentScrollView, 0, 1);

            // Создаем новый StackLayout для размещения панели
            AbsoluteLayout absoluteLayout = new AbsoluteLayout
            {
                Children =
        {
            this.Content,
            panel
        }
            };

            // Устанавливаем размеры панели
            AbsoluteLayout.SetLayoutBounds(panel, new Xamarin.Forms.Rectangle(0, 0, 1, 1));
            AbsoluteLayout.SetLayoutFlags(panel, AbsoluteLayoutFlags.All);

            // Устанавливаем новый AbsoluteLayout в качестве Content
            this.Content = absoluteLayout;

            // Анимируем появление панели
            await panel.FadeTo(1, 1000);
        }

        private async void OnFiltrClicked(object sender, System.EventArgs e)
        {
            panel = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
    {
        new RowDefinition { Height = new GridLength(60) }, // Высота верхней панели
        new RowDefinition { Height = new GridLength(1, GridUnitType.Star) } // Высота ScrollView
    },
                BackgroundColor = Color.FromRgba(0, 0, 0, 0.5),
                Opacity = 0
            };

            // Создаем верхнюю панель с текстом и кнопкой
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
                Text = "Фильтр поиска анкет",
                FontSize = 20,
                TextColor = Color.White,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Start,
                Margin = new Thickness(16, 8, 0, 8)
            };

            // Создаем кнопку для закрытия панели
            Xamarin.Forms.Button closeButton = new Xamarin.Forms.Button
            {
                Text = "Закрыть\nи сбросить",
                FontSize= 10,
                TextColor = Color.White,
                BackgroundColor = Color.Gray,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,
                Margin = new Thickness(0, 8, 16, 8),
                CornerRadius = 10,
                BorderColor = Color.White,
                BorderWidth=3
            };
            Xamarin.Forms.Button Yes = new Xamarin.Forms.Button
            {
                Text = "Применить",
                TextColor = Color.White,
                BackgroundColor = Color.FromHex("#1164B4"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,
                WidthRequest = 120,
                HeightRequest = 50,
                CornerRadius = 10,
                BorderColor = Color.White,
                BorderWidth = 3

            };
            Yes.Clicked += Yes_Clicked;
            Yes.Pressed += (sender, e) => ButtonPressed(sender);
            Yes.Released += (sender, e) => ButtonReleased(sender);

            Xamarin.Forms.Button No = new Xamarin.Forms.Button
            {
                Text = "Сбросить",
                TextColor = Color.White,
                BackgroundColor = Color.FromHex("#EE204D"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.End,

                WidthRequest = 120,
                HeightRequest = 50,
                CornerRadius = 10,
                BorderColor = Color.White,
                BorderWidth = 3

            };
            No.Clicked += No_Clicked;
            No.Pressed += (sender, e) => ButtonPressed(sender);
            No.Released += (sender, e) => ButtonReleased(sender);


            // Добавляем обработчик нажатия на кнопку
            closeButton.Clicked += CloseButton_Clicked;
            closeButton.Pressed += (sender, e) => ButtonPressed(sender);
            closeButton.Released += (sender, e) => ButtonReleased(sender);

            // Добавляем элементы в верхнюю панель
            topPanel.Children.Add(helpLabel, 0, 0);
            topPanel.Children.Add(closeButton, 1, 0);
            Grid But = new Grid
            {
                ColumnDefinitions =
    {
        new ColumnDefinition { Width = GridLength.Auto },


        new ColumnDefinition { Width = GridLength.Auto }
    },
                RowDefinitions =
    {
        new RowDefinition { Height = GridLength.Auto }
    },
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.End
            };
            But.Children.Add(Yes, 0, 0);
            But.Children.Add(No, 1, 0);

            double agfrpickerlab = 16;
            if (GlobalVariables.JustFilt && Filters.agefromf>-1)
            {
                agfrpickerlab = Filters.agefromf;
            }
            else
            {
                agfrpickerlab= 16;
            };
            // Создание слайдера
            YearSlider = new Slider
            {
                Maximum = 100,
                Minimum = 16,
                Value = agfrpickerlab
            };
           YearSlider.ValueChanged += YearSlider_ValueChanged;

            // Создание метки для отображения значения
            _valueLabel = new Label
            {
                FontSize = 18,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                TextColor= Color.White,
                
            };
            UpdateValueLabel();

            double agtopickerlab = 100;
            if (GlobalVariables.JustFilt && Filters.agetof > -1)
            {
                agtopickerlab = Filters.agetof;
            }
            else
            {
                agtopickerlab = 100;
            };
            YearSlider2 = new Slider
            {
                Maximum = 100,
                Minimum = 16,
                Value = agtopickerlab
            };
            YearSlider2.ValueChanged += YearSlider_ValueChanged2;

            // Создание метки для отображения значения
            _valueLabel2 = new Label
            {
                FontSize = 18,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.White,
                
            };
            UpdateValueLabel2();


            string sexpickerlab = "Пол: не важен";
            if (GlobalVariables.JustFilt)
            {
                if(Filters.sexfilter=="муж") sexpickerlab = "Мужчины";
                else if (Filters.sexfilter == "жен") sexpickerlab = "Девушки";
            }
            else
            {
                sexpickerlab = "Пол: не важен";
            };
            
            _picker = new Picker
            {
                Title = sexpickerlab,
                TitleColor = Color.White,
                VerticalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.White
            };

            // Добавление элементов в список
            _picker.Items.Add("Пол: не важен");
            _picker.Items.Add("Пол: мужской");
            _picker.Items.Add("Пол: женский");

            // Обработка выбора элемента
            _picker.SelectedIndexChanged += Picker_SelectedIndexChanged;


            string bhpickerlab = "Вредные привычки: не важны";
            if (GlobalVariables.JustFilt)
            {
                if (Filters.badhabfilter == "true") bhpickerlab = "С вредными привычками";
                else if (Filters.badhabfilter == "false") bhpickerlab = "Без вредных привычек";
            }
            else
            {
                bhpickerlab = "Вредные привычки: не важны";
            };
            _picker2 = new Picker
            {
                Title = bhpickerlab,
                TitleColor = Color.White,
                VerticalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.White
            };

            // Добавление элементов в список
            _picker2.Items.Add("Вредные привычки: не важны");
            _picker2.Items.Add("Без вредных привычек");
            _picker2.Items.Add("С вредными привычками");

            // Обработка выбора элемента
            _picker2.SelectedIndexChanged += Picker2_SelectedIndexChanged;


            string zzpickerlab = "Знак зодиака: не важен";
            if (GlobalVariables.JustFilt)
            {
                if (Filters.zodiacf == "♋") zzpickerlab = "Рак";
                else if (Filters.zodiacf == "♐") zzpickerlab = "Стрелец";
                else if (Filters.zodiacf == "♎") zzpickerlab = "Весы";
                else if (Filters.zodiacf == "♈") zzpickerlab = "Овен";
                else if (Filters.zodiacf == "♌") zzpickerlab = "Лев";
                else if (Filters.zodiacf == "♏") zzpickerlab = "Скорпион";
                else if (Filters.zodiacf == "♓") zzpickerlab = "Рыбы";
                else if (Filters.zodiacf == "♉") zzpickerlab = "Телец";
                else if (Filters.zodiacf == "♊") zzpickerlab = "Близнецы";
                else if (Filters.zodiacf == "♍") zzpickerlab = "Дева";
                else if (Filters.zodiacf == "♒") zzpickerlab = "Водолей";
                else if (Filters.zodiacf == "♑") zzpickerlab = "Козерог";

            }
            else
            {
                zzpickerlab = "Знак зодиака: не важен";
            };
            _picker3 = new Picker
            {
                Title = zzpickerlab,
                TitleColor = Color.White,
                VerticalOptions = LayoutOptions.CenterAndExpand,
                TextColor = Color.White
            };

            // Добавление элементов в список
            _picker3.Items.Add("Знак зодиака: не важен");
            _picker3.Items.Add("Рак");
            _picker3.Items.Add("Стрелец");
            _picker3.Items.Add("Весы");
            _picker3.Items.Add("Овен");
            _picker3.Items.Add("Лев");
            _picker3.Items.Add("Скорпион");
            _picker3.Items.Add("Рыбы");
            _picker3.Items.Add("Телец");
            _picker3.Items.Add("Близнецы");
            _picker3.Items.Add("Дева");
            _picker3.Items.Add("Водолей");
            _picker3.Items.Add("Козерог");




            // Обработка выбора элемента
            _picker3.SelectedIndexChanged += Picker3_SelectedIndexChanged;

            string eipickerlab = "Исключающий\n(лишний) интерес: ";
            if (GlobalVariables.JustFilt)
            {
                eipickerlab = $"Исключающий\n(лишний) интерес: {Filters.disinteres.Replace("-1",String.Empty)}";
            }
            else
            {
                eipickerlab = "Исключающий\n(лишний) интерес: ";
            };
            _entry = new Xamarin.Forms.Entry
            {
                Placeholder = eipickerlab,
                PlaceholderColor = Color.White,
                TextColor = Color.White,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };

            // Обработка ввода текста
            _entry.TextChanged += Entry_TextChanged;



            ScrollView contentScrollView = new ScrollView
            {
                Content = new StackLayout
                {

                    Children = { _valueLabel, YearSlider, _valueLabel2, YearSlider2, _picker, _picker2, _picker3, _entry, But }
            
                
            
                }
            };

            // Добавляем верхнюю панель и scrollable content в panel
            panel.Children.Add(topPanel, 0, 0);
            panel.Children.Add(contentScrollView, 0, 1);
            

            // Создаем новый StackLayout для размещения панели
            AbsoluteLayout absoluteLayout = new AbsoluteLayout
            {
                Children =
        {
            this.Content,
            panel
        }
            };

            // Устанавливаем размеры панели
            AbsoluteLayout.SetLayoutBounds(panel, new Xamarin.Forms.Rectangle(0, 0, 1, 1));
            AbsoluteLayout.SetLayoutFlags(panel, AbsoluteLayoutFlags.All);

            // Устанавливаем новый AbsoluteLayout в качестве Content
            this.Content = absoluteLayout;

            // Анимируем появление панели
            await panel.FadeTo(1, 1000);
        }
        private async void CloseButton_Clicked(object sender, EventArgs e)
        {
            Filters.agefromf = -1;
            Filters.agetof = -1;
            Filters.badhabfilter = "-1";
            Filters.disinteres = "-1";
            Filters.sexfilter = "-1";
            Filters.zodiacf = "-1";
            GlobalVariables.JustFilt = false;

            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Red;
            await Task.Delay(TimeSpan.FromSeconds(0.2));
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Gray;
            // Анимируем исчезновение панели
            await panel.FadeTo(0, 1000);

            // Удаляем панель из интерфейса
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());


        }

        private void Entry_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Получение введенного текста
            Filters.disinteres = e.NewTextValue;
           
        }

        private void Picker_SelectedIndexChanged(object sender, EventArgs e)//пол
        {
            if (_picker.SelectedIndex != -1)
            {
                // Получение выбранного элемента
                string selectedItem = _picker.Items[_picker.SelectedIndex];
                // Макс твоя логика обработки выбранного элемента
                if (selectedItem == "Пол: мужской") Filters.sexfilter = "муж";
                else if (selectedItem == "Пол: женский") Filters.sexfilter = "жен";
                else if (selectedItem == "Пол: не важен") Filters.sexfilter = "-1";
            }
        }

        private void Picker2_SelectedIndexChanged(object sender, EventArgs e)//привыычки
        {
            if (_picker2.SelectedIndex != -1)
            {
                // Получение выбранного элемента
                string selectedItem = _picker2.Items[_picker2.SelectedIndex];
                // Макс твоя логика обработки выбранного элемента
                //Xamarin.Forms.Application.Current.MainPage.DisplayAlert($"", $"{selectedItem}", "c");
                if (selectedItem == "Без вредных привычек") Filters.badhabfilter = "false";
                else if (selectedItem == "С вредными привычками") Filters.badhabfilter = "true";
                else if (selectedItem == "Вредные привычки: не важны") Filters.badhabfilter = "-1";
            }
        }

        private void Picker3_SelectedIndexChanged(object sender, EventArgs e)//зд(золотой дождь)
        {
            if (_picker3.SelectedIndex != -1)
            {
                // Получение выбранного элемента
                string selectedItem = _picker3.Items[_picker3.SelectedIndex];
                // Макс твоя логика обработки выбранного элемента
                if (selectedItem == "Рак") Filters.zodiacf = "♋";
                else if (selectedItem == "Стрелец") Filters.zodiacf = "♐";
                else if (selectedItem == "Весы") Filters.zodiacf = "♎";
                else if (selectedItem == "Овен") Filters.zodiacf = "♈";
                else if (selectedItem == "Лев") Filters.zodiacf = "♌";
                else if (selectedItem == "Скорпион") Filters.zodiacf = "♏";
                else if (selectedItem == "Рыбы") Filters.zodiacf = "♓";
                else if (selectedItem == "Телец") Filters.zodiacf = "♉";
                else if (selectedItem == "Близнецы") Filters.zodiacf = "♊";
                else if (selectedItem == "Дева") Filters.zodiacf = "♍";
                else if (selectedItem == "Водолей") Filters.zodiacf = "♒";
                else if (selectedItem == "Козерог") Filters.zodiacf = "♑";
                else if (selectedItem == "Знак зодиака: не важен") Filters.zodiacf = "-1";
            }
        }

        private void YearSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            // Обработка изменения значения слайдера
            UpdateValueLabel();
        }

        private void UpdateValueLabel()
        {
            string value = $"{YearSlider.Value:F0}";
            _valueLabel.Text = $"От {YearSlider.Value:F0} лет";
            Filters.agefromf = int.Parse(value);

        }

        private void YearSlider_ValueChanged2(object sender, ValueChangedEventArgs e)
        {
            // Обработка изменения значения слайдера
            UpdateValueLabel2();
        }

        private void UpdateValueLabel2()
        {
            string value = $"{YearSlider2.Value:F0}";
            _valueLabel2.Text = $"До {YearSlider2.Value:F0} лет";
            Filters.agetof = int.Parse(value);
        }

        



        private async void Yes_Clicked(object sender, EventArgs e)
        {
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Green;
            await Task.Delay(TimeSpan.FromSeconds(0.2));
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Gray;
            GlobalVariables.JustFilt = true;
            DisplayAlert("Анкеты отсортированы!", "", "ОК");
            // Анимируем исчезновение панели
            await panel.FadeTo(0, 1000);

            // Удаляем панель из интерфейса
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());


        }
        private async void No_Clicked(object sender, EventArgs e)
        {
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Red;
            await Task.Delay(TimeSpan.FromSeconds(0.2));
            (sender as Xamarin.Forms.Button).BackgroundColor = Color.Gray;
            Filters.agefromf = -1;
            Filters.agetof = -1;
            Filters.badhabfilter = "-1";
            Filters.disinteres = "-1";
            Filters.sexfilter = "-1";
            Filters.zodiacf = "-1";
            GlobalVariables.JustFilt = false;
            DisplayAlert("Фильтры сброшены!", "", "ОК");
            YearSlider2.Value = 100;
            YearSlider.Value = 16;
            _picker.SelectedIndex = 0;
            _picker2.SelectedIndex = 0;
            _picker3.SelectedIndex = 0;

            // Удаляем панель из интерфейса
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());



        }



        private async void OnAlertClicked(object sender, System.EventArgs e)
        {
            var emailMessenger = CrossMessaging.Current.EmailMessenger;

            emailMessenger.SendEmail("faqhacks@mail.ru", $"ЖАЛОБА НА ID: {MatchBackend.identOfUserThatNowViewed}", $"Прошу удалить аккаунт пользователя {MatchBackend.nameofcurrent} ID: {MatchBackend.identOfUserThatNowViewed} по следующей причине:");
            MatchBackend.liked = MatchBackend.liked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.disliked = MatchBackend.disliked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.disliked += $"#{MatchBackend.identOfUserThatNowViewed}";
            //await Task.Delay(300);
            await MatchBackend.UpdateAnket();
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());


        }
        private async void OnLikeClicked(object sender, System.EventArgs e)
        {
            Xamarin.Forms.Button Like = (Xamarin.Forms.Button)sender;
            await Like.FadeTo(0, 200);
            Like.FontFamily = "MaxFont2";
            Like.TextColor = Color.White;
            Like.FontSize = 20;
            Like.Text = "Ждем взаимку!";
            await Like.FadeTo(1, 200);
            MatchBackend.liked = MatchBackend.liked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.disliked = MatchBackend.disliked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.liked += $"#{MatchBackend.identOfUserThatNowViewed}";
            //await Task.Delay(300);
           // Like.Text = "❤️‍🔥";
            //DisplayAlert("DEBUG", liked+" ident="+ identOfUserThatNowViewed, "GO!");
            await MatchBackend.UpdateAnket();
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());


        }
        private async void OnDisLikeClicked(object sender, System.EventArgs e)
        {
            Xamarin.Forms.Button DisLike = (Xamarin.Forms.Button)sender;
            await DisLike.FadeTo(0, 200);
            DisLike.FontFamily = "MaxFont2";
            DisLike.TextColor = Color.White;
            DisLike.FontSize = 20;
            DisLike.Text = "Поищем еще!";
            await DisLike.FadeTo(1, 200);
            MatchBackend.liked = MatchBackend.liked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.disliked = MatchBackend.disliked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.disliked += $"#{MatchBackend.identOfUserThatNowViewed}";
            //await Task.Delay(300);
            await MatchBackend.UpdateAnket();
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());



        }
        private async void OnNextClicked(object sender, System.EventArgs e)
        {
            Xamarin.Forms.Button Next = (Xamarin.Forms.Button)sender;
            await Next.FadeTo(0, 200);
            Next.FontFamily = "MaxFont2";
            Next.TextColor = Color.White;
            Next.FontSize = 15;
            Next.Text = "Следующий!";
            await Next.FadeTo(1, 200);
            Navigation.RemovePage(App.Current.MainPage);
            Navigation.PushAsync(new Match());
            await MatchBackend.UpdateLOC();

        }
        private async void OnMessageClicked(object sender, System.EventArgs e)
        {
            Xamarin.Forms.Button Message = (Xamarin.Forms.Button)sender;
            await Message.FadeTo(0, 200);
            Message.FontFamily = "MaxFont2";
            Message.TextColor = Color.White;
            Message.FontSize = 15;
            Message.Text = "Пообщаемся!";
            await Message.FadeTo(1, 200);
            MatchBackend.liked = MatchBackend.liked.Replace($"#{MatchBackend.identOfUserThatNowViewed}", String.Empty);
            MatchBackend.liked += $"#{MatchBackend.identOfUserThatNowViewed}";

            MatchBackend.UpdateAnket();
            await TelegramChatHelper.OpenTelegramChat(MatchBackend.tgusername);
           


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
        public class GradientAnimationHelper
        {
            private static Animation _animation;

            public static void StartGradientAnimation(GradientBrush gradientBrush, IAnimatable owner)
            {
                _animation = new Animation(callback: d =>
                {
                    // Используем синусоидальную функцию для плавного перехода цвета
                    double phase = Math.Sin(d * 2 * Math.PI);

                    // Изменяем цвет первого градиентного стопа
                    gradientBrush.GradientStops[0].Color = Color.FromHsla((d + phase) % 1, 1, 0.5);

                    // Изменяем цвет последнего градиентного стопа
                    gradientBrush.GradientStops[2].Color = Color.FromHsla((d + 0.5 + phase) % 1, 1, 0.5);
                });

                // Запускаем анимацию с изменением от 0 до 1
                _animation.Commit(owner, "GradientAnimation", length: 350000, easing: Easing.Linear, repeat: () => true);
            }

           
        }

    }

       




    
}