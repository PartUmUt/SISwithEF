using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.Design.WebControls;
using System.Windows.Forms;

namespace SISwithEF
{
    public partial class Form1: MaterialForm
    {
        public Form1()
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);
        }
        sisDBEntities sis = new sisDBEntities();

        void stuList()
        {
            dgvStu.DataSource = sis.TabStu.ToList();

            dgvStu.Columns["stuID"].HeaderText = "ID";
            dgvStu.Columns["stuName"].HeaderText = "Name";
            dgvStu.Columns["stuSurname"].HeaderText = "Surname";
            dgvStu.Columns["stuEmail"].HeaderText = "E-mail";

            txtStuName.Clear();
            txtStuSurname.Clear();
            txtStuEmail.Clear();

            dgvStu.Columns["TabReg"].Visible = false;
        }

        void courseList()
        {
            dgvCourse.DataSource = sis.TabCourses.ToList();

            dgvCourse.Columns["courseID"].HeaderText = "ID";
            dgvCourse.Columns["courseCode"].HeaderText = "Code";
            dgvCourse.Columns["courseName"].HeaderText = "Name";
            dgvCourse.Columns["coursecredit"].HeaderText = "Credit";

            txtCourseCode.Clear();
            txtCourseName.Clear();
            txtCourseCredit.Clear();

            dgvCourse.Columns["TabReg"].Visible = false;
        }

        void regList()
        {
            dgvReg.DataSource = sis.TabReg.ToList();

            dgvReg.Columns["regID"].HeaderText = "ID";
            dgvReg.Columns["stuID"].HeaderText = "Student ID";
            dgvReg.Columns["courseID"].HeaderText = "Course ID";
            dgvReg.Columns["regDate"].HeaderText = "Regsiteration Date";

            txtStuID.Clear();
            txtCourseID.Clear();
            txtRegDate.Clear();

            dgvReg.Columns["TabStu"].Visible = false;
            dgvReg.Columns["TabCourses"].Visible = false;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            stuList();
            courseList();
            regList();
        }

        private void btnAddStu_Click(object sender, EventArgs e)
        {
            TabStu stu = new TabStu();

            stu.stuName = txtStuName.Text;
            stu.stuSurname = txtStuSurname.Text;
            stu.stuEmail = txtStuEmail.Text;

            sis.TabStu.Add(stu);
            sis.SaveChanges();

            stuList();
        }

        private void btnDeleteStu_Click(object sender, EventArgs e)
        {
            int deleteID = Convert.ToInt32(dgvStu.CurrentRow.Cells[0].Value);

            TabStu stu = sis.TabStu.Find(deleteID);

            sis.TabStu.Remove(stu);
            sis.SaveChanges();

            stuList();
        }

        private void btnUpdateStu_Click(object sender, EventArgs e)
        {
            int updateID = Convert.ToInt32(dgvStu.CurrentRow.Cells[0].Value);

            TabStu stu = sis.TabStu.Find(updateID);

            stu.stuName = txtStuName.Text;
            stu.stuSurname= txtStuSurname.Text;
            stu.stuEmail= txtStuEmail.Text;

            sis.SaveChanges();

            stuList();
        }

        private void btnCourseADD_Click(object sender, EventArgs e)
        {
            TabCourses course = new TabCourses();

            course.courseCode = txtCourseCode.Text;
            course.courseName = txtCourseName.Text;
            course.courseCredit = Convert.ToInt32(txtCourseCredit.Text);

            sis.TabCourses.Add(course);
            sis.SaveChanges();

            courseList();
        }

        private void btnCourseDELETE_Click(object sender, EventArgs e)
        {
            int deleteID = Convert.ToInt32(dgvCourse.CurrentRow.Cells[0].Value);

            TabCourses course = sis.TabCourses.Find(deleteID);

            sis.TabCourses.Remove(course);
            sis.SaveChanges();

            stuList();
        }

        private void btnCourseUPDATE_Click(object sender, EventArgs e)
        {
            int updateID = Convert.ToInt32(dgvCourse.CurrentRow.Cells["0"].Value);

            TabCourses course = sis.TabCourses.Find(updateID);

            course.courseCode = txtCourseCode.Text;
            course.courseName = txtCourseName.Text;
            course.courseCredit = Convert.ToInt32(txtCourseCredit.Text);

            sis.SaveChanges();

            courseList();
        }

        private void btnRegADD_Click(object sender, EventArgs e)
        {
            TabReg reg = new TabReg();

            reg.stuID = Convert.ToInt32(txtStuID.Text);
            reg.courseID = Convert.ToInt32(txtCourseID.Text);
            reg.regDate = DateTime.Parse(txtRegDate.Text);

            sis.TabReg.Add(reg);
            sis.SaveChanges();

            regList();
        }

        private void btnRegDELETE_Click(object sender, EventArgs e)
        {
            int deleteID = Convert.ToInt32(dgvReg.CurrentRow.Cells[0].Value);

            TabReg reg = sis.TabReg.Find(deleteID);

            sis.TabReg.Remove(reg);
            sis.SaveChanges();

            regList();
        }

        private void btnRegUPDATE_Click(object sender, EventArgs e)
        {
            int updateID = Convert.ToInt32(dgvReg.CurrentRow.Cells[0].Value);

            TabReg reg = sis.TabReg.Find(updateID);

            reg.stuID = Convert.ToInt32(txtStuID.Text);
            reg.courseID = Convert.ToInt32(txtCourseID.Text);
            reg.regDate = DateTime.Parse(txtRegDate.Text);

            sis.SaveChanges();

            regList();
        }
    }
}