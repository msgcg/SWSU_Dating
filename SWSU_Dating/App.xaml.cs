
using DATING_Dating.Views;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.IO;
using Rg.Plugins.Popup.Pages;
using Xamarin.Essentials;
using Xamarin.Forms.PlatformConfiguration;
using System.Threading.Tasks;
using System.Threading;


namespace DATING_Dating
{


    public partial class App : Application
    {


        public App()
        {
            InitializeComponent();
            



        }
        public bool IsInternetAvailable()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                // �������� ��������
                return true;
            }
            else
            {
                // �������� �����������
                return false;
            }
        }
        protected override async void OnStart()
        {
            base.OnStart();

            IsInternet();
        }
 
        private async void IsInternet()
        {
            if (IsInternetAvailable() && GlobalVariables.MyID == -1)
            {
                MainPage = new AnimationPage();
                await Task.Delay(4000);
                MainPage = new RegistrationPage();
            }
            if (!IsInternetAvailable())
            {
                MainPage = new NoInternet();
                await Application.Current.MainPage.DisplayAlert("�� �� ���������� � ����!", "��� ������ ���������� ��������� ��������!", "��");
            }
            if (IsInternetAvailable() && GlobalVariables.MyID != -1)
            {
                MatchBackend MatchBackend = new MatchBackend();
                MainPage = new AnimationPage();
                await Task.Delay(2000);


                await MatchBackend.GetFormattedDistanceAsync("100", "100");
               
                MainPage = new AppShell();

            }

            var status = await Permissions.CheckStatusAsync<Permissions.StorageRead>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.StorageRead>();
            }
            // ���������� ����������� ���� ��� ������ ����������
            

            if (GlobalVariables.MyID == -1 && IsInternetAvailable())
            {
                // ���������� ���������� ���� �����
                ShowLoginDialog();

            }
          

        }

        private async void ShowLoginDialog()
        {


            string result = await Application.Current.MainPage.DisplayActionSheet("���� ��� �����������", null, null, "����", "�����������");
           
            if (result == "����")
            {
                await Application.Current.MainPage.DisplayAlert("����", "������ ��� ����� ���������� �����.\n�������� �����������.\n��������� �� ��� ������������� � Cancel ��� ������, ��� ���� �� ��� �� ����������������.\n�� ����������� ������� enter � �� �������� �� ����������, ��� ������� ����������!!!", "���������!");
                string userIdInput = await Application.Current.MainPage.DisplayPromptAsync("����", "������� ��� ID:");
                string passwordInput = await Application.Current.MainPage.DisplayPromptAsync("����", "������� ��� ������:");

                if (!string.IsNullOrEmpty(userIdInput) && !string.IsNullOrEmpty(passwordInput))
                {
                    int userId;
                    if (int.TryParse(userIdInput, out userId))
                    {
                        bool loginSuccess = await CheckUserCredentials(userId, passwordInput);
                        if (loginSuccess)
                        {
                            // ���� �������� �������
                            GlobalVariables.MyID = userId;

                            MainPage = new AppShell();
                            // ������� � ��������� ����������� ����������
                        }
                        else
                        {
                            // ������ �����, ����������� �����������
                            RegisterNewUser();
                        }
                    }
                }
            }
            else if (result == "�����������")
            {
                MainPage = new RegistrationPage();
            }

        }


        private async Task<bool> CheckUserCredentials(int id, string password)
        {
            AnketsService AnketsService = new AnketsService();
            // ���������� ��� ����� ��� ��������� ������ �� id
            Ankets anket = await AnketsService.GetAnketByIdAsync(id);

            // ���������, ���������� �� ������ � ��������� �� ������
            if (anket != null && anket.password == password)
            {
                // ������� ������ �����
                return true;
            }
            else
            {
                // ������� ������ ������� ��� ������ �� �������
                return false;
            }
        }


        private async void RegisterNewUser()
        {
            // ���������� ��������� � ��������������� � �������� ������
            var action = await Application.Current.MainPage.DisplayActionSheet(
                "��������, �� ����� �������� ������ ��� ��� �� ������������������ � ����������. ��� �� ������ �������?",
                "������",
                null,
                "�����������",
                "������ ������"
            );

            // ������������ ����� ������������
            if (action == "�����������")
            {
                // ������� � �������� �����������
                MainPage= new RegistrationPage();
            }
            else if (action == "������ ������")
            {
                // ��������� ����� ������ �����
                ShowLoginDialog();
            }
        }



        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}


