using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace DATING_Dating
{
    public class GlobalVariables
    {
        private const string JustFiltKey = "JustFilt";
        public static bool JustFilt
        {
            get => Preferences.Get(JustFiltKey, false);
            set => Preferences.Set(JustFiltKey, value);
        }

        //������� ������������ ������ � ��������������
        private const string LocACSKey = "LocACS";

        public static bool LocACS
        {
            get => Preferences.Get(LocACSKey, false);
            set => Preferences.Set(LocACSKey, value);
        }

        private const string OFFPassKey = "OFFPass";
        public static string OFFPass
        {
            get => Preferences.Get(OFFPassKey, "");
            set => Preferences.Set(OFFPassKey, value);
        }

        private const string MyIdKey = "MyID";
        public static int MyID
        {
            get => Preferences.Get(MyIdKey, -1);
            set => Preferences.Set(MyIdKey, value);
        }

        private const string MydocKey = "MyDoc";
        public static int MyDoc
        {
            get => Preferences.Get(MydocKey, 0);
            set => Preferences.Set(MydocKey, value);
        }

        private const string MytgKey = "Mytg";
        public static string Mytg
        {
            get => Preferences.Get(MytgKey, "");
            set => Preferences.Set(MytgKey, value);
        }

        private const string NameKey = "Name";
        private const string sexKey = "Mysex";
        private const string PasswordKey = "Password";
        private const string AgeKey = "Age";
        private const string InterestsKey = "Interests";
        private const string AboutmeKey = "Aboutme";
        private const string ZodiacKey = "Zodiac";
        private const string PhotourlKey = "Photourl";
        private const string BadHabbitsKey = "BadHabbits";

        public static string Name
        {
            get => Preferences.Get(NameKey, "");
            set => Preferences.Set(NameKey, value);
        }
        public static string Mysex
        {
            get => Preferences.Get(sexKey, "");
            set => Preferences.Set(sexKey, value);
        }
        public static string Password
        {
            get => Preferences.Get(PasswordKey, "");
            set => Preferences.Set(PasswordKey, value);
        }

        public static string Age
        {
            get => Preferences.Get(AgeKey, "");
            set => Preferences.Set(AgeKey, value);
        }

        public static string Interests
        {
            get => Preferences.Get(InterestsKey, "");
            set => Preferences.Set(InterestsKey, value);
        }

        public static string Aboutme
        {
            get => Preferences.Get(AboutmeKey, "");
            set => Preferences.Set(AboutmeKey, value);
        }

        public static string Zodiac
        {
            get => Preferences.Get(ZodiacKey, "");
            set => Preferences.Set(ZodiacKey, value);
        }

        public static string Photourl
        {
            get => Preferences.Get(PhotourlKey, "");
            set => Preferences.Set(PhotourlKey, value);
        }
        public static string BadHabbits
        {
            get => Preferences.Get(BadHabbitsKey, "");
            set => Preferences.Set(BadHabbitsKey, value);
        }

        //public static int MyID=-1; //id �������� �������� ������������
        public static int LikesCurrentID;
        public static string GlobalTgUsername;
        public static bool GPSCount = false;
        public static bool mysubscribecheck = false;
    }
}


