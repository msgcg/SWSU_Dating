using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using static System.Net.WebRequestMethods;
using Xamarin.Forms;
using SkiaSharp;

namespace DATING_Dating
{
    public class AnketRandom
    {
        int myid;
        string myliked;
        string mybanned;
        bool mysubscribe;
        int lastid = 0;
        private async Task LoadMYAnketAsync()
        {
            AnketsService AnketsService = new AnketsService();
            // �������� ����� � �������� ��� ���������� ������ Ankets
            var myanket = await AnketsService.GetAnketByIdAsync(GlobalVariables.MyID);


            // ��������� ����������
            myid = myanket.id;
            myliked = myanket.liked;
            mybanned = myanket.banned;
            mysubscribe = myanket.subscribe;
            MatchBackend.disliked = myanket.disliked;
            MatchBackend.chatted = myanket.chatWith;
            GlobalVariables.mysubscribecheck = myanket.subscribe;

        }
        // ����� ��� ��������� ���������� ������� Ankets �� ������� ANKETS
        public async Task<Ankets> GetRandomAnketAsync()
        {
            await LoadMYAnketAsync();

            // ������� ���������� ��� �������� ����������
            Ankets anket = null;

            
            ZodiacConverter ZodiacConverter = new ZodiacConverter();
            

            // ������� ������ Random ��� ��������� ��������� �����
            var random = new Random();

            // ������� ���������� ��� �������� ������������� id � ������� ANKETS
            int maxId = 0;
            string connectionString = Dating.Config.GetConnectionString();
            // Создаем подключение к SQL Server
            using (var connection = new SqlConnection(connectionString))
            {
                // ��������� �����������
                connection.OpenAsync();

                // ������� ������� ��� ��������� ������������� id � ������� ANKETS
                using (var command = new SqlCommand("SELECT MAX(id) FROM ANKETS", connection))
                {
                    // ��������� ������ � �������� ������������ id
                    maxId = (int)await command.ExecuteScalarAsync();
                }
                int deLAG;
                if (mysubscribe) deLAG = -30;
                else deLAG = 0; //��������


                // ���� �� ������ ���������� ������ Ankets, ��������� ����
                while (anket == null)
                {
                    // ���������� ��������� id � ��������� �� 1 �� maxId
                    int randomId = random.Next(1, maxId + 1);

                    // ������� ������� ��� ��������� ������� Ankets �� ���������� id
                    using (var command = new SqlCommand("SELECT * FROM ANKETS WHERE id = @id", connection))
                    {
                        // ��������� �������� @id � ������������� ��� ��������
                        command.Parameters.Add("@id", SqlDbType.Int).Value = randomId;

                        // ��������� ������ � �������� ������ SqlDataReader ��� ������ ������
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            // ���� ���� ������, ������ �� � ������� ������ Ankets
                            if (await reader.ReadAsync())
                            {
                                // ������� ������ Ankets � ��������� ��� ������� �� ������� ������
                                anket = new Ankets
                                {
                                    id = reader.GetInt32(0),
                                    name = reader.GetString(1),
                                    age = reader.GetInt32(2),
                                    zodiac = reader.GetString(3),
                                    interests = reader.GetString(4),
                                    aboutMe = reader.GetString(5),
                                    photoUrl = reader.GetString(6),
                                    liked = reader.GetString(7),
                                    disliked = reader.GetString(8),
                                    banned = reader.GetString(9),
                                    chatWith = reader.GetString(10),
                                    subscribe = reader.GetBoolean(11),
                                    sex = reader.GetString(12),
                                    password = reader.GetString(13),
                                    tgusername = reader.GetString(14),
                                    latitude = reader.GetString(15),
                                    longtitude = reader.GetString(16),
                                    badhabbits = reader.GetString(17)
                                };
                                if (anket.id == lastid)
                                {
                                    anket = null;
                                    deLAG++;
                                }


                                if (anket != null) 
                                {
                                    // ��������� �� ������� �� ��� � �� ������� �� ���� ����

                                    if (anket.disliked.Contains($"#{GlobalVariables.MyID}") || myliked.Contains($"#{anket.id}") || anket.id == GlobalVariables.MyID)
                                    {
                                        // ���� ��, �� �������� ������ Ankets � ���������� ����
                                        anket = null;
                                        deLAG++;
                                    }
                                }
                                    
                                if (anket != null)
                                {
                                    if (Filters.agefromf > -1 && MatchBackend.CalculateAge(anket.age) != 0)
                                    {
                                        if (MatchBackend.CalculateAge(anket.age) < Filters.agefromf)
                                        {
                                            anket = null;
                                            deLAG++;
                                        };
                                    }
                                }

                                if (anket != null)
                                {
                                    if (Filters.agetof > -1 && MatchBackend.CalculateAge(anket.age) != 0)
                                    {

                                        if (MatchBackend.CalculateAge(anket.age) > Filters.agetof)
                                        {

                                            anket = null;
                                            deLAG++;
                                        };
                                    }
                                }
                                if (anket != null)
                                {
                                    if (Filters.disinteres != "-1" && anket.interests.ToLower().Contains(Filters.disinteres.ToLower()))
                                    {
                                        anket = null;
                                        deLAG++;
                                    }
                                }
                                //Application.Current.MainPage.DisplayAlert($"Sex{Filters.sexfilter} Zod{Filters.zodiacf} Int{Filters.disinteres} Badhab{Filters.badhabfilter}", "ok", "c");
                                if (anket != null)
                                {
                                    if (Filters.sexfilter != "-1" && (anket.sex.ToLower().Contains("���") || anket.sex.ToLower().Contains("���")))
                                    {
                                        if (!anket.sex.ToLower().Contains(Filters.sexfilter))
                                        {
                                            anket = null;
                                            deLAG++;
                                        }
                                    }
                                }
                                if (anket != null)
                                {
                                    if (Filters.zodiacf != "-1" && (ZodiacConverter.GetEmojiForZodiacSign(anket.zodiac) != Filters.zodiacf) && (ZodiacConverter.GetEmojiForZodiacSign(anket.zodiac) != "?"))
                                    {
                                        anket = null;
                                        deLAG++;
                                    }
                                }
                                if (anket != null)
                                {
                                    if (Filters.badhabfilter != "-1" && anket.badhabbits != Filters.badhabfilter)
                                    {
                                        anket = null;
                                        deLAG++;
                                    };
                                }
                                
                                    
                                



                               
                                if (deLAG>=35)
                                {
                                    anket = new Ankets
                                    {
                                        id = 0,
                                        name = "������ �����������",
                                        age = 12122000,
                                        zodiac = "",
                                        interests = "",
                                        aboutMe = "����� � ���������� �����\n��� ���� Pro � ����\n�������������� ������.",
                                        photoUrl = Dating.Config.GetDefaultPhotoUrl(),
                                        liked = "",
                                        disliked = "",
                                        banned = "",
                                        chatWith = "",
                                        sex = "",
                                        password = "",
                                        tgusername = "",
                                        latitude = "",
                                        longtitude ="",
                                        subscribe = false,
                                        badhabbits = "false"
                                    };
                                    
                                }
                            }
                        }
                    }
                }
            }

            // ���������� ���������
            lastid = anket.id;
            return anket;
        }

    }
}


