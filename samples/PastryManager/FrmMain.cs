using MySqlConnector;

namespace PastryManager;

public partial class FrmMain : Form
{
    private readonly ProductRepository repository = new(
        "Server=localhost;Database=pastry_shop;User ID=root;Password=;");

    public FrmMain()
    {
        InitializeComponent();
    }

    private void FrmMain_Load(object sender, EventArgs e)
    {
        LoadProducts();
    }

    // Minden leütés után új lekérdezés fut. Néhány ezer sorig ez nem gond.
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        LoadProducts();
    }

    // Ekkorra a rács már beleírta az új értéket a Product objektumba: csak menteni kell.
    private void dgvProducts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not Product product)
        {
            return;
        }

        try
        {
            repository.Update(product);
            lblStatus.Text = $"{product.Name}: elmentve.";
        }
        catch (MySqlException ex)
        {
            ShowError(ex);

            // A rácsban még a hibás érték van, ezért újra beolvassuk a listát.
            // A BeginInvoke megvárja, amíg a cella szerkesztése teljesen lezárul.
            string message = lblStatus.Text;
            BeginInvoke(() =>
            {
                LoadProducts();
                lblStatus.Text = message;
            });
        }
    }

    // A beírt szöveg nem alakítható számmá. Kezelő nélkül a rács angol hibaablakot mutatna.
    private void dgvProducts_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        lblStatus.Text = "Az árhoz egész számot írj.";
    }

    private void LoadProducts()
    {
        try
        {
            List<Product> products = repository.Search(txtSearch.Text.Trim());
            dgvProducts.DataSource = products;
            dgvProducts.Columns["Id"]!.Visible = false;
            dgvProducts.Columns["Name"]!.ReadOnly = true;
            lblStatus.Text = $"{products.Count} termék";
        }
        catch (MySqlException ex)
        {
            ShowError(ex);
        }
    }

    // 4025 (MariaDB) és 3819 (MySQL): megsértett CHECK-megkötés.
    private void ShowError(MySqlException ex)
    {
        lblStatus.Text = ex.Number switch
        {
            (int)MySqlErrorCode.UnableToConnectToHost => "Az adatbázis nem érhető el. Fut a MariaDB szolgáltatás?",
            4025 or 3819 => "Az árnak nullánál nagyobbnak kell lennie.",
            _ => $"Adatbázishiba: {ex.Message}"
        };
    }
}
