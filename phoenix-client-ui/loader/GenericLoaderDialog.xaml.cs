using phoenix_prototype.analytics;
using phoenix_prototype.model;
using phoenix_prototype.tools;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace phoenix_prototype.loader
{
    /// <summary>
    /// Interaction logic for GenericLoaderDialog.xaml
    /// </summary>
    public partial class GenericLoaderDialog : Window
    {
        public ObservableCollection<SelectedUser> SelectedUserEntries { get; set; } = new ObservableCollection<SelectedUser>();

        private RatingsLoadController ratingsLoadController = new RatingsLoadController();

        private AnalyticsController analyticsController = new AnalyticsController();

        private SelectedUser? User;

        private LoaderType loaderType;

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


        public GenericLoaderDialog(LoaderType loaderType)
        {
            InitializeComponent();
            if (loaderType == LoaderType.ServiceReports) {
                this.Title = "Load Service Reports";
            }
            else if (loaderType == LoaderType.Feedback)
            {
                this.Title = "Load Feedback";
            }
            else
            {
                this.Title = "Refresh Analytics";
                IsGlobalCheckBox.Visibility = Visibility.Hidden;
            }
            DataContext = this;
            this.loaderType = loaderType;
        }

        private void RemoveSelectedUserFromList_Click(object sender, RoutedEventArgs e)
        {
            if (userIdListView.SelectedItems.Count > 0)
            {
                if (userIdListView.SelectedItem is SelectedUser selectedUser)
                {
                    SelectedUserEntries.Remove(selectedUser);
                }
            }
        }

        private void FindUser()
        {
            var findUserDialog = new FindUser(txUsername.Text);
            findUserDialog.Owner = this;
            bool? result = findUserDialog.ShowDialog();
            if (result == true)
            {
                this.User = findUserDialog.selectedUser;
                if (this.User != null)
                {
                    SelectedUserEntries.Insert(0, this.User);
                    txUsername.Text = "";
                }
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

        private async void Load_Click(object sender, RoutedEventArgs e)
        {
            // get the list of all the SelectedUser objects from the observable collection
            // then for each object, get the user Id and pass it through to the ratings controller

            List<string> userIds = SelectedUserEntries.Select(u => u.UserId).ToList();
            bool fetchAllData = false;
            
            if (IsGlobalCheckBox.IsChecked == true)
            {
                fetchAllData = true;
            }
            
            if (this.loaderType == LoaderType.ServiceReports)
            {
                ratingsLoadController.LoadServiceReportData(userIds, fetchAllData);
            } 
            else if (this.loaderType == LoaderType.Feedback)
            {
                ratingsLoadController.LoadFeedbackData(userIds, fetchAllData);
            } 
            else
            {
                var dialog = new AnalyticsProgressDialog();
                dialog.Owner = this;
                try
                {
                    dialog.Show();
                    await analyticsController.RefreshAnalyticsByUser(userIds);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error refreshing analytics: {ex.Message}",
                        "Analytics Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                finally
                {
                    // Always close the dialog, even if the REST call fails
                    dialog.Close();
                }
            }
            this.Close();
        }
    }
}
