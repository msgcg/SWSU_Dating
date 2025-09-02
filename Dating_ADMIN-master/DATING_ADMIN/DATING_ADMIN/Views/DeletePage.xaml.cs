using DATING_Dating;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace DATING_ADMIN.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DeletePage : ContentPage
    {
        AnketsService AnketsService = new AnketsService();
        public DeletePage()
        {
            InitializeComponent();
            
        }
        private async void DeleteButtonClicked(object sender, System.EventArgs e)
        {
            if (int.TryParse(idEntry.Text, out int id) && id > 0)
            {
                // ����� ������ ������ � ��������� ID
                await AnketsService.DeleteAnketAsync(id);
                DisplayAlert("�������!", "������������ �������� ������ �� �������.", "OK");
            }
            else
            {
                DisplayAlert("������", "������� ���������� ����� ������������� ����� � ���� ID", "OK");
            }
        }


    }
}

