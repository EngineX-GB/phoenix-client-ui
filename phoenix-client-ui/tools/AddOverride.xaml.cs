using phoenix_prototype.model;
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Interaction logic for AddOverride.xaml
    /// </summary>
    public partial class AddOverride : Window
    {

        private SelectedUser User;

        public AddOverride()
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

        private void FindUser()
        {
            var findUserDialog = new FindUser(txUsername.Text);
            findUserDialog.Owner = this;
            bool? result = findUserDialog.ShowDialog();
            if (result == true)
            {
                this.User = findUserDialog.selectedUser;
                txUsername.Text = findUserDialog.selectedUser.Name + " (" + findUserDialog.selectedUser.UserId + ")";
            }
        }

        private void FindUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && txUsername.Text != null && txUsername.Text != "")
            {
                FindUser();
            }
        }

        private void FindUser_Click(object sender, RoutedEventArgs e)
        {
            FindUser();
        }

        private async void AddOverride_Click(object sender, RoutedEventArgs e)
        {
            ToolsController toolsController = new ToolsController();
            if (this.User != null && this.User.UserId != null && txProperty.Text != null && txValue.Text != null)
            {
                try
                {
                    string userId = this.User.UserId;
                    string property = txProperty.Text;
                    string value = txValue.Text;
                    await toolsController.AddOverride(userId, property, value);
                    DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot add the override : " + ex.Message);
                } 
            }
        }
    }
}
