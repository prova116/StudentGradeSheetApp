using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SDLabGradeSheet
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Roll", "Roll No");
            dataGridView1.Columns.Add("Name", "Name");
            dataGridView1.Columns.Add("Att", "Attendance (20)");
            dataGridView1.Columns.Add("Online", "Online (10)");
            dataGridView1.Columns.Add("Assign", "Assignment (20)");
            dataGridView1.Columns.Add("Proj", "Project (50)");
            dataGridView1.Columns.Add("Total", "Total");
            dataGridView1.Columns.Add("Grade", "Grade");
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = true;
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoll.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Roll No and Name are required.");
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Roll"].Value?.ToString() == txtRoll.Text)
                {
                    MessageBox.Show("Duplicate Roll Number!");
                    return;
                }
            }

            if (!int.TryParse(txtAtt.Text, out int att) || att < 0 || att > 20 ||
                !int.TryParse(txtOnline.Text, out int online) || online < 0 || online > 10 ||
                !int.TryParse(txtAssign.Text, out int assign) || assign < 0 || assign > 20 ||
                !int.TryParse(txtProj.Text, out int proj) || proj < 0 || proj > 50)
            {
                MessageBox.Show("Please enter valid marks within range.");
                return;
            }

            int total = att + online + assign + proj;
            string grade = CalculateGrade(total);

            dataGridView1.Rows.Add(txtRoll.Text, txtName.Text, att, online, assign, proj, total, grade);

            txtRoll.Clear();
            txtName.Clear();
            txtAtt.Clear();
            txtOnline.Clear();
            txtAssign.Clear();
            txtProj.Clear();

           
            dataGridView1.ClearSelection();
        }

        private string CalculateGrade(int total)
        {
            if (total >= 80) return "A+";
            else if (total >= 75) return "A";
            else if (total >= 70) return "A-";
            else if (total >= 65) return "B+";
            else if (total >= 60) return "B";
            else if (total >= 55) return "B-";
            else if (total >= 50) return "C+";
            else if (total >= 45) return "C";
            else if (total >= 40) return "D";
            else return "F";
        }

        private void btnRemoveStudent_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to remove.");
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    dataGridView1.Rows.Remove(row);
                }
            }
        }

        private void btnImportCSV_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "CSV Files|*.csv";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string[] lines = File.ReadAllLines(dlg.FileName);

                // Start from line 1 to skip header at index 0
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');
                    if (parts.Length >= 6)
                    {
                        string roll = parts[0].Trim();
                        string name = parts[1].Trim();

                        if (dataGridView1.Rows.Cast<DataGridViewRow>().Any(r => r.Cells["Roll"].Value?.ToString() == roll))
                            continue;

                        int.TryParse(parts[2], out int att);
                        int.TryParse(parts[3], out int online);
                        int.TryParse(parts[4], out int assign);
                        int.TryParse(parts[5], out int proj);
                        int total = att + online + assign + proj;
                        string grade = CalculateGrade(total);

                        dataGridView1.Rows.Add(roll, name, att, online, assign, proj, total, grade);
                    }
                }
            }
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "CSV Files|*.csv";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                using (var writer = new StreamWriter(dlg.FileName))
                {
                    writer.WriteLine("Roll,Name,Attendance,Online,Assignment,Project,Total,Grade");
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string[] rowData = new string[]
                            {
                                row.Cells["Roll"].Value?.ToString(),
                                row.Cells["Name"].Value?.ToString(),
                                row.Cells["Att"].Value?.ToString(),
                                row.Cells["Online"].Value?.ToString(),
                                row.Cells["Assign"].Value?.ToString(),
                                row.Cells["Proj"].Value?.ToString(),
                                row.Cells["Total"].Value?.ToString(),
                                row.Cells["Grade"].Value?.ToString()
                            };
                            writer.WriteLine(string.Join(",", rowData));
                        }
                    }
                }
                MessageBox.Show("Grades exported successfully.");
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Roll");
            dt.Columns.Add("Name");
            dt.Columns.Add("Att", typeof(int));
            dt.Columns.Add("Online", typeof(int));
            dt.Columns.Add("Assign", typeof(int));
            dt.Columns.Add("Proj", typeof(int));
            dt.Columns.Add("Total", typeof(int));
            dt.Columns.Add("Grade");

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    dt.Rows.Add(
                        row.Cells["Roll"].Value,
                        row.Cells["Name"].Value,
                        Convert.ToInt32(row.Cells["Att"].Value),
                        Convert.ToInt32(row.Cells["Online"].Value),
                        Convert.ToInt32(row.Cells["Assign"].Value),
                        Convert.ToInt32(row.Cells["Proj"].Value),
                        Convert.ToInt32(row.Cells["Total"].Value),
                        row.Cells["Grade"].Value
                    );
                }
            }

            ReportForm report = new ReportForm(dt);
            report.ShowDialog();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                bool visible = string.IsNullOrEmpty(search) ||
                    (row.Cells["Roll"].Value != null && row.Cells["Roll"].Value.ToString().Contains(search));
                row.Visible = visible;
            }
        }
    }
}
