namespace STIERegistrar.Forms
{
    partial class RegistrarDashboardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTag = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblPendingText = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblProcessingCount = new System.Windows.Forms.Label();
            this.lblProcessingText = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblReadyCount = new System.Windows.Forms.Label();
            this.lblReadyText = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblRushCount = new System.Windows.Forms.Label();
            this.lblRushText = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.chartRequests = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRequests)).BeginInit();
            this.SuspendLayout();
            //
            // lblTag
            //
            this.lblTag.AutoSize = true;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblTag.Location = new System.Drawing.Point(32, 24);
            this.lblTag.Name = "lblTag";
            this.lblTag.Text = "REGISTRAR / DASHBOARD";
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblHeading.Location = new System.Drawing.Point(28, 42);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Today at a glance.";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 92);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Requests waiting for you, and the demand per document.";
            //
            // pnlCard1
            //
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.lblPendingText);
            this.pnlCard1.Controls.Add(this.lblPendingCount);
            this.pnlCard1.Location = new System.Drawing.Point(30, 130);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(210, 90);
            //
            // lblPendingCount
            //
            this.lblPendingCount.AutoSize = true;
            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPendingCount.Location = new System.Drawing.Point(14, 8);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Text = "0";
            //
            // lblPendingText
            //
            this.lblPendingText.AutoSize = true;
            this.lblPendingText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPendingText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPendingText.Location = new System.Drawing.Point(18, 60);
            this.lblPendingText.Name = "lblPendingText";
            this.lblPendingText.Text = "Pending review";
            //
            // pnlCard2
            //
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblProcessingText);
            this.pnlCard2.Controls.Add(this.lblProcessingCount);
            this.pnlCard2.Location = new System.Drawing.Point(255, 130);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(210, 90);
            //
            // lblProcessingCount
            //
            this.lblProcessingCount.AutoSize = true;
            this.lblProcessingCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblProcessingCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblProcessingCount.Location = new System.Drawing.Point(14, 8);
            this.lblProcessingCount.Name = "lblProcessingCount";
            this.lblProcessingCount.Text = "0";
            //
            // lblProcessingText
            //
            this.lblProcessingText.AutoSize = true;
            this.lblProcessingText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProcessingText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblProcessingText.Location = new System.Drawing.Point(18, 60);
            this.lblProcessingText.Name = "lblProcessingText";
            this.lblProcessingText.Text = "Processing";
            //
            // pnlCard3
            //
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblReadyText);
            this.pnlCard3.Controls.Add(this.lblReadyCount);
            this.pnlCard3.Location = new System.Drawing.Point(480, 130);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(210, 90);
            //
            // lblReadyCount
            //
            this.lblReadyCount.AutoSize = true;
            this.lblReadyCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblReadyCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblReadyCount.Location = new System.Drawing.Point(14, 8);
            this.lblReadyCount.Name = "lblReadyCount";
            this.lblReadyCount.Text = "0";
            //
            // lblReadyText
            //
            this.lblReadyText.AutoSize = true;
            this.lblReadyText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblReadyText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblReadyText.Location = new System.Drawing.Point(18, 60);
            this.lblReadyText.Name = "lblReadyText";
            this.lblReadyText.Text = "Ready for Pick-up";
            //
            // pnlCard4
            //
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Controls.Add(this.lblPriority);
            this.pnlCard4.Controls.Add(this.lblRushText);
            this.pnlCard4.Controls.Add(this.lblRushCount);
            this.pnlCard4.Location = new System.Drawing.Point(705, 130);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(235, 90);
            //
            // lblRushCount
            //
            this.lblRushCount.AutoSize = true;
            this.lblRushCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblRushCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRushCount.Location = new System.Drawing.Point(14, 8);
            this.lblRushCount.Name = "lblRushCount";
            this.lblRushCount.Text = "0";
            //
            // lblRushText
            //
            this.lblRushText.AutoSize = true;
            this.lblRushText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRushText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRushText.Location = new System.Drawing.Point(18, 60);
            this.lblRushText.Name = "lblRushText";
            this.lblRushText.Text = "Rush requests";
            //
            // lblPriority
            //
            this.lblPriority.BackColor = System.Drawing.Color.FromArgb(255, 244, 199);
            this.lblPriority.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPriority.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPriority.Location = new System.Drawing.Point(150, 12);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(72, 22);
            this.lblPriority.Text = "PRIORITY";
            this.lblPriority.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlChart
            //
            this.pnlChart.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Controls.Add(this.chartRequests);
            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Location = new System.Drawing.Point(30, 242);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(910, 430);
            //
            // lblChartTitle
            //
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblChartTitle.Location = new System.Drawing.Point(20, 16);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Text = "Requests per document type";
            //
            // chartRequests
            //
            this.chartRequests.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            this.chartRequests.ChartAreas.Add(chartArea1);
            this.chartRequests.Location = new System.Drawing.Point(16, 52);
            this.chartRequests.Name = "chartRequests";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Name = "Requests";
            this.chartRequests.Series.Add(series1);
            this.chartRequests.Size = new System.Drawing.Size(878, 366);
            this.chartRequests.TabIndex = 0;
            //
            // RegistrarDashboardControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.pnlCard4);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard1);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblTag);
            this.Name = "RegistrarDashboardControl";
            this.Size = new System.Drawing.Size(970, 692);
            this.Load += new System.EventHandler(this.RegistrarDashboardControl_Load);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlChart.ResumeLayout(false);
            this.pnlChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.Label lblPendingText;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblProcessingCount;
        private System.Windows.Forms.Label lblProcessingText;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblReadyCount;
        private System.Windows.Forms.Label lblReadyText;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblRushCount;
        private System.Windows.Forms.Label lblRushText;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRequests;
    }
}
