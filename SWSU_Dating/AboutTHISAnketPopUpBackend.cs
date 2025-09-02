using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DATING_Dating
{
    public class AboutTHISAnketPopUpBackend
    {
        private AnketsService anketsService = new AnketsService();
        public static string messsage = "";
        public static string photo;
        public static string sexinfo;
        public static string disliked;
        public static string message;
        public static string aboutanketinfo;
        public static string zodiacanketinfo;
        public static string interestsanketinfo;
        public static string chatted;
        public static string nameofcurrent;
        public static bool badhabbitsofcurrent;
        public static string tgusername;
        public static int identOfUserThatNowViewed;
        public static string liked = "";
        public async Task LoadAnketAsync()
        {
            AnketsService AnketsService = new AnketsService();
            // �������� ����� � �������� ��� ���������� ������ Ankets
            var anket = await AnketsService.GetAnketByIdAsync(GlobalVariables.LikesCurrentID);


            // ��������� ����������
            photo = anket.photoUrl;
            disliked = anket.disliked;
            identOfUserThatNowViewed = anket.id;
            chatted = anket.chatWith;
            aboutanketinfo = anket.aboutMe;
            zodiacanketinfo = anket.zodiac;
            interestsanketinfo = anket.interests;
            nameofcurrent = anket.name;
            sexinfo = anket.sex;
            tgusername = anket.tgusername;
            liked = anket.liked;
            badhabbitsofcurrent = Convert.ToBoolean(anket.badhabbits);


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

            await anketsService.UpdateAnketAsync(anketup);


        }
    }
}


