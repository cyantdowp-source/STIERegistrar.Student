using STIERegistrar.Helpers;

namespace STIERegistrar.Forms
{
    /// <summary>Shows the receipt image the student attached.</summary>
    public partial class ReceiptViewerForm : Form
    {
        public ReceiptViewerForm(string receiptFileName)
        {
            InitializeComponent();
            UiHelper.StyleButton(btnClose, true);

            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Receipts", receiptFileName ?? "");
                if (!File.Exists(path))
                {
                    lblInfo.Text = "Receipt file not found.";
                    return;
                }

                // Load from memory so the file is not locked by the picture box.
                using (var stream = new MemoryStream(File.ReadAllBytes(path)))
                using (var temp = Image.FromStream(stream))
                {
                    picReceipt.Image = new Bitmap(temp);
                }
                lblInfo.Text = receiptFileName;
            }
            catch (Exception ex)
            {
                lblInfo.Text = "Cannot open the receipt: " + ex.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
