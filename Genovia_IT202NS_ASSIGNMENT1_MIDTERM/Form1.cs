using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidtermAssignment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCompute_Click(object sender, EventArgs e)
        {
            Calculate();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ClearAll()
        {
            var allControls = GetAllControls(this);
            foreach (Control c in allControls)
            {
                if (c is TextBox txt)
                {
                    txt.Clear();
                }
            }
        }

        // =====================================
        // GRADE LOGIC
        // =====================================
        private bool Base40Computation(TextBox tbScore, TextBox tbTotal, out double percentage)
        {
            percentage = 0;
            if (!double.TryParse(tbScore.Text, out double score) || !double.TryParse(tbTotal.Text, out double total) || total <= 0 || score < 0 || score > total) return false;
            percentage = (score / total) * 60.0 + 40.0;
            return true;
        }

        private IEnumerable<Control> GetAllControls(Control parent) // helper
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }

        private void Calculate()
        {
            try
            {
                double[] grades = new double[48];

                var allControls = GetAllControls(this);

                var pairs = Enumerable.Range(0, 48)
                    .Select(i => (
                        s: allControls.OfType<TextBox>().First(tb => tb.Tag?.ToString() == $"score_{i}"),
                        t: allControls.OfType<TextBox>().First(tb => tb.Tag?.ToString() == $"total_{i}")
                    ))
                    .ToArray();

                for (int i = 0; i < pairs.Length; i++)
                {
                    if (!Base40Computation(pairs[i].s, pairs[i].t, out grades[i]))
                    {
                        throw new ArgumentException("Please fill in all score and total fields with valid numbers.\n" +
                    "Scores must be ≥ 0 and ≤ their respective total.");
                    }
                }

                // prelim scores
                double prelim_ClassPerformance = (grades[0] + grades[1] + grades[2] + grades[3] + grades[4] + grades[5]) / 6;
                double prelim_LabExercises = (grades[6] + grades[7] + grades[8] + grades[9]) / 4;
                double prelim_Quizzes = (grades[10] + grades[11] + grades[12]) / 3;
                double prelim_LabExam = (grades[13] + grades[14]) / 2;
                double prelim_WrittenExam = grades[15];

                // midterm scores
                double midterm_ClassPerformance = (grades[16] + grades[17] + grades[18] + grades[19] + grades[20] + grades[21]) / 6;
                double midterm_LabExercises = (grades[22] + grades[23] + grades[24] + grades[25]) / 4;
                double midterm_Quizzes = (grades[26] + grades[27] + grades[28]) / 3;
                double midterm_LabExam = (grades[29] + grades[30]) / 2;
                double midterm_WrittenExam = grades[31];

                // finals scores
                double finals_ClassPerformance = (grades[32] + grades[33] + grades[34] + grades[35] + grades[36] + grades[37]) / 6;
                double finals_LabExercises = (grades[38] + grades[39] + grades[40] + grades[41]) / 4;
                double finals_Quizzes = (grades[42] + grades[43] + grades[44]) / 3;
                double finals_Project = (grades[45] + grades[46]) / 2;
                double finals_WrittenExam = grades[47];

                // grades for each term
                double prelim = (prelim_ClassPerformance * 0.10) +
                    (prelim_LabExercises * 0.10) +
                    (prelim_Quizzes * 0.20) +
                    (prelim_LabExam * 0.20) +
                    (prelim_WrittenExam * 0.40);

                double midterm = (midterm_ClassPerformance * 0.10) +
                    (midterm_LabExercises * 0.10) +
                    (midterm_Quizzes * 0.20) +
                    (midterm_LabExam * 0.20) +
                    (midterm_WrittenExam * 0.40);

                double finals = (finals_ClassPerformance * 0.05) +
                    (finals_LabExercises * 0.10) +
                    (finals_Quizzes * 0.20) +
                    (finals_Project * 0.25) +
                    (finals_WrittenExam * 0.40);

                double final_grade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);

                txtPrelimResult.Text = prelim.ToString("N2");
                txtMidtermResult.Text = midterm.ToString("N2");
                txtFinalsResult.Text = finals.ToString("N2");
                txtFinalGradeResult.Text = final_grade.ToString("N2");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}