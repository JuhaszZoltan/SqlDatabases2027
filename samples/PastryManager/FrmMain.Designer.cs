namespace PastryManager;

partial class FrmMain
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private DataGridView dgvProducts = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblSearch = new Label();
        txtSearch = new TextBox();
        dgvProducts = new DataGridView();
        lblStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 16);
        lblSearch.Text = "Keresés:";
        txtSearch.Location = new Point(80, 12);
        txtSearch.Size = new Size(220, 23);
        txtSearch.TextChanged += txtSearch_TextChanged;
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.Location = new Point(12, 46);
        dgvProducts.Size = new Size(560, 320);
        dgvProducts.CellEndEdit += dgvProducts_CellEndEdit;
        dgvProducts.DataError += dgvProducts_DataError;
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 376);
        ClientSize = new Size(584, 401);
        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(dgvProducts);
        Controls.Add(lblStatus);
        Name = "FrmMain";
        Text = "Habcsók: termékek";
        Load += FrmMain_Load;
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
