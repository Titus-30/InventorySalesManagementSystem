using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OfficeOpenXml;

namespace InventorySalesManagementSystem
{
    public partial class ReportsForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;
        
        public ReportsForm()
        {
            InitializeComponent();
            CheckUserAccess();
        }

        private void CheckUserAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;
            
            // Only Admin and GearManager can access reports
            if (userRole != "Admin" && userRole != "GearManager")
            {
                MessageBox.Show("You don't have permission to access Reports.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
        }

        // Event handlers - names must match Designer expectations (lowercase 'btn')
        private void btnDailyMonthlyReport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetDailyMonthlySummary", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@BranchId", Properties.Settings.Default.CurrentBranchId);
                        command.Parameters.AddWithValue("@StartDate", DateTime.Today.AddDays(-30));
                        command.Parameters.AddWithValue("@EndDate", DateTime.Today);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                    }
                }
                dataGridViewReports.DataSource = dataTable;
                lblReportTitle.Text = "📊 Daily/Monthly Summary Report";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating daily/monthly report: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLowStockReport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetLowStockByBranch", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@BranchId", Properties.Settings.Default.CurrentBranchId);
                        command.Parameters.AddWithValue("@CategoryId", (object)DBNull.Value);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                    }
                }
                dataGridViewReports.DataSource = dataTable;
                lblReportTitle.Text = "⚠️ Low Stock Report";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating low stock report: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStaffActivityReport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetIssuesByStaff", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UserId", (object)DBNull.Value);
                        command.Parameters.AddWithValue("@StartDate", DateTime.Today.AddDays(-30));
                        command.Parameters.AddWithValue("@EndDate", DateTime.Today);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                    }
                }
                dataGridViewReports.DataSource = dataTable;
                lblReportTitle.Text = "👥 Staff Activity Report";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating staff activity report: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupplierReport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetSupplierReceipts", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@SupplierId", (object)DBNull.Value);
                        command.Parameters.AddWithValue("@StartDate", DateTime.Today.AddDays(-30));
                        command.Parameters.AddWithValue("@EndDate", DateTime.Today);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                    }
                }
                dataGridViewReports.DataSource = dataTable;
                lblReportTitle.Text = "🏢 Supplier Performance Report";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating supplier report: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTransactionHistory_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetTransactionHistory", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@BranchId", Properties.Settings.Default.CurrentBranchId);
                        command.Parameters.AddWithValue("@StartDate", DateTime.Today.AddDays(-30));
                        command.Parameters.AddWithValue("@EndDate", DateTime.Today);
                        command.Parameters.AddWithValue("@TxnType", (object)DBNull.Value);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                    }
                }
                dataGridViewReports.DataSource = dataTable;
                lblReportTitle.Text = "📋 Transaction History Report";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating transaction history: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV Files|*.csv|Excel Files|*.xlsx";
                saveFileDialog.Title = "Export Report";
                saveFileDialog.FileName = $"EquipmentReport_{DateTime.Now:yyyyMMdd}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;
                    
                    // If user selected .xlsx, export as proper Excel format
                    if (filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        ExportToExcel(filePath);
                    }
                    else
                    {
                        ExportToCsv(filePath);
                    }
                    
                    MessageBox.Show("Report exported successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Export Report to PDF";
                saveFileDialog.FileName = $"EquipmentReport_{DateTime.Now:yyyyMMdd}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToPdf(saveFileDialog.FileName);
                    MessageBox.Show("PDF report exported successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting PDF: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(string filePath)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath))
            {
                // Write headers
                for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                {
                    writer.Write(dataGridViewReports.Columns[i].HeaderText);
                    if (i < dataGridViewReports.Columns.Count - 1)
                        writer.Write(",");
                }
                writer.WriteLine();

                // Write data
                foreach (DataGridViewRow row in dataGridViewReports.Rows)
                {
                    for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                    {
                        string value = row.Cells[i].Value?.ToString() ?? "";
                        // Escape commas and quotes
                        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                        {
                            value = "\"" + value.Replace("\"", "\"\"") + "\"";
                        }
                        writer.Write(value);
                        if (i < dataGridViewReports.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();
                }
            }
        }

        private void ExportToExcel(string filePath)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Equipment Report");
                    
                    // Add headers
                    for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = dataGridViewReports.Columns[i].HeaderText;
                        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                    }

                    // Add data
                    for (int row = 0; row < dataGridViewReports.Rows.Count; row++)
                    {
                        for (int col = 0; col < dataGridViewReports.Columns.Count; col++)
                        {
                            worksheet.Cells[row + 2, col + 1].Value = dataGridViewReports.Rows[row].Cells[col].Value?.ToString() ?? "";
                        }
                    }

                    // Auto-fit columns
                    worksheet.Cells.AutoFitColumns();

                    // Save the file
                    package.SaveAs(new System.IO.FileInfo(filePath));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Excel file: {ex.Message}");
            }
        }

        private void ExportToPdf(string filePath)
        {
            try
            {
                using (var document = new iTextSharp.text.Document())
                {
                    using (var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(document, fileStream);
                        document.Open();

                        // Add title
                        var titleFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 16);
                        var title = new iTextSharp.text.Paragraph("Equipment Centre Management Report", titleFont);
                        title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        document.Add(title);

                        // Add report type
                        var reportTypeFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 12);
                        var reportType = new iTextSharp.text.Paragraph(lblReportTitle.Text, reportTypeFont);
                        reportType.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        document.Add(reportType);

                        // Add date
                        var dateFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 10);
                        var date = new iTextSharp.text.Paragraph($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}", dateFont);
                        date.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        document.Add(date);

                        document.Add(new iTextSharp.text.Paragraph(" ")); // Empty line

                        // Create table
                        var table = new iTextSharp.text.pdf.PdfPTable(dataGridViewReports.Columns.Count);
                        table.WidthPercentage = 100;

                        // Add headers
                        var headerFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 10);
                        for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                        {
                            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(dataGridViewReports.Columns[i].HeaderText, headerFont));
                            cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            table.AddCell(cell);
                        }

                        // Add data rows
                        var dataFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 9);
                        for (int row = 0; row < dataGridViewReports.Rows.Count; row++)
                        {
                            for (int col = 0; col < dataGridViewReports.Columns.Count; col++)
                            {
                                string cellValue = dataGridViewReports.Rows[row].Cells[col].Value?.ToString() ?? "";
                                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(cellValue, dataFont)));
                            }
                        }

                        document.Add(table);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating PDF file: {ex.Message}");
            }
        }

        // Legacy event handlers for backward compatibility
        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            btnDailyMonthlyReport_Click(sender, e);
        }

        private void btnInventoryReport_Click(object sender, EventArgs e)
        {
            btnLowStockReport_Click(sender, e);
        }

        private void btnCustomerReport_Click(object sender, EventArgs e)
        {
            btnStaffActivityReport_Click(sender, e);
        }

        private void pnlReports_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}