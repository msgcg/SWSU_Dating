using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace DATING_Dating
{
    public class Filters
    {
        private const string disinteresKey = "disinteres";
        public static string disinteres
        {
            get => Preferences.Get(disinteresKey, "-1");
            set => Preferences.Set(disinteresKey, value);
        }
        private const string zodiacfKey = "zodiacf";
        public static string zodiacf
        {
            get => Preferences.Get(zodiacfKey, "-1");
            set => Preferences.Set(zodiacfKey, value);
        }
        private const string badhabfilterKey = "badhabfilter";
        public static string badhabfilter
        {
            get => Preferences.Get(badhabfilterKey, "-1");
            set => Preferences.Set(badhabfilterKey, value);
        }
        private const string sexfilterKey = "sexfilter";
        public static string sexfilter
        {
            get => Preferences.Get(sexfilterKey, "-1");
            set => Preferences.Set(sexfilterKey, value);
        }

        private const string agefromfKey = "agefromf";
        public static int agefromf
        {
            get => Preferences.Get(agefromfKey, -1);
            set => Preferences.Set(agefromfKey, value);
        }

        private const string agetofKey = "agetof";
        public static int agetof
        {
            get => Preferences.Get(agetofKey, -1);
            set => Preferences.Set(agetofKey, value);
        }
    }
}


