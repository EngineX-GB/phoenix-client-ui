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
    /// Interaction logic for OverrideViewer.xaml
    /// </summary>
    public partial class OverrideViewer : Window
    {
        public OverrideViewer()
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


        private async void LoadAllOverrides(object sender, RoutedEventArgs e)
        {
            ToolsController toolsController = new ToolsController();
            try
            {
                List<OverrideEntry> overrideResults = await toolsController.OverridesQuery();
                DataGridAllOverrides.ItemsSource = overrideResults;
            } catch(HttpRequestException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddOverride_Click(object sender, RoutedEventArgs e)
        {
            var addOverrideDialog = new AddOverride();
            
            addOverrideDialog.Owner = this;
            bool? result = addOverrideDialog.ShowDialog();
            if (result == true)
            {
                // refresh the list (which should contain the new override if it was added
                // successfully
                LoadAllOverrides(sender, e);
            }
        }

        private async void DeleteOverride_Click(object sender, RoutedEventArgs args)
        {
            ToolsController toolsController = new ToolsController();
            var selectedRow = DataGridAllOverrides.SelectedItem as OverrideEntry;
            if (selectedRow != null && selectedRow.UserId != null && selectedRow.PropertyName != null) { }
            {
                string userId = selectedRow.UserId;
                string propertyName = selectedRow.PropertyName;
                await toolsController.DeleteOverride(userId, propertyName);
                LoadAllOverrides(sender, args);
            }
        }

        private async void RefreshOverrideList_Click(object sender, RoutedEventArgs e)
        {
            LoadAllOverrides(sender, e);
        }
    }
}
