using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DATING_Dating
{
    public class MyAnketBackend
    {
        public int id;
        public string name;
        public int age;
        public string zodiac;
        public string password;
        public string interests;
        public string aboutMe;
        public string photoUrl;
        public string liked;
        public string disliked;
        public string banned;
        public string chatWith;
        public string tgusername;
        public string sex;
        public bool subscribe;
        public string badhabbits;
        public AnketsService anketsService = new AnketsService();
        public async Task LoadMYAnketAsync()
        {
            AnketsService AnketsService = new AnketsService();
            // �������� ����� � �������� ��� ���������� ������ Ankets
            var anket = await AnketsService.GetAnketByIdAsync(GlobalVariables.MyID);


            // ��������� ����������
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
            password = anket.password;
            sex = anket.sex;
            tgusername = anket.tgusername;
            badhabbits = anket.badhabbits;


        }
        public async Task UpdateAnket()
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
            if (string.IsNullOrEmpty(photoUrl) || string.IsNullOrWhiteSpace(photoUrl))
            {
                anketup.photoUrl = $"https://source.unsplash.com/{DateTime.Now:yyyy-MM-ddTHH-mm-ss}/daily.jpg";
            }
            else anketup.photoUrl = photoUrl;
            anketup.liked = liked;
            anketup.disliked = disliked;
            anketup.banned = banned;
            anketup.chatWith = chatWith;
            anketup.subscribe = subscribe;
            anketup.password = password;
            anketup.tgusername = tgusername;
            anketup.badhabbits = badhabbits;
            anketup.sex = sex;

            await anketsService.UpdateAnketAsync(anketup);


        }

    }
}


