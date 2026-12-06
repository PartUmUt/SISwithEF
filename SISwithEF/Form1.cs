using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.Design.WebControls;
using System.Windows.Forms;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SISwithEF
{
    public partial class Form1: MaterialForm
    {
        public Form1()
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-EN");

            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);
        }
        sisDBEntities sis = new sisDBEntities();

        #region /// List Methods ///
        #region // Student List //
        void stuList()
        {
            dgvStu.DataSource = sis.TabStu.ToList();

            dgvStu.RowsDefaultCellStyle.BackColor = Color.White;
            dgvStu.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
            btnEdit.Name = "Edit";
            btnEdit.HeaderText = "";
            btnEdit.Text = "📝";
            btnEdit.UseColumnTextForButtonValue = true;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.DefaultCellStyle.ForeColor = Color.Green;

            DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn();
            btnRemove.Name = "Remove";
            btnRemove.HeaderText = "";
            btnRemove.Text = "🗑";
            btnRemove.UseColumnTextForButtonValue = true;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.DefaultCellStyle.ForeColor = Color.Red;

            if (!dgvStu.Columns.Contains("Edit"))
                dgvStu.Columns.Add(btnEdit);

            if (!dgvStu.Columns.Contains("Remove"))
                dgvStu.Columns.Add(btnRemove);

            dgvStu.Columns["stuID"].HeaderText = "ID";
            dgvStu.Columns["stuName"].HeaderText = "Name";
            dgvStu.Columns["stuSurname"].HeaderText = "Surname";
            dgvStu.Columns["stuEmail"].HeaderText = "E-mail";

            txtStuName.Clear();
            txtStuSurname.Clear();
            txtStuEmail.Clear();

            dgvStu.Columns["TabReg"].Visible = false;
        }
        #endregion

        #region // Course List //
        void courseList()
        {
            dgvCourse.DataSource = sis.TabCourses.ToList();

            dgvCourse.RowsDefaultCellStyle.BackColor = Color.White;
            dgvCourse.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
            btnEdit.Name = "Edit";
            btnEdit.HeaderText = "";
            btnEdit.Text = "📝";
            btnEdit.UseColumnTextForButtonValue = true;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.DefaultCellStyle.ForeColor = Color.Green;

            DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn();
            btnRemove.Name = "Remove";
            btnRemove.HeaderText = "";
            btnRemove.Text = "🗑";
            btnRemove.UseColumnTextForButtonValue = true;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.DefaultCellStyle.ForeColor = Color.Red;

            if (!dgvCourse.Columns.Contains("Edit"))
                dgvCourse.Columns.Add(btnEdit);

            if (!dgvCourse.Columns.Contains("Remove"))
                dgvCourse.Columns.Add(btnRemove);

            dgvCourse.Columns["courseID"].HeaderText = "ID";
            dgvCourse.Columns["courseCode"].HeaderText = "Code";
            dgvCourse.Columns["courseName"].HeaderText = "Name";
            dgvCourse.Columns["coursecredit"].HeaderText = "Credit";

            txtCourseCode.Clear();
            txtCourseName.Clear();
            txtCourseCredit.Clear();

            dgvCourse.Columns["TabReg"].Visible = false;
        }
        #endregion

        #region // Registration List //
        void regList()
        {
            dgvReg.DataSource = sis.TabReg.Select(r => new
            {
                r.regID,
                stuID = r.TabStu.stuName + " " + r.TabStu.stuSurname,
                courseID = r.TabCourses.courseName,
                r.regDate
            }).ToList();

            dgvReg.RowsDefaultCellStyle.BackColor = Color.White;
            dgvReg.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
            btnEdit.Name = "Edit";
            btnEdit.HeaderText = "";
            btnEdit.Text = "📝";
            btnEdit.UseColumnTextForButtonValue = true;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.DefaultCellStyle.ForeColor = Color.Green;

            DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn();
            btnRemove.Name = "Remove";
            btnRemove.HeaderText = "";
            btnRemove.Text = "🗑";
            btnRemove.UseColumnTextForButtonValue = true;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.DefaultCellStyle.ForeColor = Color.Red;

            if (!dgvReg.Columns.Contains("Edit"))
                dgvReg.Columns.Add(btnEdit);

            if (!dgvReg.Columns.Contains("Remove"))
                dgvReg.Columns.Add(btnRemove);

            dgvReg.Columns["regID"].HeaderText = "ID";
            dgvReg.Columns["stuID"].HeaderText = "Student";
            dgvReg.Columns["courseID"].HeaderText = "Course";
            dgvReg.Columns["regDate"].HeaderText = "Registration Date";
        }

        void loadComboBoxes()
        {
            cmbStu.DataSource = sis.TabStu.Select(s => new { s.stuID, FullName = s.stuName + " " + s.stuSurname }).ToList();
            cmbStu.DisplayMember = "FullName";
            cmbStu.ValueMember = "stuID";

            cmbStu.SelectedIndex = -1;

            cmbCourse.DataSource = sis.TabCourses.ToList();
            cmbCourse.DisplayMember = "courseName";
            cmbCourse.ValueMember = "courseID";

            cmbCourse.SelectedIndex = -1;
        }

        private void lstStu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStu.SelectedValue == null) return;

            TabStu stu = lstStu.SelectedItem as TabStu;

            if (stu == null) return;

            int id = stu.stuID;

            lstCourses.DataSource = sis.TabReg
                .Where(r => r.stuID == id)
                .Select(r => new
                {
                    Course = r.TabCourses.courseName,
                }).ToList();

            lstCourses.DisplayMember = "Course";
        }
        #endregion
        #endregion

        private void Form1_Load(object sender, EventArgs e)
        {
            stuList();
            courseList();
            regList();

            loadComboBoxes();

            lstStu.DataSource = sis.TabStu.ToList();
            lstStu.DisplayMember = "stuName";
            lstStu.ValueMember = "stuID";
        }

        # region /// Tab Control ///
        #region // Student Tab //
        private void btnAddStu_Click(object sender, EventArgs e)
        {
            TabStu stu = new TabStu();

            stu.stuName = txtStuName.Text;
            stu.stuSurname = txtStuSurname.Text;
            stu.stuEmail = txtStuEmail.Text;

            sis.TabStu.Add(stu);
            sis.SaveChanges();

            stuList();
            loadComboBoxes();
        }

        private void btnDeleteStu_Click(object sender, EventArgs e)
        {
            int deleteID = Convert.ToInt32(dgvStu.CurrentRow.Cells["stuID"].Value);

            TabStu stu = sis.TabStu.Find(deleteID);

            sis.TabStu.Remove(stu);
            sis.SaveChanges();

            stuList();
            loadComboBoxes();
        }

        private void btnUpdateStu_Click(object sender, EventArgs e)
        {
            int updateID = Convert.ToInt32(dgvStu.CurrentRow.Cells["stuID"].Value);

            TabStu stu = sis.TabStu.Find(updateID);

            stu.stuName = txtStuName.Text;
            stu.stuSurname= txtStuSurname.Text;
            stu.stuEmail= txtStuEmail.Text;

            sis.SaveChanges();

            stuList();
            loadComboBoxes();
        }

        private void dgvStu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvStu.Rows[e.RowIndex].Cells["stuID"].Value);

            if (dgvStu.Columns[e.ColumnIndex].Name == "Edit")
            {
                TabStu stu = sis.TabStu.Find(id);

                txtStuName.Text = stu.stuName;
                txtStuSurname.Text = stu.stuSurname;
                txtStuEmail.Text = stu.stuEmail;
            }
            else if (dgvStu.Columns[e.ColumnIndex].Name == "Remove")
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Delete Student",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    TabStu stu = sis.TabStu.Find(id);

                    sis.TabStu.Remove(stu);
                    sis.SaveChanges();

                    stuList();
                    loadComboBoxes();
                }
            }
        }

        #endregion

        #region // Course Tab //
        private void btnCourseADD_Click(object sender, EventArgs e)
        {
            TabCourses course = new TabCourses();

            course.courseCode = txtCourseCode.Text;
            course.courseName = txtCourseName.Text;
            course.courseCredit = Convert.ToInt32(txtCourseCredit.Text);

            sis.TabCourses.Add(course);
            sis.SaveChanges();

            courseList();
            loadComboBoxes();
        }

        private void btnCourseDELETE_Click(object sender, EventArgs e)
        {
            int deleteID = Convert.ToInt32(dgvCourse.CurrentRow.Cells["courseID"].Value);

            TabCourses course = sis.TabCourses.Find(deleteID);

            sis.TabCourses.Remove(course);
            sis.SaveChanges();

            courseList();
            loadComboBoxes();
        }

        private void btnCourseUPDATE_Click(object sender, EventArgs e)
        {
            int updateID = Convert.ToInt32(dgvCourse.CurrentRow.Cells["courseID"].Value);

            TabCourses course = sis.TabCourses.Find(updateID);

            course.courseCode = txtCourseCode.Text;
            course.courseName = txtCourseName.Text;
            course.courseCredit = Convert.ToInt32(txtCourseCredit.Text);

            sis.SaveChanges();

            courseList();
            loadComboBoxes();
        }

        private void dgvCourse_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvCourse.Rows[e.RowIndex].Cells["courseID"].Value);

            if (dgvCourse.Columns[e.ColumnIndex].Name == "Edit")
            {
                TabCourses course = sis.TabCourses.Find(id);

                txtCourseCode.Text = course.courseCode;
                txtCourseName.Text = course.courseName;
                txtCourseCredit.Text = course.courseCredit.ToString();
            }
            else if (dgvCourse.Columns[e.ColumnIndex].Name == "Remove")
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this course?",
                    "Delete Course",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    TabCourses course = sis.TabCourses.Find(id);

                    sis.TabCourses.Remove(course);
                    sis.SaveChanges();

                    courseList();
                    loadComboBoxes();
                }
            }
        }
        #endregion

        #region // Registration Tab //
        private void btnRegADD_Click(object sender, EventArgs e)
        {
            TabReg reg = new TabReg();

            reg.stuID = Convert.ToInt32(cmbStu.SelectedValue);
            reg.courseID = Convert.ToInt32(cmbCourse.SelectedValue);
            reg.regDate = dtpRegDate.Value;

            sis.TabReg.Add(reg);
            sis.SaveChanges();

            regList();
        }

        private void btnRegDELETE_Click(object sender, EventArgs e)
        {
            int deleteID = Convert.ToInt32(dgvReg.CurrentRow.Cells["regID"].Value);

            TabReg reg = sis.TabReg.Find(deleteID);

            sis.TabReg.Remove(reg);
            sis.SaveChanges();

            regList();
        }

        private void btnRegUPDATE_Click(object sender, EventArgs e)
        {
            int updateID = Convert.ToInt32(dgvReg.CurrentRow.Cells["regID"].Value);

            TabReg reg = sis.TabReg.Find(updateID);

            reg.stuID = Convert.ToInt32(cmbStu.SelectedValue);
            reg.courseID = Convert.ToInt32(cmbCourse.SelectedValue);
            reg.regDate = dtpRegDate.Value;

            sis.SaveChanges();

            regList();
        }

        private void dgvReg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvReg.Rows[e.RowIndex].Cells["regID"].Value);

            if (dgvReg.Columns[e.ColumnIndex].Name == "Edit")
            {
                TabReg reg = sis.TabReg.Find(id);

                cmbStu.SelectedValue = reg.stuID;
                cmbCourse.SelectedValue = reg.courseID;
                dtpRegDate.Value = (DateTime)reg.regDate;
            }
            else if (dgvReg.Columns[e.ColumnIndex].Name == "Remove")
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this registration?",
                    "Delete Registration",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    TabReg reg = sis.TabReg.Find(id);

                    sis.TabReg.Remove(reg);
                    sis.SaveChanges();

                    regList();
                }
            }
        }
        #endregion
        #endregion

        #region // Localization //
        public void ChangeLanguage(string cultureCode)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);
            this.Controls.Clear();
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);

            stuList();
            courseList();
            regList();
        }

        private void btnEnglish_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en-EN");
        }

        private void btnTurkish_Click(object sender, EventArgs e)
        {
            ChangeLanguage("tr-TR");
        }
        #endregion

        #region // Print //
        private void docStu_PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 50;

            foreach (var item in lstStu.Items)
            {
                e.Graphics.DrawString(
                    lstStu.GetItemText(item),
                    new Font("Arial", 12),
                    Brushes.Black, 50, y);

                y += 25;
            }
        }

        private void docCourse_PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 50;

            foreach (var item in lstCourses.Items)
            {
                e.Graphics.DrawString(
                    lstCourses.GetItemText(item),
                    new Font("Arial", 12),
                    Brushes.Black, 50, y);

                y += 25;
            }
        }

        private void btnPDFStu_Click(object sender, EventArgs e)
        {
            docStu.Print();
        }

        private void btnPDFCourse_Click(object sender, EventArgs e)
        {
            docCourse.Print();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDialog1.Document = docStu;

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                docStu.Print();
            }
        }

        private void btnPrintCourse_Click(object sender, EventArgs e)
        {
            printDialog1.Document = docCourse;

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                docCourse.Print();
            }
        }

        private void btnExcelStu_Click(object sender, EventArgs e)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Students");

                ws.Cell(1, 1).Value = "Students";

                int row = 2;

                foreach (var item in lstStu.Items)
                {
                    ws.Cell(row++, 1).Value = lstStu.GetItemText(item);
                }

                wb.SaveAs("Students.xlsx");
            }
        }

        private void btnExcelCourse_Click(object sender, EventArgs e)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Courses");

                ws.Cell(1, 1).Value = "Courses";

                int row = 2;

                foreach (var item in lstCourses.Items)
                {
                    ws.Cell(row++, 1).Value = lstCourses.GetItemText(item);
                }

                wb.SaveAs("Courses.xlsx");
            }
        }

        private void btnWordStu_Click(object sender, EventArgs e)
        {
            using (WordprocessingDocument doc =
            WordprocessingDocument.Create("Students.docx",
            WordprocessingDocumentType.Document))
            {
                MainDocumentPart main = doc.AddMainDocumentPart();
                main.Document = new Document();
                Body body = new Body();

                body.Append(new Paragraph(new Run(
                    new Text("Student List"))));

                foreach (var item in lstStu.Items)
                {
                    body.Append(new Paragraph(new Run(
                        new Text(lstStu.GetItemText(item)))));
                }

                main.Document.Append(body);
                main.Document.Save();
            }
        }

        private void btnWordCourse_Click(object sender, EventArgs e)
        {
            using (WordprocessingDocument doc =
            WordprocessingDocument.Create("Courses.docx",
            WordprocessingDocumentType.Document))
            {
                MainDocumentPart main = doc.AddMainDocumentPart();
                main.Document = new Document();
                Body body = new Body();

                body.Append(new Paragraph(new Run(
                    new Text("Course List"))));

                foreach (var item in lstCourses.Items)
                {
                    body.Append(new Paragraph(new Run(
                        new Text(lstCourses.GetItemText(item)))));
                }

                main.Document.Append(body);
                main.Document.Save();
            }
        }
        #endregion
    }
}