using phoenix_prototype.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace phoenix_prototype.tools
{
    /// <summary>
    /// Interaction logic for FindUser.xaml
    /// </summary>
    public partial class FindUser : Window
    {

        private string usernameSearchString;

        public FindUser()
        {
            InitializeComponent();
        }

        public FindUser(string usernameSearchString)
        {
            this.usernameSearchString = usernameSearchString;
            InitializeComponent();
        }


        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
        IntPtr hwnd,
        int attr,
        ref int attrValue,
        int attrSize);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_BORDER_COLOR = 34;

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            var hwnd = new WindowInteropHelper(this).Handle;

            // Enable dark mode frame (prevents white border)
            int dark = 1;
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));

            // Set border colour (ARGB)
            int borderColor = unchecked((int)0xFF1A1A1A); // match your window background
            DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
        }


        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            runSearch();
        }

        private async void UsernameSearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                runSearch();
            }
        }

        public async void runSearch()
        {
            ToolsController toolsController = new ToolsController();
            try
            {
                if (TxtUsername.Text != null && !TxtUsername.Text.Equals(""))
                {
                    StatusText.Text = "Searching...";
                    List<UsernameSearchResult> usernameSearchResults = await toolsController.QueryUsernameSearch(TxtUsername.Text, false);
                    DataGridUsernameSearch.ItemsSource = usernameSearchResults;
                    StatusText.Text = usernameSearchResults.Count + " result(s) found.";
                }
            }
            catch (HttpRequestException ex)
            {
                StatusText.Text = "An error has occured whilst searching for results : " + ex.Message;
            }
        }

        public async void onLoad(object sender, RoutedEventArgs e)
        {
            ToolsController toolsController = new ToolsController();
            try
            {
                if (this.usernameSearchString != null && !this.usernameSearchString.Equals(""))
                {
                    TxtUsername.Text = this.usernameSearchString; // prepopulate the text field with what was entered in the previous dialog (e.g. AddOverride dialog)
                    TxtUsername.Focus();
                    StatusText.Text = "Searching...";
                    List<UsernameSearchResult> usernameSearchResults = await toolsController.QueryUsernameSearch(this.usernameSearchString, false);
                    DataGridUsernameSearch.ItemsSource = usernameSearchResults;
                    StatusText.Text = usernameSearchResults.Count + " result(s) found.";
                }
            }
            catch (HttpRequestException ex)
            {
                StatusText.Text = "An error has occured whilst searching for results : " + ex.Message;
            }
        }

        public SelectedUser selectedUser { get; private set; } = new SelectedUser();

        public void OK_Click(object sender, RoutedEventArgs e)
        {
            var result = DataGridUsernameSearch.SelectedItem as UsernameSearchResult;
            if (result != null)
            {
                selectedUser.Name = result.CurrentUsername;
                selectedUser.UserId = result.UserId;
                DialogResult = true;
                Close();
            }
            
        }
    }

}

