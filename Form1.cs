
using System;
using System.Windows.Forms;

namespace EnrollmentSystem
{
    public partial class Form1 : Form
    {
        double creditFee = 1500;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
                txtCourseCode.Text,
                txtCourseDesc.Text,
                txtUnits.Text,
                txtTime.Text,
                txtDay.Text
            );

            ComputeFees();
        }

        private void ComputeFees()
        {
            int totalUnits = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    totalUnits += Convert.ToInt32(row.Cells[2].Value);
                }
            }

            txtTotalUnits.Text = totalUnits.ToString();

            double tuition = totalUnits * creditFee;
            txtTuition.Text = tuition.ToString();

            double misc = 2000;
            double lab = 1000;

            txtMisc.Text = misc.ToString();
            txtLab.Text = lab.ToString();

            double total = tuition + misc + lab;
            txtTotalFees.Text = total.ToString();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox)
                    c.Text = "";
            }

            dataGridView1.Rows.Clear();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Enrollment Saved!", "Success");
        }
    }
}
