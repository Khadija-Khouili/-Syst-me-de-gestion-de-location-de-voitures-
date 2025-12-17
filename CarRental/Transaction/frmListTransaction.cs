using CarRental.Booking;
using CarRental.Customers;
using CarRental.Return;
using CarRental.Vehicles;
using CarRental_Business;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRental.Transaction
{
    public partial class frmListTransaction : Form
    {
        private DataTable _dtAllTransaction;

        public frmListTransaction()
        {
            InitializeComponent();

            // S'abonner à l'événement Resize pour le redimensionnement adaptatif
            this.Resize += frmListTransaction_ResizeAdaptive;
        }

        #region Méthodes de Redimensionnement Adaptatif

        private void frmListTransaction_ResizeAdaptive(object sender, EventArgs e)
        {
            AdjustLayoutForSize();
        }

        private void AdjustLayoutForSize()
        {
            try
            {
                // Ajuster la taille et la position des contrôles
                AdjustControlsForScreenSize();

                // Ajuster les colonnes du DataGridView
                AdjustDataGridViewColumns();

                // Ajuster les polices
                AdjustFontSizes();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Resize error: {ex.Message}");
            }
        }

        private void AdjustControlsForScreenSize()
        {
            // Ajuster le DataGridView pour remplir l'espace disponible
            if (dgvTransactionList != null)
            {
                int margin = 20;
                dgvTransactionList.Width = this.ClientSize.Width - (2 * margin);
                dgvTransactionList.Height = this.ClientSize.Height - dgvTransactionList.Top - margin - 30;
            }

            // Ajuster la position du label "Number of Records" s'il existe
            if (lblNumberOfRecords != null)
            {
                lblNumberOfRecords.Location = new Point(
                    this.ClientSize.Width - lblNumberOfRecords.Width - 20,
                    lblNumberOfRecords.Location.Y
                );
            }

            // Ajuster la position des contrôles de recherche s'ils existent
            AdjustSearchControlsPosition();
        }

        private void AdjustSearchControlsPosition()
        {
            // Cette méthode ajuste la position des contrôles de recherche
            if (txtSearch != null && cbFilter != null && cbTransactionType != null && dtpDate != null)
            {
                int baseX = 20;
                int spacing = 10;

                // Calculer la largeur disponible
                int availableWidth = this.ClientSize.Width - (2 * baseX);

                // Si l'écran est large, aligner horizontalement
                if (availableWidth > 600)
                {
                    int controlWidth = (availableWidth - (3 * spacing)) / 4;

                    cbFilter.Width = controlWidth;
                    txtSearch.Width = controlWidth;
                    cbTransactionType.Width = controlWidth;
                    dtpDate.Width = controlWidth;

                    int currentX = baseX;

                    cbFilter.Location = new Point(currentX, cbFilter.Location.Y);
                    currentX += controlWidth + spacing;

                    txtSearch.Location = new Point(currentX, txtSearch.Location.Y);
                    currentX += controlWidth + spacing;

                    cbTransactionType.Location = new Point(currentX, cbTransactionType.Location.Y);
                    currentX += controlWidth + spacing;

                    dtpDate.Location = new Point(currentX, dtpDate.Location.Y);
                }
                else
                {
                    // Pour les écrans étroits, empiler verticalement
                    int controlHeight = 25;
                    int verticalSpacing = 5;
                    int currentY = cbFilter.Location.Y;

                    cbFilter.Width = availableWidth;
                    cbFilter.Location = new Point(baseX, currentY);
                    currentY += controlHeight + verticalSpacing;

                    txtSearch.Width = availableWidth;
                    txtSearch.Location = new Point(baseX, currentY);
                    currentY += controlHeight + verticalSpacing;

                    cbTransactionType.Width = availableWidth;
                    cbTransactionType.Location = new Point(baseX, currentY);
                    currentY += controlHeight + verticalSpacing;

                    dtpDate.Width = availableWidth;
                    dtpDate.Location = new Point(baseX, currentY);
                }
            }
        }

        private void AdjustDataGridViewColumns()
        {
            if (dgvTransactionList == null || dgvTransactionList.Columns.Count == 0)
                return;

            int totalWidth = dgvTransactionList.Width - 40; // Réserver de l'espace pour la barre de défilement

            // Définir des largeurs selon la taille de l'écran
            if (this.ClientSize.Width < 1100) // Mode portable
            {
                // Largeurs compactes pour petits écrans
                int[] compactWidths = { 100, 140, 90, 90, 90, 150, 120, 150, 130, 130, 140 };
                ApplyColumnWidths(compactWidths, totalWidth);
            }
            else // Mode bureau
            {
                // Largeurs normales
                int[] normalWidths = { 140, 190, 125, 125, 125, 220, 160, 210, 180, 180, 230 };
                ApplyColumnWidths(normalWidths, totalWidth);
            }
        }

        private void ApplyColumnWidths(int[] widths, int totalWidth)
        {
            int usedWidth = 0;
            for (int i = 0; i < dgvTransactionList.Columns.Count && i < widths.Length; i++)
            {
                dgvTransactionList.Columns[i].Width = widths[i];
                usedWidth += widths[i];
            }

            // Ajuster proportionnellement si nécessaire
            if (usedWidth > totalWidth)
            {
                float scale = (float)totalWidth / usedWidth;
                for (int i = 0; i < dgvTransactionList.Columns.Count; i++)
                {
                    dgvTransactionList.Columns[i].Width = (int)(dgvTransactionList.Columns[i].Width * scale);
                }
            }
            else if (usedWidth < totalWidth && dgvTransactionList.Columns.Count > 1)
            {
                // Donner l'espace supplémentaire à la colonne du nom client
                dgvTransactionList.Columns[1].Width += totalWidth - usedWidth;
            }
        }

        private void AdjustFontSizes()
        {
            float baseSize = 9f;

            // Ajuster la taille de la police selon la largeur de l'écran
            if (this.ClientSize.Width < 1024) // Très petit écran
            {
                baseSize = 8.5f;
            }
            else if (this.ClientSize.Width < 1200) // Petit écran
            {
                baseSize = 9f;
            }
            else if (this.ClientSize.Width > 1600) // Grand écran
            {
                baseSize = 10f;
            }

            // Appliquer aux contrôles
            ApplyFontSizeToControls(this, baseSize);
        }

        private void ApplyFontSizeToControls(Control parent, float baseSize)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DataGridView dgv)
                {
                    // Police légèrement plus petite pour le DataGridView
                    float gridFontSize = baseSize * 0.9f;
                    dgv.Font = new Font(dgv.Font.FontFamily, gridFontSize, dgv.Font.Style);

                    // Police des en-têtes
                    float headerSize = baseSize * 0.95f;
                    dgv.ColumnHeadersDefaultCellStyle.Font =
                        new Font(dgv.Font.FontFamily, headerSize, FontStyle.Bold);
                }
                else if (control.Font != null)
                {
                    control.Font = new Font(control.Font.FontFamily, baseSize, control.Font.Style);
                }

                if (control.HasChildren)
                {
                    ApplyFontSizeToControls(control, baseSize);
                }
            }
        }

        // Méthode pour ajuster la taille initiale du formulaire
        private void AdjustInitialFormSize()
        {
            try
            {
                Screen currentScreen = Screen.FromControl(this);
                int screenWidth = currentScreen.WorkingArea.Width;
                int screenHeight = currentScreen.WorkingArea.Height;

                // Définir une taille adaptée à l'écran
                int targetWidth = Math.Min(1400, screenWidth - 40);
                int targetHeight = Math.Min(750, screenHeight - 100);

                this.ClientSize = new Size(targetWidth, targetHeight);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.MinimumSize = new Size(900, 550);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adjusting form size: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region VOS MÉTHODES EXISTANTES (INCHANGÉES)

        private string _GetRealColumnNameInDB()
        {
            switch (cbFilter.Text)
            {
                case "Transaction ID":
                    return "TransactionID";

                case "Booking ID":
                    return "BookingID";

                case "Customer ID":
                    return "CustomerID";

                case "Customer Name":
                    return "Name";

                case "Return ID":
                    return "ReturnID";

                case "Transaction Type":
                    return "TransactionType";

                case "Transaction Date":
                    return "TransactionDate";

                case "Updated Transaction Date":
                    return "UpdatedTransactionDate";

                default:
                    return "None";
            }
        }

        private void _RefreshTransactionList()
        {
            _dtAllTransaction = clsTransaction.GetAllRentalTransaction();
            dgvTransactionList.DataSource = _dtAllTransaction;
            lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();

            if (dgvTransactionList.Rows.Count > 0)
            {
                // Définir les textes des en-têtes
                dgvTransactionList.Columns[0].HeaderText = "Transaction ID";
                dgvTransactionList.Columns[1].HeaderText = "Customer Name";
                dgvTransactionList.Columns[2].HeaderText = "Customer ID";
                dgvTransactionList.Columns[3].HeaderText = "Booking ID";
                dgvTransactionList.Columns[4].HeaderText = "Return ID";
                dgvTransactionList.Columns[5].HeaderText = "Actual Total Due Amount";
                dgvTransactionList.Columns[6].HeaderText = "Total Remaining";
                dgvTransactionList.Columns[7].HeaderText = "Total Refunded Amount";
                dgvTransactionList.Columns[8].HeaderText = "Transaction Type";
                dgvTransactionList.Columns[9].HeaderText = "Transaction Date";
                dgvTransactionList.Columns[10].HeaderText = "Updated Transaction Date";

                // Ajuster les colonnes après le chargement
                AdjustDataGridViewColumns();
            }
        }

        private int _GetTransactionFromDGV()
        {
            return (int)dgvTransactionList.CurrentRow.Cells["TransactionID"].Value;
        }

        // VOTRE MÉTHODE LOAD ORIGINALE (AJOUTEZ JUSTE UN APPEL À AdjustInitialFormSize)
        private void frmListTransaction_Load(object sender, EventArgs e)
        {
            // Ajuster la taille initiale du formulaire
            AdjustInitialFormSize();

            // Votre code original
            _RefreshTransactionList();
            cbFilter.SelectedIndex = 0;
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Visible = (cbFilter.Text != "None") &&
                               (cbFilter.Text != "Transaction Date") &&
                               (cbFilter.Text != "Updated Transaction Date") &&
                               (cbFilter.Text != "Transaction Type");

            cbTransactionType.Visible = (cbFilter.Text == "Transaction Type");

            if (cbTransactionType.Visible)
            {
                cbTransactionType.SelectedIndex = 0;
            }

            string FilterName = cbFilter.Text;

            if (FilterName == "Transaction Date" || FilterName == "Updated Transaction Date")
            {
                // refresh
                _dtAllTransaction.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();

                FilterName = _GetRealColumnNameInDB();
                dtpDate.Visible = true;

                if (dgvTransactionList.Rows.Count > 0)
                {
                    dtpDate.Value = (DateTime)dgvTransactionList.CurrentRow.Cells[FilterName].Value;
                }
                else
                {
                    dtpDate.Value = DateTime.Now;
                }
            }
            else
            {
                dtpDate.Visible = false;
            }

            if (txtSearch.Visible)
            {
                txtSearch.Text = "";
                txtSearch.Focus();
                _dtAllTransaction.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllTransaction.Rows.Count == 0)
            {
                return;
            }

            string ColumnName = _GetRealColumnNameInDB();

            if (string.IsNullOrWhiteSpace(txtSearch.Text.Trim()) || cbFilter.Text == "None")
            {
                _dtAllTransaction.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();

                return;
            }

            if (cbFilter.Text != "Customer Name" &&
                cbFilter.Text != "Transaction Date" &&
                cbFilter.Text != "Updated Transaction Date")
            {
                // search with numbers
                _dtAllTransaction.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtSearch.Text.Trim());
            }
            else
            {
                // search with string
                _dtAllTransaction.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", ColumnName, txtSearch.Text.Trim());
            }

            lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text != "Customer Name" &&
                cbFilter.Text != "Transaction Date" &&
                cbFilter.Text != "Updated Transaction Date")
            {
                // make sure that the user can only enter the numbers
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (_dtAllTransaction.Rows.Count == 0)
            {
                return;
            }

            if (cbFilter.Text == "Transaction Date")
            {
                _dtAllTransaction.DefaultView.RowFilter =
                        string.Format("[{0}] = #{1}#", "TransactionDate", dtpDate.Value.ToString("yyyy-MM-dd"));
            }
            else
            {
                _dtAllTransaction.DefaultView.RowFilter =
                        string.Format("[{0}] = #{1}#", "UpdatedTransactionDate", dtpDate.Value.ToString("yyyy-MM-dd"));
            }

            lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();
        }

        private void ShowTransactionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowTransactionDetailsWithBookingAndReturn ShowTransactionDetails = new frmShowTransactionDetailsWithBookingAndReturn(_GetTransactionFromDGV());
            ShowTransactionDetails.ShowDialog();

            _RefreshTransactionList();
            txtSearch.Clear();
        }

        private void ShowCustomerDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowCustomerDetails ShowCustomerDetails = new frmShowCustomerDetails((int)dgvTransactionList.CurrentRow.Cells["CustomerID"].Value);
            ShowCustomerDetails.ShowDialog();

            _RefreshTransactionList();
        }

        private void ShowVehicleDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsTransaction Transaction = clsTransaction.FindByTransactionID(_GetTransactionFromDGV());

            frmShowVehicleDetails ShowVehicleDetails = new frmShowVehicleDetails(Transaction?.VehicleID);
            ShowVehicleDetails.ShowDialog();

            _RefreshTransactionList();
        }

        private void ShowBookingDetailsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowBookingDetailsWithCustomerAndVehicle ShowBookingDetails = new frmShowBookingDetailsWithCustomerAndVehicle((int)dgvTransactionList.CurrentRow.Cells["BookingID"].Value);
            ShowBookingDetails.ShowDialog();

            _RefreshTransactionList();
        }

        private void ShowReturnDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowReturnDetailsWithCustomerAndVehicle ShowReturnDetails = new frmShowReturnDetailsWithCustomerAndVehicle((int)dgvTransactionList.CurrentRow.Cells["ReturnID"].Value);
            ShowReturnDetails.ShowDialog();

            _RefreshTransactionList();
        }

        private void dgvTransactionList_DoubleClick(object sender, EventArgs e)
        {
            frmShowTransactionDetailsWithBookingAndReturn ShowTransactionDetails = new frmShowTransactionDetailsWithBookingAndReturn(_GetTransactionFromDGV());
            ShowTransactionDetails.ShowDialog();

            _RefreshTransactionList();
        }

        private void cmsEditProfile_Opening(object sender, CancelEventArgs e)
        {
            if (dgvTransactionList.Rows.Count == 0)
            {
                return;
            }

            ShowReturnDetailsToolStripMenuItem.Enabled = (dgvTransactionList.CurrentRow.Cells["ReturnID"].Value != DBNull.Value);

            #region Manage Total Remaining
            if (dgvTransactionList.CurrentRow.Cells["TotalRemaining"].Value == DBNull.Value)
            {
                TakeOrPayRefundToolStripMenuItem.Enabled = false;
                return;
            }

            float? TotalRemaining = Convert.ToSingle(dgvTransactionList.CurrentRow.Cells["TotalRemaining"].Value);

            if (!TotalRemaining.HasValue)
            {
                TakeOrPayRefundToolStripMenuItem.Enabled = false;
                return;
            }

            if (TotalRemaining == 0)
            {
                TakeOrPayRefundToolStripMenuItem.Enabled = false;
                return;
            }

            TakeOrPayRefundToolStripMenuItem.Enabled = true;

            if (TotalRemaining > 0)
            {
                TakeOrPayRefundToolStripMenuItem.Text = "   Issue Refund";
            }
            else
            {
                TakeOrPayRefundToolStripMenuItem.Text = "   Receive Payment";
            }
            #endregion
        }

        private void cbTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dtAllTransaction.Rows.Count == 0)
            {
                return;
            }

            if (cbTransactionType.Text == "All")
            {
                _dtAllTransaction.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();

                return;
            }

            _dtAllTransaction.DefaultView.RowFilter =
                string.Format("[{0}] like '{1}%'", "TransactionType", cbTransactionType.Text);

            lblNumberOfRecords.Text = dgvTransactionList.Rows.Count.ToString();
        }

        private void TakeOrPayRefundToolStripMenuItem_Click(object sender, EventArgs e)
        {
            float? TotalRemaining = Convert.ToSingle(dgvTransactionList.CurrentRow.Cells["TotalRemaining"].Value);

            if (clsTransaction.UpdateTotalRefundedAmount(_GetTransactionFromDGV(), TotalRemaining))
            {
                MessageBox.Show("Transaction Done Successfully!", "Confirm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _RefreshTransactionList();
            }
            else
            {
                MessageBox.Show("Transaction Failed!", "Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}