using System.Data.SqlClient;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Linq;
using Xamarin.Forms.Shapes;
using System.Data;

namespace DATING_ADMIN.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class About2Page : ContentPage, INotifyPropertyChanged
    {
        private ObservableCollection<Document2> _Document2s;
        public ObservableCollection<Document2> Document2s
        {
            get { return _Document2s; }
            set
            {
                _Document2s = value;
                OnPropertyChanged();
            }
        }

        private Document2 _selectedDocument2;

        public About2Page()
        {
            InitializeComponent();
            LoadDocument2s();
            this.BindingContext = this;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void LoadDocument2s()
        {
            string connectionString = "Server=sql.bsite.net\\MSSQL2016;Database=maxdfsfs_DATING;User Id=maxdfsfs_DATING;Password=datins@!A3;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT tgusername, subscribe FROM ANKETS";
                SqlCommand command = new SqlCommand(query, connection);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Document2s = new ObservableCollection<Document2>();
                    while (reader.Read())
                    {
                        Document2s.Add(new Document2
                        {
                            
                            Number = reader.IsDBNull(0) ? string.Empty : reader.GetSqlValue(0).ToString(),
                            Passed = reader.IsDBNull(1) ? false : reader.GetBoolean(1)
                            
                        });

                    }
                }
            }
        }
       
        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchBar = sender as SearchBar;
            if (searchBar != null)
            {
                string searchText = searchBar.Text ?? string.Empty;
                var foundDocument2 = Document2s.FirstOrDefault(d => d.Number.ToString().Contains(searchText));
                if (!string.IsNullOrEmpty(searchText) && foundDocument2 != null)
                {
                    _selectedDocument2 = foundDocument2;
                    Document2sListView.ScrollTo(foundDocument2, ScrollToPosition.Center, true);
                    HighlightDocument2(foundDocument2);
                }
                if (string.IsNullOrEmpty(searchText) && foundDocument2 != null)
                {
                    _selectedDocument2 = foundDocument2;
                    Document2sListView.ScrollTo(foundDocument2, ScrollToPosition.Center, true);
                    unHighlightDocument2(foundDocument2);
                }

            }
            
        }

        private void HighlightDocument2(Document2 Document2)
        {
            foreach (var doc in Document2s)
            {
                doc.BackgroundColor = Color.Green; // ����� ��������� ��� ���� ���������
            }
            Document2.BackgroundColor = Color.Orange; // ��������� ���������� ��������
        }
        private void unHighlightDocument2(Document2 Document2)
        {
            foreach (var doc in Document2s)
            {
                doc.BackgroundColor = Color.Green; // ����� ��������� ��� ���� ���������
            }
            Document2.BackgroundColor = Color.Green; // ��������� ���������� ��������
        }
        private void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            var aSwitch = sender as Switch;
            var Document2 = aSwitch?.BindingContext as Document2;
            if (Document2 != null)
            {
                Document2.Passed = aSwitch.IsToggled;
                UpdateDocument2(Document2);
                OnPropertyChanged(nameof(Document2s));
            }
        }

        private void UpdateDocument2(Document2 Document2)
        {
            string connectionString = System.Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = $"UPDATE ANKETS SET subscribe = @passed WHERE CONVERT(NVARCHAR(MAX), tgusername) = CONVERT(NVARCHAR(MAX), @number)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.Add("@passed", SqlDbType.Bit).Value = Document2.Passed;
                command.Parameters.Add("@number", SqlDbType.Text).Value = Document2.Number;
                command.ExecuteNonQuery();
            }
        }
    }

    public class Document2 : INotifyPropertyChanged
    {
        private Color _backgroundColor = Color.Green;
        public string Number { get; set; }
        public bool Passed { get; set; }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                if (_backgroundColor != value)
                {
                    _backgroundColor = value;
                    OnPropertyChanged(nameof(BackgroundColor));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}


