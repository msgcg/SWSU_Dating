using System.Data.SqlClient;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Linq;

namespace DATING_ADMIN.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AboutPage : ContentPage, INotifyPropertyChanged
    {
        private ObservableCollection<Document> _documents;
        public ObservableCollection<Document> Documents
        {
            get { return _documents; }
            set
            {
                _documents = value;
                OnPropertyChanged();
            }
        }

        private Document _selectedDocument;

        public AboutPage()
        {
            InitializeComponent();
            LoadDocuments();
            this.BindingContext = this;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void LoadDocuments()
        {
            string connectionString = "Server=sql.bsite.net\\MSSQL2016;Database=maxdfsfs_DATING;User Id=maxdfsfs_DATING;Password=datins@!A3;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT document, passed FROM VERIFY";
                SqlCommand command = new SqlCommand(query, connection);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Documents = new ObservableCollection<Document>();
                    while (reader.Read())
                    {
                        Documents.Add(new Document
                        {
                            Number = reader.GetInt32(0),
                            Passed = reader.GetBoolean(1)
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
                var foundDocument = Documents.FirstOrDefault(d => d.Number.ToString().Contains(searchText));
                if (!string.IsNullOrEmpty(searchText) && foundDocument != null)
                {
                    _selectedDocument = foundDocument;
                    DocumentsListView.ScrollTo(foundDocument, ScrollToPosition.Center, true);
                    HighlightDocument(foundDocument);
                }
                if (string.IsNullOrEmpty(searchText) && foundDocument != null)
                {
                    _selectedDocument = foundDocument;
                    DocumentsListView.ScrollTo(foundDocument, ScrollToPosition.Center, true);
                    unHighlightDocument(foundDocument);
                }

            }
            
        }
        private void HighlightDocument(Document document)
        {
            foreach (var doc in Documents)
            {
                doc.BackgroundColor = Color.Green; // ����� ��������� ��� ���� ���������
            }
            document.BackgroundColor = Color.Orange; // ��������� ���������� ��������
        }
        private void unHighlightDocument(Document document)
        {
            foreach (var doc in Documents)
            {
                doc.BackgroundColor = Color.Green; // ����� ��������� ��� ���� ���������
            }
            document.BackgroundColor = Color.Green; // ��������� ���������� ��������
        }
        private void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            var aSwitch = sender as Switch;
            var document = aSwitch?.BindingContext as Document;
            if (document != null)
            {
                document.Passed = aSwitch.IsToggled;
                UpdateDocument(document);
                OnPropertyChanged(nameof(Documents));
            }
        }

        private void UpdateDocument(Document document)
        {
            string connectionString = System.Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = $"UPDATE VERIFY SET passed = @passed WHERE document = @number";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@passed", document.Passed);
                command.Parameters.AddWithValue("@number", document.Number);
                command.ExecuteNonQuery();
            }
        }
    }

    public class Document : INotifyPropertyChanged
    {
        private Color _backgroundColor = Color.Green;
        public int Number { get; set; }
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


