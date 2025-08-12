using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SDLabGradeSheet
{
    public partial class ReportForm : Form
    {
        public ReportForm(DataTable dt)
        {
            InitializeComponent();
            ShowSummary(dt);
        }

        private void ShowSummary(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                lblAvg.Text = "Average: N/A";
                lblMax.Text = "Highest: N/A";
                lblMin.Text = "Lowest: N/A";
                lblGradeDist.Text = "Grade Distribution: N/A";
                return;
            }

            var totalMarks = dt.AsEnumerable().Select(r => r.Field<int>("Total")).ToList();

            double avg = totalMarks.Average();
            int max = totalMarks.Max();
            int min = totalMarks.Min();

            lblAvg.Text = $"Average: {avg:F2}";
            lblMax.Text = $"Highest: {max}";
            lblMin.Text = $"Lowest: {min}";

            var gradeGroups = dt.AsEnumerable()
                .GroupBy(r => r.Field<string>("Grade"))
                .Select(g => new { Grade = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count);

            string dist = string.Join(Environment.NewLine, gradeGroups.Select(g => $"{g.Grade}: {g.Count}"));

            lblGradeDist.Text = "Grade Distribution:\n" + dist;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
