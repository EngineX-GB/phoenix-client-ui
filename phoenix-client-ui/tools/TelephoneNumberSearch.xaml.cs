using phoenix_prototype.tools;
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

namespace phoenix_prototype
{
    /// <summary>
    /// Interaction logic for TelephoneNumberSearch.xaml
    /// </summary>
    public partial class TelephoneNumberSearch : Window
    {


        public TelephoneNumberSearch()
        {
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

        private async void TelephoneSearchTextBox_KeyDown(object sender, KeyEventArgs e)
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
                if (TxtTelephoneNumber.Text != null && !TxtTelephoneNumber.Text.Equals(""))
                {
                    StatusText.Text = "Searching...";
                    List<TelephoneNumberSearchResult> telephoneNumberSearchResults = await toolsController.QueryTelephoneNumberSearch(TxtTelephoneNumber.Text);
                    DataGridTelephoneNumberSearch.ItemsSource = telephoneNumberSearchResults;
                    StatusText.Text = telephoneNumberSearchResults.Count + " result(s) found.";
                }
            }
            catch (HttpRequestException ex)
            {
                StatusText.Text = "An error has occured whilst searching for results : " + ex.Message;
            }
        }
    }
}
