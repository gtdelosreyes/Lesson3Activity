
namespace EnrollmentSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtProgram;
        private System.Windows.Forms.TextBox txtStudentNumber;

        private System.Windows.Forms.TextBox txtCourseCode;
        private System.Windows.Forms.TextBox txtCourseDesc;
        private System.Windows.Forms.TextBox txtUnits;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.TextBox txtDay;

        private System.Windows.Forms.TextBox txtTotalUnits;
        private System.Windows.Forms.TextBox txtTuition;
        private System.Windows.Forms.TextBox txtMisc;
        private System.Windows.Forms.TextBox txtLab;
        private System.Windows.Forms.TextBox txtTotalFees;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNew;

        private System.Windows.Forms.DataGridView dataGridView1;

        private void InitializeComponent()
        {
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtProgram = new System.Windows.Forms.TextBox();
            this.txtStudentNumber = new System.Windows.Forms.TextBox();

            this.txtCourseCode = new System.Windows.Forms.TextBox();
            this.txtCourseDesc = new System.Windows.Forms.TextBox();
            this.txtUnits = new System.Windows.Forms.TextBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.txtDay = new System.Windows.Forms.TextBox();

            this.txtTotalUnits = new System.Windows.Forms.TextBox();
            this.txtTuition = new System.Windows.Forms.TextBox();
            this.txtMisc = new System.Windows.Forms.TextBox();
            this.txtLab = new System.Windows.Forms.TextBox();
            this.txtTotalFees = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();

            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            txtStudentName.Location = new System.Drawing.Point(30, 30);
            txtStudentName.Width = 200;
            txtStudentName.PlaceholderText = "Student Name";

            txtProgram.Location = new System.Drawing.Point(30, 60);
            txtProgram.Width = 200;
            txtProgram.PlaceholderText = "Program";

            txtStudentNumber.Location = new System.Drawing.Point(30, 90);
            txtStudentNumber.Width = 200;
            txtStudentNumber.PlaceholderText = "Student Number";

            txtCourseCode.Location = new System.Drawing.Point(30, 140);
            txtCourseCode.Width = 100;
            txtCourseCode.PlaceholderText = "Code";

            txtCourseDesc.Location = new System.Drawing.Point(140, 140);
            txtCourseDesc.Width = 150;
            txtCourseDesc.PlaceholderText = "Description";

            txtUnits.Location = new System.Drawing.Point(300, 140);
            txtUnits.Width = 60;
            txtUnits.PlaceholderText = "Units";

            txtTime.Location = new System.Drawing.Point(370, 140);
            txtTime.Width = 80;
            txtTime.PlaceholderText = "Time";

            txtDay.Location = new System.Drawing.Point(460, 140);
            txtDay.Width = 80;
            txtDay.PlaceholderText = "Day";

            btnAdd.Text = "Add Course";
            btnAdd.Location = new System.Drawing.Point(550, 138);
            btnAdd.Click += new System.EventHandler(btnAdd_Click);

            btnSubmit.Text = "Submit";
            btnSubmit.Location = new System.Drawing.Point(30, 420);
            btnSubmit.Click += new System.EventHandler(btnSubmit_Click);

            btnNew.Text = "New";
            btnNew.Location = new System.Drawing.Point(120, 420);
            btnNew.Click += new System.EventHandler(btnNew_Click);

            dataGridView1.Location = new System.Drawing.Point(30, 180);
            dataGridView1.Size = new System.Drawing.Size(600, 200);

            dataGridView1.Columns.Add("Code", "Course Code");
            dataGridView1.Columns.Add("Desc", "Course Description");
            dataGridView1.Columns.Add("Units", "Units");
            dataGridView1.Columns.Add("Time", "Time");
            dataGridView1.Columns.Add("Day", "Day");

            txtTotalUnits.Location = new System.Drawing.Point(650, 200);
            txtTotalUnits.Width = 120;
            txtTotalUnits.PlaceholderText = "Total Units";

            txtTuition.Location = new System.Drawing.Point(650, 230);
            txtTuition.Width = 120;
            txtTuition.PlaceholderText = "Tuition";

            txtMisc.Location = new System.Drawing.Point(650, 260);
            txtMisc.Width = 120;
            txtMisc.PlaceholderText = "Misc";

            txtLab.Location = new System.Drawing.Point(650, 290);
            txtLab.Width = 120;
            txtLab.PlaceholderText = "Lab";

            txtTotalFees.Location = new System.Drawing.Point(650, 320);
            txtTotalFees.Width = 120;
            txtTotalFees.PlaceholderText = "Total Fees";

            this.ClientSize = new System.Drawing.Size(800, 500);

            this.Controls.Add(txtStudentName);
            this.Controls.Add(txtProgram);
            this.Controls.Add(txtStudentNumber);
            this.Controls.Add(txtCourseCode);
            this.Controls.Add(txtCourseDesc);
            this.Controls.Add(txtUnits);
            this.Controls.Add(txtTime);
            this.Controls.Add(txtDay);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnNew);
            this.Controls.Add(dataGridView1);
            this.Controls.Add(txtTotalUnits);
            this.Controls.Add(txtTuition);
            this.Controls.Add(txtMisc);
            this.Controls.Add(txtLab);
            this.Controls.Add(txtTotalFees);

            this.Text = "Enrollment System";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
