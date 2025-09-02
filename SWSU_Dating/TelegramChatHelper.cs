using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;
using System.Threading.Tasks;
using DATING_Dating;
using Xamarin.Forms;

public class TelegramChatHelper
{
    public string disliked;
    public string banned;
    public string mychatWith;
    public string yourchatWith;
    public int yourID;
    public static async Task OpenTelegramChat(string username)
    {
        TelegramChatHelper tgcl = new TelegramChatHelper();
        if (IsTelegramInstalled())
        {
            await tgcl.LoadYourAnket(username);
            if (tgcl.disliked.Contains($"#{GlobalVariables.MyID}") || tgcl.banned.Contains($"#{GlobalVariables.MyID}")) Application.Current.MainPage.DisplayAlert("������","������������ ������������ ����","� ���� ������");
            else 
            {
                await tgcl.LoadMYAnket();

                tgcl.mychatWith = tgcl.mychatWith.Replace($"#{tgcl.yourID}",string.Empty);
                tgcl.mychatWith += $"#{tgcl.yourID}";

                tgcl.yourchatWith = tgcl.yourchatWith.Replace($"#{GlobalVariables.MyID}", string.Empty);
                tgcl.yourchatWith += $"#{GlobalVariables.MyID}";
                
                await tgcl.UpdateMYAnket();
                await tgcl.UpdateYOURAnket();

                // ��������� ��� � Telegram � ������������ �������������, ��������� URL-�����
                await Launcher.TryOpenAsync($"tg://resolve?domain={username}");
            }
            
        }
        else
        {
            // Telegram �� ���������� - ���������� ���������� Telegram ����� Google Play
            bool result = await DisplayInstallTelegramAction();

            if (result)
            {
                // ����� �� Google Play, ����� ���������� Telegram
                await Launcher.TryOpenAsync("market://details?id=org.telegram.messenger");
            }
        }
    }

    public AnketsService anketsService = new AnketsService();
    public async Task LoadYourAnket(string tguname)
    {
        AnketsService AnketsService = new AnketsService();
        // �������� ����� � �������� ��� ���������� ������ Ankets
        var anket = await AnketsService.GetAnketByTgusernameAsync(tguname);

        // ��������� ����������
        yourID = anket.id;
        disliked = anket.disliked;
        banned = anket.banned;
        yourchatWith = anket.chatWith;
    }
    public async Task LoadMYAnket()
    {
        AnketsService AnketsService = new AnketsService();
        // �������� ����� � �������� ��� ���������� ������ Ankets
        var anket = await AnketsService.GetAnketByIdAsync(GlobalVariables.MyID);


        // ��������� ����������
        mychatWith = anket.chatWith;


    }
    public async Task UpdateMYAnket()
    {
        // ����� �������� �� ������
        Ankets anketup = new Ankets();
        anketup.id = GlobalVariables.MyID;
        anketup.chatWith = mychatWith;

        await anketsService.UpdateAnketAsync(anketup);


    }
    public async Task UpdateYOURAnket()
    {
        // ����� �������� �� ������
        Ankets anketup = new Ankets();
        anketup.id = yourID;
        anketup.chatWith = yourchatWith;
        await anketsService.UpdateAnketAsync(anketup);


    }
    private static bool IsTelegramInstalled()
    {
        // ��������� ������� Telegram �� ����������
        var uri = "tg://msg";
        var canOpen = Launcher.CanOpenAsync(uri);

        return canOpen.Result;
    }

    private static async Task<bool> DisplayInstallTelegramAction()
    {
        // ������� ��������� � ����������� ���������� Telegram ����� Google Play
        bool result = await App.Current.MainPage.DisplayAlert("Telegram �� ����������",
            "��� ����������� ������ ���������� ���������� Telegram. ������ ���������� ������?", "��", "������");

        return result;
    }
}

