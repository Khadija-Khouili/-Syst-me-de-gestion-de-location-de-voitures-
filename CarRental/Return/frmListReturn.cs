using CarRental.Booking;
using CarRental.Customers;
using CarRental.Vehicles;
using CarRental_Business;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CarRental.Return
{
    public partial class frmListReturn : Form
    {
        private DataTable _dtAllReturn;

        public frmListReturn()
        {
            InitializeComponent();

            // S'abonner à l'événement Resize pour le redimensionnement adaptatif
            this.Resize += frmListReturn_ResizeAdaptive;
        }

        #region Méthodes de Redimensionnement Adaptatif

        private void frmListReturn_ResizeAdaptive(object sender, EventArgs e)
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
            if (dgvReturnList != null)
            {
                int margin = 20;
                int topPosition = dgvReturnList.Top;

                dgvReturnList.Width = this.ClientSize.Width - (2 * margin);
                dgvReturnList.Height = this.ClientSize.Height - topPosition - margin - 30;
            }

            // Ajuster la position du bouton "Add New Return" s'il existe
            if (btnAddNewReturn != null)
            {
                btnAddNewReturn.Location = new Point(
                    this.ClientSize.Width - btnAddNewReturn.Width - 20,
                    btnAddNewReturn.Location.Y
                );
            }

            // Ajuster la position du label "Number of Records"
            if (lblNumberOfRecords != null)
            {
                lblNumberOfRecords.Location = new Point(
                    this.ClientSize.Width - lblNumberOfRecords.Width - 20,
                    lblNumberOfRecords.Location.Y
                );
            }

            // Ajuster la position des contrôles de recherche
            AdjustSearchControlsPosition();
        }

        private void AdjustSearchControlsPosition()
        {
            // Cette méthode ajuste la position des contrôles de recherche
            if (txtSearch != null && cbFilter != null && dtpActualReturnDate != null)
            {
                int baseX = 20;
                int spacing = 10;
                int availableWidth = this.ClientSize.Width - (2 * baseX);

                // Si l'écran est large (bureau)
                if (availableWidth > 600)
                {
                    // محاذاة أفقية لشاشات المكتب
                    int controlWidth = (availableWidth - (2 * spacing)) / 3;

                    cbFilter.Width = controlWidth;
                    txtSearch.Width = controlWidth;
                    dtpActualReturnDate.Width = controlWidth;

                    // تحديد المواقع الأفقية
                    int currentX = baseX;

                    cbFilter.Location = new Point(currentX, cbFilter.Location.Y);
                    currentX += controlWidth + spacing;

                    txtSearch.Location = new Point(currentX, txtSearch.Location.Y);
                    currentX += controlWidth + spacing;

                    dtpActualReturnDate.Location = new Point(currentX, dtpActualReturnDate.Location.Y);
                }
                else
                {
                    // محاذاة عمودية للشاشات الصغيرة
                    int controlHeight = 25;
                    int verticalSpacing = 5;
                    int currentY = cbFilter.Location.Y;

                    cbFilter.Width = availableWidth;
                    cbFilter.Location = new Point(baseX, currentY);
                    currentY += controlHeight + verticalSpacing;

                    txtSearch.Width = availableWidth;
                    txtSearch.Location = new Point(baseX, currentY);
                    currentY += controlHeight + verticalSpacing;

                    dtpActualReturnDate.Width = availableWidth;
                    dtpActualReturnDate.Location = new Point(baseX, currentY);
                }
            }
        }

        private void AdjustDataGridViewColumns()
        {
            if (dgvReturnList == null || dgvReturnList.Columns.Count == 0)
                return;

            int totalWidth = dgvReturnList.Width - 40;

            // Définir des largeurs selon la taille de l'écran
            if (this.ClientSize.Width < 1100) // Mode portable
            {
                // Largeurs compactes pour petits écrans
                int[] compactWidths = { 100, 140, 100, 90, 100, 120, 110, 110, 120, 150 };
                ApplyColumnWidths(compactWidths, totalWidth);
            }
            else // Mode bureau
            {
                // Largeurs normales
                int[] normalWidths = { 135, 190, 150, 140, 150, 160, 130, 130, 150, 220 };
                ApplyColumnWidths(normalWidths, totalWidth);
            }
        }

        private void ApplyColumnWidths(int[] widths, int totalWidth)
        {
            int usedWidth = 0;
            for (int i = 0; i < dgvReturnList.Columns.Count && i < widths.Length; i++)
            {
                dgvReturnList.Columns[i].Width = widths[i];
                usedWidth += widths[i];
            }

            // Ajuster proportionnellement si nécessaire
            if (usedWidth > totalWidth)
            {
                float scale = (float)totalWidth / usedWidth;
                for (int i = 0; i < dgvReturnList.Columns.Count; i++)
                {
                    dgvReturnList.Columns[i].Width = (int)(dgvReturnList.Columns[i].Width * scale);
                }
            }
            else if (usedWidth < totalWidth && dgvReturnList.Columns.Count > 1)
            {
                // Donner l'espace supplémentaire à la colonne اسم العميل
                dgvReturnList.Columns[1].Width += totalWidth - usedWidth;
            }
        }

        private void AdjustFontSizes()
        {
            float baseSize = 9f;

            // Ajuster la taille de la police selon la largeur de l'écran
            if (this.ClientSize.Width < 1024)
            {
                baseSize = 8.5f;
            }
            else if (this.ClientSize.Width < 1200)
            {
                baseSize = 9f;
            }
            else if (this.ClientSize.Width > 1600)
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
                    float gridFontSize = baseSize * 0.9f;
                    dgv.Font = new Font(dgv.Font.FontFamily, gridFontSize, dgv.Font.Style);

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
                case "Return ID":
                    return "ReturenID";

                case "Customer ID":
                    return "CustomerID";

                case "Vehicle ID":
                    return "VehicleID";

                case "Booking ID":
                    return "BookingID";

                case "Transaction ID":
                    return "TransactionID";

                case "Customer Name":
                    return "Name";

                case "Actual Return Date":
                    return "ActualReturnDate";

                default:
                    return "None";
            }
        }

        private void _RefreshReturnList()
        {
            _dtAllReturn = clsReturn.GetAllVehicleReturns();
            dgvReturnList.DataSource = _dtAllReturn;
            lblNumberOfRecords.Text = dgvReturnList.Rows.Count.ToString();

            if (dgvReturnList.Rows.Count > 0)
            {
                // Définir les textes des en-têtes
                dgvReturnList.Columns[0].HeaderText = "Return ID";
                dgvReturnList.Columns[1].HeaderText = "Customer Name";
                dgvReturnList.Columns[2].HeaderText = "Customer ID";
                dgvReturnList.Columns[3].HeaderText = "Vehicle ID";
                dgvReturnList.Columns[4].HeaderText = "Booking ID";
                dgvReturnList.Columns[5].HeaderText = "Transaction ID";
                dgvReturnList.Columns[6].HeaderText = "Actual Return Date";
                dgvReturnList.Columns[7].HeaderText = "Actual Rental Days";
                dgvReturnList.Columns[8].HeaderText = "Additional Charges";
                dgvReturnList.Columns[9].HeaderText = "Actual Total Due Amount";

                // Ajuster les colonnes après le chargement
                AdjustDataGridViewColumns();
            }
        }

        private int _GetReturnIDFromDGV()
        {
            return (int)dgvReturnList.CurrentRow.Cells["ReturenID"].Value;
        }

        private void frmListReturn_Load(object sender, EventArgs e)
        {
            // Ajuster la taille initiale du formulaire
            AdjustInitialFormSize();

            // Votre code original
            _RefreshReturnList();
            cbFilter.SelectedIndex = 0;
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Visible = (cbFilter.Text != "None") &&
                                (cbFilter.Text != "Actual Return Date");

            dtpActualReturnDate.Visible = (cbFilter.Text == "Actual Return Date");

            if (txtSearch.Visible)
            {
                txtSearch.Text = "";
                txtSearch.Focus();
                _dtAllReturn.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvReturnList.Rows.Count.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllReturn.Rows.Count == 0)
            {
                return;
            }

            string ColumnName = _GetRealColumnNameInDB();

            if (string.IsNullOrWhiteSpace(txtSearch.Text.Trim()) || cbFilter.Text == "None")
            {
                _dtAllReturn.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvReturnList.Rows.Count.ToString();

                return;
            }

            if (cbFilter.Text != "Actual Return Date" &&
                cbFilter.Text != "Customer Name")
            {
                // search with numbers
                _dtAllReturn.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtSearch.Text.Trim());
            }
            else
            {
                // search with string
                _dtAllReturn.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", ColumnName, txtSearch.Text.Trim());
            }

            lblNumberOfRecords.Text = dgvReturnList.Rows.Count.ToString();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text != "Actual Return Date" &&
                cbFilter.Text != "Customer Name")
            {
                // make sure that the user can only enter the numbers
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (_dtAllReturn.Rows.Count == 0)
            {
                return;
            }

            _dtAllReturn.DefaultView.RowFilter =
                    string.Format("[{0}] = #{1}#", "ActualReturnDate",
                    dtpActualReturnDate.Value.ToString("yyyy-MM-dd"));

            lblNumberOfRecords.Text = dgvReturnList.Rows.Count.ToString();
        }

        private void btnAddNewReturn_Click(object sender, EventArgs e)
        {
            frmReturnVehicle ReturnVehicle = new frmReturnVehicle();
            ReturnVehicle.ShowDialog();

            _RefreshReturnList();
        }

        private void ShowReturnDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowReturnDetailsWithCustomerAndVehicle ShowReturnDetails = new frmShowReturnDetailsWithCustomerAndVehicle(_GetReturnIDFromDGV());
            ShowReturnDetails.ShowDialog();

            _RefreshReturnList();
            txtSearch.Clear();
        }

        private void ShowBookingDetailsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowBookingDetailsWithCustomerAndVehicle ShowBookingDetails = new frmShowBookingDetailsWithCustomerAndVehicle((int)dgvReturnList.CurrentRow.Cells["BookingID"].Value);
            ShowBookingDetails.ShowDialog();

            _RefreshReturnList();
        }

        private void ShowCustomerDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowCustomerDetails ShowCustomerDetails = new frmShowCustomerDetails((int)dgvReturnList.CurrentRow.Cells["CustomerID"].Value);
            ShowCustomerDetails.ShowDialog();

            _RefreshReturnList();
        }

        private void ShowVehicleDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowVehicleDetails ShowVehicleDetails = new frmShowVehicleDetails((int)dgvReturnList.CurrentRow.Cells["VehicleID"].Value);
            ShowVehicleDetails.ShowDialog();

            _RefreshReturnList();
        }

        private void dgvReturnList_DoubleClick(object sender, EventArgs e)
        {
            frmShowReturnDetailsWithCustomerAndVehicle ShowReturnDetails = new frmShowReturnDetailsWithCustomerAndVehicle(_GetReturnIDFromDGV());
            ShowReturnDetails.ShowDialog();

            _RefreshReturnList();
        }

        #endregion
    }
}