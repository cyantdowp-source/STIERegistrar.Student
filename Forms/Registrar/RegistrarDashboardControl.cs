using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>Registrar home page: counts and the "requests per document type" chart.</summary>
    public partial class RegistrarDashboardControl : UserControl
    {
        private readonly RequestService _requests = new RequestService();
        private readonly ReportService _reports = new ReportService();

        public RegistrarDashboardControl()
        {
            InitializeComponent();
            ResponsiveHelper.Apply(this);   // page resizes with the window
        }

        private async void RegistrarDashboardControl_Load(object sender, EventArgs e)
        {
            try
            {
                lblPendingCount.Text = (await _requests.CountByStatusAsync(RequestStatus.Pending)).ToString();
                lblProcessingCount.Text = (await _requests.CountByStatusAsync(RequestStatus.Processing)).ToString();
                lblReadyCount.Text = (await _requests.CountByStatusAsync(RequestStatus.ReadyForPickup)).ToString();
                lblRushCount.Text = (await _requests.CountRushAsync()).ToString();

                // No filter = all requests
                var counts = await _reports.GetDocumentCountsAsync(new RequestFilter());
                ChartHelper.ShowDocumentCounts(chartRequests, counts);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load the dashboard.\n" + ex.Message);
            }
        }
    }
}
