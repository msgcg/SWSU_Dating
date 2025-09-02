
using DATING_Dating.Views;
using System;
using System.Collections.Generic;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;

namespace DATING_Dating
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            



            // Создание табов
            var tabBar = new TabBar
            {
                Items =
            {
                new ShellContent
                {
                    Title = "����������",
                    Icon = "MatchPage.png",
                    Route = "Match",
                    ContentTemplate = new DataTemplate(() => new Match())
                },
                new ShellContent
                {
                    Title = "��� ������",
                    Icon = "account_icon.png",
                    Route = "MyAnket",
                    ContentTemplate = new DataTemplate(() => new MyAnket())
                },
                new ShellContent
                {
                    Title = "�����",
                    Icon = "like.png",
                    Route = "Likes",
                    ContentTemplate = new DataTemplate(() => new Likes())
                },
                new ShellContent
                {
                    Title = "��� �����",
                    Icon = "IWasLikedIcon.png",
                    Route = "IWasLike",
                    ContentTemplate = new DataTemplate(() => new IWasLike())
                },
                new ShellContent
                {
                    Title = "����",
                    Icon = "tg_icon.png",
                    Route = "Chats",
                    ContentTemplate = new DataTemplate(() => new Chats())
                }
            }
            };

            // ��������� �����
            Items.Add(tabBar);

            
            



        }
         

    }
}



