using System;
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
using System.Runtime.InteropServices;
using Plugin.Messaging;

namespace DATING_Dating.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegistrationPage : ContentPage
    {
        string name = GlobalVariables.Name;
        string password=GlobalVariables.Password;
        string Age=GlobalVariables.Age;
        string Interests = GlobalVariables.Interests;
        string Aboutme = GlobalVariables.Aboutme;
        string Zodiac=GlobalVariables.Zodiac;
        string Photourl = GlobalVariables.Photourl;
        string badhabbits = GlobalVariables.BadHabbits;
        string tgusername=GlobalVariables.Mytg;
        string sex = GlobalVariables.Mysex;
        int document = GlobalVariables.MyDoc;
        int ident=0;
        bool passed=false;

        Entry NameEntry, passwordEntry, AgeEntry, InterestsEntry, AboutmeEntry, ZodiacEntry, PhotourlEntry, tgusernameEntry, documentEntry, sexEntry;
        Button photoButton;
        Image photo;
        private AnketsService anketsService = new AnketsService();
        private async Task UpdateAnket()
        {
            // Данные анкеты из формы
            Ankets anketup = new Ankets();
            anketup.name = name;
            anketup.age = int.Parse(Age);
            anketup.zodiac = Zodiac;
            anketup.interests = Interests;
            anketup.aboutMe = Aboutme;
            if (string.IsNullOrEmpty(Photourl) || string.IsNullOrWhiteSpace(Photourl))
            {
                anketup.photoUrl = $"https://source.unsplash.com/{DateTime.Now:yyyy-MM-ddTHH-mm-ss}/daily.jpg";
            }
            else anketup.photoUrl = Photourl;
            anketup.liked = "";
            anketup.disliked = "";
            anketup.banned = "";
            anketup.chatWith = "";
            anketup.sex = sex;
            anketup.subscribe = false;
            anketup.password = password;
            anketup.tgusername = tgusername;
            if (string.IsNullOrEmpty(badhabbits) || (!(badhabbits == "false" || badhabbits == "true"))) anketup.badhabbits = "false";
            else anketup.badhabbits = badhabbits;
            anketup.latitude = "";
            anketup.longtitude = "";
            await anketsService.AddAnketAsync(anketup);


        }
        private async Task LoadMYAnketAsync()
        {
            AnketsService AnketsService = new AnketsService();
            // �������� ����� � �������� ��� ���������� ������ Ankets
            var anket = await AnketsService.GetAnketByTgusernameAsync(tgusername);


            // ��������� ����������
            ident = anket.id;
            password = anket.password;
            Application.Current.MainPage.DisplayAlert("����� ����������!",$"����������� � �������� ������������.\n��� �����: {ident}\n��� ������: {password}","�������� � ��������!");

        }
        private LinearGradientBrush gradientBrush; // Переменная для создания градиентного фона
        protected async override void OnAppearing()
        {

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
            await GetPassed();
            if (passed)
            {
                if(!(GlobalVariables.OFFPass=="already_passed")) await UpdateAnket();
                GlobalVariables.OFFPass = "already_passed";
                await LoadMYAnketAsync();

            }
            Label label = new Label
            {
                Text = "Регистрация",
                CharacterSpacing = 2,
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
            };

            Xamarin.Forms.Button floatingButton = new Xamarin.Forms.Button
            {
                Text = "?",
                FontSize = 18,
                TextColor = Color.White,
                //BackgroundColor = Color.FromHex("#808080"), // Серый цвет
                BackgroundColor = Color.Transparent, // Прозрачный фон
                Opacity = 1,
                BorderRadius = 40, // Круглые углы
                WidthRequest = 50,
                HeightRequest = 50,




            };
            floatingButton.Clicked += OnfloatingButtonClicked;
            floatingButton.Pressed += (sender, e) => ButtonPressed(sender);
            floatingButton.Released += (sender, e) => ButtonReleased(sender);
            
            // ���� �����
            NameEntry = new Entry { Placeholder = $"Ваше имя {name}" };
            passwordEntry = new Entry { Placeholder =$"Придумайте пароль\nНе используйте {password}", IsPassword = true };
            AgeEntry = new Entry { Placeholder = $"Дата рождения в виде 04.02.2001 {Age}" };
            sexEntry = new Entry { Placeholder = $"Ваш пол {sex}" };
            InterestsEntry = new Entry { Placeholder = $"Ваши интересы (коротко) {Interests}" };
            AboutmeEntry = new Entry { Placeholder = $"О себе (коротко) {Aboutme}" };
            ZodiacEntry = new Entry { Placeholder = $"Ваш знак зодиака {Zodiac}" };
            PhotourlEntry = new Entry { Placeholder = $"{Photourl}\nURl вашей фотографии профиля.\nПредпочтительно прямая ссылка на изображение.\n(Не обязательно, можете ввести что угодно)"};
            tgusernameEntry = new Entry { Placeholder = $"Ваш пользователь в Telegram {tgusername}" };
            documentEntry = new Entry { Placeholder = $"Номер документа\nДля идентификации (для доступа к БД)\n(Любые символы)\n{document}" };

            NameEntry.TextChanged += (sender, e) =>
            {
                name = NameEntry.Text;
                GlobalVariables.Name = name;
            };
            sexEntry.TextChanged += (sender, e) =>
            {
                sex = sexEntry.Text.Replace(" ", String.Empty);
                GlobalVariables.Mysex = sex;
            };
            passwordEntry.TextChanged += (sender, e) =>
            {
                password = Regex.Replace(passwordEntry.Text, @"[^\u0000-\u007F]+", string.Empty);
                GlobalVariables.Password = password;
            };

            AgeEntry.TextChanged += (sender, e) =>
            {
                Age = AgeEntry.Text.Replace(".", String.Empty).Replace(".", String.Empty).Replace(" ", String.Empty).TrimStart('0');
                GlobalVariables.Age = Age;
            };

            InterestsEntry.TextChanged += (sender, e) =>
            {
                Interests = InterestsEntry.Text;
                GlobalVariables.Interests = Interests;
            };

            AboutmeEntry.TextChanged += (sender, e) =>
            {
                Aboutme = AboutmeEntry.Text;
                GlobalVariables.Aboutme = Aboutme;
            };

            ZodiacEntry.TextChanged += (sender, e) =>
            {
                Zodiac = ZodiacEntry.Text.Replace(" ", String.Empty);
                GlobalVariables.Zodiac = Zodiac;
            };

            PhotourlEntry.TextChanged += (sender, e) =>
            {
                if (string.IsNullOrEmpty(PhotourlEntry.Text) || string.IsNullOrWhiteSpace(PhotourlEntry.Text))
                {
                    Photourl = $"https://source.unsplash.com/{DateTime.Now:yyyy-MM-ddTHH-mm-ss}/daily.jpg";
                }
                else
                {
                    Photourl = PhotourlEntry.Text.Replace(" ", String.Empty);
                    GlobalVariables.Photourl = Photourl;
                }
            };

            tgusernameEntry.TextChanged += (sender, e) =>
            {
                tgusername = (tgusernameEntry.Text).Replace("@",String.Empty).Replace(" ",String.Empty);
                GlobalVariables.Mytg = tgusername;
            };

            documentEntry.TextChanged += (sender, e) =>
            {
                string documentText = new string(documentEntry.Text.Where(char.IsDigit).ToArray());
                if (documentText.Length > 0 && documentText.Length < 10)
                {
                    document = int.Parse(documentText);
                    GlobalVariables.MyDoc = document;
                }
                else if (documentText.Length >= 10)
                {
                    documentEntry.Text = documentEntry.Text.Substring(0,9);
                    DisplayAlert("Внимание!", "Форма заполнена очень коротко.\nВы уверены, что вы продолжите?", "Продолжить");
                };

            };

            CheckBox badhabbitsMark = new CheckBox
            {
                Color = Color.Black,
                IsChecked = false
            };
            if ((!string.IsNullOrEmpty(badhabbits)) && (badhabbits == "false" || badhabbits == "true")) badhabbitsMark.IsChecked = Convert.ToBoolean(badhabbits);
            Label badhabbitslabel = new Label
            {
                Text = "Вредные привычки:",
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                FontAttributes = FontAttributes.Bold,
                FontSize = 12
            };
            Grid downGrid = new Grid();
            downGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            downGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            downGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5, GridUnitType.Star) });

            downGrid.Children.Add(badhabbitslabel, 0, 0);
            downGrid.Children.Add(badhabbitsMark, 1, 0);




            // ������ �������� ����������
            photoButton = new Button { Text = "��������� ���� ��������� � ��������� �� ��������", BackgroundColor = Color.Green, };
            photoButton.Clicked += OnPhotoButtonClicked;

            // ����� ��� ����������
            photo = new Image();

            Label submited = new Label 
            { 
                Text = $"����������� �������, ������ ����������� ���������� � ����� � �������(������,id) {ident} � ������� {password}",
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                BackgroundColor = Color.Green,
            };
            Label notsubmited = new Label
            {
                Text = "����������� ��������� ��� �� ���������,\n��������� ��� ��������� � ������������� �� ��. �����\nfaqhacks@mail.ru",
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.Black,
                BackgroundColor = Color.Red,
            };
            // ��������� ��������

            if (!passed)
            {
                StackLayout stack = new StackLayout
                {
                    
                    Padding = 20,
                    Children = { label, floatingButton, documentEntry, NameEntry,sexEntry,passwordEntry, AgeEntry, InterestsEntry, AboutmeEntry, ZodiacEntry, PhotourlEntry, tgusernameEntry,downGrid,photoButton,notsubmited}
                };
                ScrollView scrollView = new ScrollView { Content = stack };
                Content = scrollView;
            }
            else
            {
                StackLayout stack = new StackLayout
                {

                    Padding = 20,
                    Children = { label,submited }
                };
                ScrollView scrollView = new ScrollView { Content = stack };
                Content = scrollView;
            }


            badhabbitsMark.CheckedChanged += (sender, e) =>
            {
                GlobalVariables.BadHabbits = e.Value ? "true" : "false";
                badhabbits = e.Value ? "true" : "false";
                // ���������� ���������� badhabbits
            };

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
                    Text = "Пожалуйста, внимательно ознакомьтесь с правилами заполнения анкеты:"+  Environment.NewLine  + Environment.NewLine  +"• Заполняйте все поля в соответствии с правилами, приведенными в них."+ Environment.NewLine  +"• Заполнение должно быть честным и без нецензурных слов."+ Environment.NewLine  +"• Избегайте пошлости и грубых фраз в полях 'Ваши интересы' и 'Обо мне.'"+ Environment.NewLine  +"• В поле Telegram указывайте ваше настоящее username, состоящее из английских букв и символов."+ Environment.NewLine  +"• В поле 'Дата рождения' указывайте дату в формате день.месяц.год(например, 15.04.1995)."+ Environment.NewLine  +"• В поле аватар вам необходимо указать прямую ссылку на фото. Если таковой нет, можно использовать фото из интернета. Подробнее по ссылке " + Dating.Config.GetReadmeUrl() + Environment.NewLine  +"• После нажатия на кнопку Сохранить, администрация будет обязана подтвердить правильность заполненной анкеты, чтобы исключить не соответствие правилам, и сообщение с результатом вам обязательно придется."+  Environment.NewLine+  Environment.NewLine+"Во всех тех полях заполнение должно быть честным для пользователя. Иначе возможные меры наказания за это будут очень строгие.\n" +
                "Мы гарантируем безопасность хранения конфиденциальных сведений на наших серверах. Мы принимаем строгие технические меры безопасности, для защиты баз данных от несанкционированного доступа извне, а данные, передаваемые между, не сохраняются в сети, интернета.\n" +
                  "Мы обрабатываем сведения на всю жизненную. Когда профиль будет зарегистрирован, вы автоматически соглашаетесь на правила, и также будет отображаться на сайте.\n" +
                "Мы стараемся, чтобы вы могли получать сообщения от всех людей в Telegram, чтобы пользователи сервиса не теряли возможность вас связаться.\n" +
                  "Мы также не собираем данные пользователя для коммерческих выгоды и используем ваши для регистрации. Если вы хотите что-то дополнительно для регистрации, это укажите на нашем сервере.\n" +
                "Мы в состоянии проверить достоверность данных заполнения в соответствии с правилам ПД, и при регистрации на сайт заполнение должно быть честно иначе данные будут, удалены (если фейк), заблокирован(если фейк, если нет - проверка все пройдет) и т.д." +
                  Environment.NewLine  + Environment.NewLine  +"Спасибо за регистрацию!"+ Environment.NewLine  +"Заполняя приложение, вы соглашаетесь с правилами конфиденциальности, размещенными по ссылке: ",
                    FontSize = 16,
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
            //Navigation.RemovePage(App.Current.MainPage);

            Application.Current.MainPage = new RegistrationPage();
            


        }
        async void OnPhotoButtonClicked(object sender, EventArgs e)
        {
            //�������������� ����������
            var status = await Permissions.CheckStatusAsync<Permissions.StorageRead>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.StorageRead>();
            }


            
            //���������� ������� � ����� ������ �����������
            await AddAnketToVerifyAsync();

            // �������� ������ � �����������
            await SendSMTPMail();
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                DisplayAlert("Внимание!", "Форма заполнена очень коротко.\nВы уверены, что вы продолжите?", "Продолжить");
            });



        }

        public async Task SendSMTPMail()
        {

            var emailMessenger = CrossMessaging.Current.EmailMessenger;

            emailMessenger.SendEmail("faqhacks@mail.ru", $"NEED DATING VERIFICATION",
                "Проверьте свои параметры!!!\n\n\n"+
                $"Имя: {name}\n" +
                $"Пол: {sex}\n" +
                $"Документ: {document}\n" +
                $"Пароль: {password}\n" +
                $"Дата рождения: {Age}\n" +
                $"Обо мне: {Aboutme}\n" +
                $"Вредные привычки: {badhabbits}\n" +
                $"Интересы: {Interests}\n" +
                $"Знак зодиака: {Zodiac}\n" +
                $"Адрес фото: {Photourl}\n" +
                $"Ник телеграм: {tgusername}\n" +
                "!!!!!NEED VERIFICATION!!!!!"
                
                                     );


        }

        private readonly string verifyString = System.Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
        public async Task AddAnketToVerifyAsync()
        {

            // ������� ����������� � SQL Server
            using (var connection = new SqlConnection(verifyString))
            {
                // ��������� �����������
                await connection.OpenAsync();

                // ������� ������� ��� ���������� ������� � �����������
                using (var command = new SqlCommand("IF NOT EXISTS (SELECT * FROM VERIFY WHERE document = @document) INSERT INTO VERIFY (document, passed) VALUES (@document, @passed)", connection))
                {
                    // ��������� ��������� � ������������� �� �������� �� �������
                    command.Parameters.Add("@document", SqlDbType.Int).Value = document;
                    command.Parameters.Add("@passed", SqlDbType.Bit).Value = false;

                    // ��������� ������
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task GetPassed()
        {
            // ������� ����������� � SQL Server
            using (var connection = new SqlConnection(verifyString))
            {
                // ��������� �����������
                await connection.OpenAsync();

                // ������� ������� ��� ���������� ������� � ���������� @document
                using (var command = new SqlCommand("SELECT * FROM VERIFY WHERE document = @document", connection))
                {
                    // ��������� �������� � ������������� ��� ��������
                    command.Parameters.Add("@document", SqlDbType.Int).Value = document;

                    // ��������� ������ � �������� ������ SqlDataReader ��� ������ ������
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        // ���� ���� ������, ������ ��
                        if (await reader.ReadAsync())
                        {
                            // ������� ������ Ankets � ��������� ��� ������� �� ������� ������
                            passed = reader.GetBoolean(1);
                        }
                        
                    }
                }
            }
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
        public async Task GetIdent()
        {
            // ������� ����������� � SQL Server
            using (var connection = new SqlConnection(verifyString))
            {
                // ��������� �����������
                await connection.OpenAsync();

                // ������� ������� ��� ���������� ������� � ���������� @document
                using (var command = new SqlCommand("SELECT * FROM ANKETS WHERE tgusername = @tgusername", connection))
                {
                    // ��������� �������� � ������������� ��� ��������
                    command.Parameters.Add("@tgusername", SqlDbType.Int).Value = tgusername;

                    // ��������� ������ � �������� ������ SqlDataReader ��� ������ ������
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        // ���� ���� ������, ������ ��
                        if (await reader.ReadAsync())
                        {
                            // ������� ������ Ankets � ��������� ��� ������� �� ������� ������
                            ident = reader.GetInt32(0);
                        }
                    }
                }
            }
        }
       
    }
}

