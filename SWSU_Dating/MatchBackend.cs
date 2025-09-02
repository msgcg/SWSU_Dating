using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace DATING_Dating
{
    public class MatchBackend
    {
        public static string messsage = "";
        public static string photo;
        public static string sexinfo;
        public static string disliked;
        public static string message;
        public static string aboutanketinfo;
        public static string zodiacanketinfo;
        public static string interestsanketinfo;
        public static string chatted;
        public static string tgusername;
        public static string nameofcurrent;
        public static int identOfUserThatNowViewed;
        public static string liked = "";
        public static string viewanketlatitude = "";
        public static string viewanketlongtitude = "";
        public static string mylatitude = "";
        public static string mylongtitude = "";
        public static string distanceto;
        public static bool viewanketbadhabbits;
        public static int ageOfUserThatNowViewed;

        public AnketRandom anketRandom = new AnketRandom();
        public AnketsService anketsService = new AnketsService();
        public ZodiacConverter ZodiacConverter = new ZodiacConverter();
        public async Task LoadRandomAnketAsync()
        {

            // �������� ����� GetRandomAnketAsync � �������� ��������� ������ Ankets
            var anket = await anketRandom.GetRandomAnketAsync();


            // ��������� ����������
            photo = anket.photoUrl;
            identOfUserThatNowViewed = anket.id;
            aboutanketinfo = anket.aboutMe;
            zodiacanketinfo = anket.zodiac;
            interestsanketinfo = anket.interests;
            nameofcurrent = anket.name;
            sexinfo = anket.sex;
            tgusername = anket.tgusername;
            viewanketlatitude = anket.latitude;
            viewanketlongtitude = anket.longtitude;
            viewanketbadhabbits = Convert.ToBoolean(anket.badhabbits);
            ageOfUserThatNowViewed = anket.age;
        }
        public async Task UpdateAnket()
        {

            // ����� �������� �� ������
            Ankets anketup = new Ankets();
            int MYID = GlobalVariables.MyID; // ��������� �������� ���������� ����������
            anketup.id = MYID;
            anketup.liked = liked;
            anketup.disliked = disliked;
            anketup.chatWith = chatted;
            anketup.latitude = mylatitude;
            anketup.longtitude = mylongtitude;
            await anketsService.UpdateAnketAsync(anketup);


        }
        public async Task UpdateLOC()
        {
            // ����� �������� geo �� ������
            Ankets anketupgeo = new Ankets();
            int MYID = GlobalVariables.MyID; // ��������� �������� ���������� ����������
            anketupgeo.id = MYID;
            anketupgeo.latitude = mylatitude;
            anketupgeo.longtitude = mylongtitude;
            await anketsService.UpdateAnketAsync(anketupgeo);


        }
        public static int CalculateAge(int birthdateNumber)
        {
            try
            {
                // ����������� ����� � ������
                string birthdateStr = birthdateNumber.ToString();

                // ���������� ����� ������ � ��������� ����, ����� � ���
                int length = birthdateStr.Length;

                if (length <7)
                {
                    throw new ArgumentException("�������� ������ ���� ��������.\n���� ������ ��������� ������� 7 ����.\n������� � ������������� faqhacks@mail.ru");
                }

                // ��� ������ �������� ��������� 4 �����
                int year = int.Parse(birthdateStr.Substring(length - 4, 4));

                // ����� �������� ������������� 2 �����
                int month = int.Parse(birthdateStr.Substring(length - 6, 2));

                // ���� �������� ���������� �����
                int day = int.Parse(birthdateStr.Substring(0, length - 6));

                // ������� ������ DateTime ��� ���� ��������
                DateTime birthdate = new DateTime(year, month, day);

                // ��������� ������� ����
                DateTime today = DateTime.Today;

                // ��������� �������
                int age = today.Year - birthdate.Year;

                // ���������, ���� �� ��� ���� �������� � ���� ����
                if (today.Month < birthdate.Month || (today.Month == birthdate.Month && today.Day < birthdate.Day))
                {
                    age--;
                }

                return age;
            }
            catch (Exception ex)
            {
                // ���������� ��������� �� ������ ������������ ����� DisplayAlert
                Application.Current.MainPage.DisplayAlert("������", ex.Message, "OK");

                // ���������� ������������ �������� (��������, -1)
                return 0;
            }
        }
        public static int CalculateDistance(string lat1, string lon1, string lat2, string lon2)
        {
            if (string.IsNullOrEmpty(lat1) || string.IsNullOrEmpty(lon1) || string.IsNullOrEmpty(lat2) || string.IsNullOrEmpty(lon2))


            {
                return -1; // ������� ��������, ����������� �� ������
            }

            else
            {

                double latitude1, longitude1, latitude2, longitude2;

                latitude1 = double.Parse(lat1, CultureInfo.InvariantCulture);
                longitude1 = double.Parse(lon1, CultureInfo.InvariantCulture);
                latitude2 = double.Parse(lat2, CultureInfo.InvariantCulture);
                longitude2 = double.Parse(lon2, CultureInfo.InvariantCulture);

                double radius = 6371000; // ������ ����� � ������

                double dlat = Math.PI / 180 * (latitude2 - latitude1);
                double dlon = Math.PI / 180 * (longitude2 - longitude1);

                double a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                        Math.Cos(Math.PI / 180 * latitude1) * Math.Cos(Math.PI / 180 * latitude2) *
                        Math.Sin(dlon / 2) * Math.Sin(dlon / 2);
                double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
                double distance = radius * c;
                return (int)Math.Round(distance);
            }


        }


        public static string FormatDistance(string lat1, string lon1, string lat2, string lon2)//�������������� ��������� ��� ������� � ���������
        {
            int distance = CalculateDistance(lat1, lon1, lat2, lon2);

            if (distance != -1)
            {
                if (distance < 1000)
                {
                    return $"{(int)distance} �";
                }
                else
                {
                    double kilometers = distance / 1000;
                    double kilometers2 = Math.Round(kilometers, 2);
                    return $"{kilometers2} ��";
                }
            }
            else
            {
                return "?";
            }
        }
        public async Task GetFormattedDistanceAsync(string viewanketlatitude, string viewanketlongtitude)
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted && !GlobalVariables.LocACS)
                {
                    // ����������� ����������� ����, ���� ������ � �������������� ��������
                    await Application.Current.MainPage.DisplayAlert("��������!", "�� �������� ������ � ��������������.\n������ �� �� ������� ���������� �� ������ �������������, � ��� - �� ����.\n����� ���������� �������� ���������, ����� � ��������� � ������� ������.", "��");
                    distanceto = "?"; // ������ ������������� � ���������� ���������
                    GlobalVariables.LocACS = true;
                }
                else if (status == PermissionStatus.Granted && !GlobalVariables.GPSCount)
                {
                    var location = await Geolocation.GetLastKnownLocationAsync();
                    if (location == null)
                    {
                        location = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
                    }

                    if (location != null)
                    {
                        mylatitude = (location.Latitude.ToString()).Replace(',', '.');
                        mylongtitude = (location.Longitude.ToString()).Replace(',', '.');
                        string formattedDistance = FormatDistance(mylatitude, mylongtitude, viewanketlatitude, viewanketlongtitude);
                        distanceto = formattedDistance;
                        GlobalVariables.GPSCount = true;
                    }
                    else
                    {
                        // ���� ���������� ����������
                        await Application.Current.MainPage.DisplayAlert("������", "�� ������� �������� ��������������. ���������� �����.", "��");
                        distanceto = "?"; // ������ ������������� � ���������� ���������
                    }
                }
                else if (status == PermissionStatus.Granted && GlobalVariables.GPSCount)
                {
                    string formattedDistance = FormatDistance(mylatitude, mylongtitude, viewanketlatitude, viewanketlongtitude);
                    distanceto = formattedDistance;
                }
            }
            catch (FeatureNotEnabledException ex)
            {
                // ��������� ����������, ���� ������ ���������� ���������
                //await Application.Current.MainPage.DisplayAlert("������", "������ ���������� ��������� �� ����������. �������� ���������� ��� ���������� ������ ����������.", "��");
                distanceto = "?"; // ������ ������������� � ���������� ���������
            }
            catch (Exception ex)
            {
                // ��������� ������ ����������
                await Application.Current.MainPage.DisplayAlert("������", "��������� ������ � ������ ����������.\n���� ������ ����������, ��������� � ������������� faqhacks@mail.ru", "��");
                distanceto = "?"; // ������ ������������� � ���������� ���������
            }
        }


    }

}


