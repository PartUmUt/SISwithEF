namespace SISwithEF
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.materialTabControl1 = new MaterialSkin.Controls.MaterialTabControl();
            this.tabMainPage = new System.Windows.Forms.TabPage();
            this.tabStu = new System.Windows.Forms.TabPage();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.txtStuEmail = new MaterialSkin.Controls.MaterialTextBox();
            this.txtStuSurname = new MaterialSkin.Controls.MaterialTextBox();
            this.btnUpdateStu = new MaterialSkin.Controls.MaterialButton();
            this.btnDeleteStu = new MaterialSkin.Controls.MaterialButton();
            this.btnAddStu = new MaterialSkin.Controls.MaterialButton();
            this.dgvStu = new System.Windows.Forms.DataGridView();
            this.txtStuName = new MaterialSkin.Controls.MaterialTextBox();
            this.tabCourse = new System.Windows.Forms.TabPage();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.txtCourseCredit = new MaterialSkin.Controls.MaterialTextBox();
            this.txtCourseName = new MaterialSkin.Controls.MaterialTextBox();
            this.btnCourseUPDATE = new MaterialSkin.Controls.MaterialButton();
            this.btnCourseDELETE = new MaterialSkin.Controls.MaterialButton();
            this.btnCourseADD = new MaterialSkin.Controls.MaterialButton();
            this.dgvCourse = new System.Windows.Forms.DataGridView();
            this.txtCourseCode = new MaterialSkin.Controls.MaterialTextBox();
            this.tabReg = new System.Windows.Forms.TabPage();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.txtRegDate = new MaterialSkin.Controls.MaterialTextBox();
            this.txtCourseID = new MaterialSkin.Controls.MaterialTextBox();
            this.btnRegUPDATE = new MaterialSkin.Controls.MaterialButton();
            this.btnRegDELETE = new MaterialSkin.Controls.MaterialButton();
            this.btnRegADD = new MaterialSkin.Controls.MaterialButton();
            this.dgvReg = new System.Windows.Forms.DataGridView();
            this.txtStuID = new MaterialSkin.Controls.MaterialTextBox();
            this.Settings = new System.Windows.Forms.TabPage();
            this.imageSIS = new System.Windows.Forms.ImageList(this.components);
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.materialTabControl1.SuspendLayout();
            this.tabStu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStu)).BeginInit();
            this.tabCourse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourse)).BeginInit();
            this.tabReg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReg)).BeginInit();
            this.SuspendLayout();
            // 
            // materialTabControl1
            // 
            this.materialTabControl1.Controls.Add(this.tabMainPage);
            this.materialTabControl1.Controls.Add(this.tabStu);
            this.materialTabControl1.Controls.Add(this.tabCourse);
            this.materialTabControl1.Controls.Add(this.tabReg);
            this.materialTabControl1.Controls.Add(this.Settings);
            this.materialTabControl1.Depth = 0;
            this.materialTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialTabControl1.ImageList = this.imageSIS;
            this.materialTabControl1.Location = new System.Drawing.Point(3, 64);
            this.materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl1.Multiline = true;
            this.materialTabControl1.Name = "materialTabControl1";
            this.materialTabControl1.SelectedIndex = 0;
            this.materialTabControl1.Size = new System.Drawing.Size(789, 449);
            this.materialTabControl1.TabIndex = 0;
            // 
            // tabMainPage
            // 
            this.tabMainPage.ImageKey = "icons8-home-48.png";
            this.tabMainPage.Location = new System.Drawing.Point(4, 25);
            this.tabMainPage.Name = "tabMainPage";
            this.tabMainPage.Padding = new System.Windows.Forms.Padding(3);
            this.tabMainPage.Size = new System.Drawing.Size(781, 420);
            this.tabMainPage.TabIndex = 0;
            this.tabMainPage.Text = "Main Page";
            this.tabMainPage.UseVisualStyleBackColor = true;
            // 
            // tabStu
            // 
            this.tabStu.Controls.Add(this.materialLabel1);
            this.tabStu.Controls.Add(this.txtStuEmail);
            this.tabStu.Controls.Add(this.txtStuSurname);
            this.tabStu.Controls.Add(this.btnUpdateStu);
            this.tabStu.Controls.Add(this.btnDeleteStu);
            this.tabStu.Controls.Add(this.btnAddStu);
            this.tabStu.Controls.Add(this.dgvStu);
            this.tabStu.Controls.Add(this.txtStuName);
            this.tabStu.ImageKey = "icons8-people-48.png";
            this.tabStu.Location = new System.Drawing.Point(4, 25);
            this.tabStu.Name = "tabStu";
            this.tabStu.Padding = new System.Windows.Forms.Padding(3);
            this.tabStu.Size = new System.Drawing.Size(781, 420);
            this.tabStu.TabIndex = 1;
            this.tabStu.Text = "Students";
            this.tabStu.UseVisualStyleBackColor = true;
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.Location = new System.Drawing.Point(6, 21);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(154, 19);
            this.materialLabel1.TabIndex = 7;
            this.materialLabel1.Text = "Student Management";
            // 
            // txtStuEmail
            // 
            this.txtStuEmail.AnimateReadOnly = false;
            this.txtStuEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuEmail.Depth = 0;
            this.txtStuEmail.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtStuEmail.Hint = "Student E-mail";
            this.txtStuEmail.LeadingIcon = null;
            this.txtStuEmail.Location = new System.Drawing.Point(6, 208);
            this.txtStuEmail.MaxLength = 50;
            this.txtStuEmail.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuEmail.Multiline = false;
            this.txtStuEmail.Name = "txtStuEmail";
            this.txtStuEmail.Size = new System.Drawing.Size(234, 50);
            this.txtStuEmail.TabIndex = 6;
            this.txtStuEmail.Text = "";
            this.txtStuEmail.TrailingIcon = null;
            // 
            // txtStuSurname
            // 
            this.txtStuSurname.AnimateReadOnly = false;
            this.txtStuSurname.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuSurname.Depth = 0;
            this.txtStuSurname.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtStuSurname.Hint = "Student Surname";
            this.txtStuSurname.LeadingIcon = null;
            this.txtStuSurname.Location = new System.Drawing.Point(6, 133);
            this.txtStuSurname.MaxLength = 50;
            this.txtStuSurname.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuSurname.Multiline = false;
            this.txtStuSurname.Name = "txtStuSurname";
            this.txtStuSurname.Size = new System.Drawing.Size(234, 50);
            this.txtStuSurname.TabIndex = 5;
            this.txtStuSurname.Text = "";
            this.txtStuSurname.TrailingIcon = null;
            // 
            // btnUpdateStu
            // 
            this.btnUpdateStu.AutoSize = false;
            this.btnUpdateStu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUpdateStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnUpdateStu.Depth = 0;
            this.btnUpdateStu.DrawShadows = false;
            this.btnUpdateStu.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateStu.HighEmphasis = true;
            this.btnUpdateStu.Icon = null;
            this.btnUpdateStu.Location = new System.Drawing.Point(277, 208);
            this.btnUpdateStu.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnUpdateStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnUpdateStu.Name = "btnUpdateStu";
            this.btnUpdateStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnUpdateStu.Size = new System.Drawing.Size(130, 50);
            this.btnUpdateStu.TabIndex = 4;
            this.btnUpdateStu.Text = "UPDATE";
            this.btnUpdateStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnUpdateStu.UseAccentColor = false;
            this.btnUpdateStu.UseVisualStyleBackColor = true;
            this.btnUpdateStu.Click += new System.EventHandler(this.btnUpdateStu_Click);
            // 
            // btnDeleteStu
            // 
            this.btnDeleteStu.AutoSize = false;
            this.btnDeleteStu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDeleteStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDeleteStu.Depth = 0;
            this.btnDeleteStu.HighEmphasis = true;
            this.btnDeleteStu.Icon = null;
            this.btnDeleteStu.Location = new System.Drawing.Point(277, 133);
            this.btnDeleteStu.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDeleteStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDeleteStu.Name = "btnDeleteStu";
            this.btnDeleteStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDeleteStu.Size = new System.Drawing.Size(130, 50);
            this.btnDeleteStu.TabIndex = 3;
            this.btnDeleteStu.Text = "DELETE";
            this.btnDeleteStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDeleteStu.UseAccentColor = false;
            this.btnDeleteStu.UseVisualStyleBackColor = true;
            this.btnDeleteStu.Click += new System.EventHandler(this.btnDeleteStu_Click);
            // 
            // btnAddStu
            // 
            this.btnAddStu.AutoSize = false;
            this.btnAddStu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAddStu.Depth = 0;
            this.btnAddStu.HighEmphasis = true;
            this.btnAddStu.Icon = null;
            this.btnAddStu.Location = new System.Drawing.Point(277, 57);
            this.btnAddStu.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAddStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAddStu.Name = "btnAddStu";
            this.btnAddStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAddStu.Size = new System.Drawing.Size(130, 50);
            this.btnAddStu.TabIndex = 2;
            this.btnAddStu.Text = "ADD";
            this.btnAddStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAddStu.UseAccentColor = false;
            this.btnAddStu.UseVisualStyleBackColor = true;
            this.btnAddStu.Click += new System.EventHandler(this.btnAddStu_Click);
            // 
            // dgvStu
            // 
            this.dgvStu.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStu.Location = new System.Drawing.Point(3, 271);
            this.dgvStu.Name = "dgvStu";
            this.dgvStu.RowHeadersWidth = 51;
            this.dgvStu.RowTemplate.Height = 24;
            this.dgvStu.Size = new System.Drawing.Size(700, 153);
            this.dgvStu.TabIndex = 1;
            // 
            // txtStuName
            // 
            this.txtStuName.AnimateReadOnly = false;
            this.txtStuName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuName.Depth = 0;
            this.txtStuName.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtStuName.Hint = "Student Name";
            this.txtStuName.LeadingIcon = null;
            this.txtStuName.Location = new System.Drawing.Point(6, 57);
            this.txtStuName.MaxLength = 50;
            this.txtStuName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuName.Multiline = false;
            this.txtStuName.Name = "txtStuName";
            this.txtStuName.Size = new System.Drawing.Size(234, 50);
            this.txtStuName.TabIndex = 0;
            this.txtStuName.Text = "";
            this.txtStuName.TrailingIcon = null;
            // 
            // tabCourse
            // 
            this.tabCourse.Controls.Add(this.materialLabel2);
            this.tabCourse.Controls.Add(this.txtCourseCredit);
            this.tabCourse.Controls.Add(this.txtCourseName);
            this.tabCourse.Controls.Add(this.btnCourseUPDATE);
            this.tabCourse.Controls.Add(this.btnCourseDELETE);
            this.tabCourse.Controls.Add(this.btnCourseADD);
            this.tabCourse.Controls.Add(this.dgvCourse);
            this.tabCourse.Controls.Add(this.txtCourseCode);
            this.tabCourse.ImageKey = "icons8-book-48.png";
            this.tabCourse.Location = new System.Drawing.Point(4, 25);
            this.tabCourse.Name = "tabCourse";
            this.tabCourse.Size = new System.Drawing.Size(781, 420);
            this.tabCourse.TabIndex = 2;
            this.tabCourse.Text = "Courses";
            this.tabCourse.UseVisualStyleBackColor = true;
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel2.Location = new System.Drawing.Point(6, 21);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(148, 19);
            this.materialLabel2.TabIndex = 15;
            this.materialLabel2.Text = "Course Management";
            // 
            // txtCourseCredit
            // 
            this.txtCourseCredit.AnimateReadOnly = false;
            this.txtCourseCredit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseCredit.Depth = 0;
            this.txtCourseCredit.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseCredit.Hint = "Course Credit";
            this.txtCourseCredit.LeadingIcon = null;
            this.txtCourseCredit.Location = new System.Drawing.Point(6, 208);
            this.txtCourseCredit.MaxLength = 50;
            this.txtCourseCredit.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseCredit.Multiline = false;
            this.txtCourseCredit.Name = "txtCourseCredit";
            this.txtCourseCredit.Size = new System.Drawing.Size(234, 50);
            this.txtCourseCredit.TabIndex = 14;
            this.txtCourseCredit.Text = "";
            this.txtCourseCredit.TrailingIcon = null;
            // 
            // txtCourseName
            // 
            this.txtCourseName.AnimateReadOnly = false;
            this.txtCourseName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseName.Depth = 0;
            this.txtCourseName.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseName.Hint = "Course Name";
            this.txtCourseName.LeadingIcon = null;
            this.txtCourseName.Location = new System.Drawing.Point(6, 133);
            this.txtCourseName.MaxLength = 50;
            this.txtCourseName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseName.Multiline = false;
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new System.Drawing.Size(234, 50);
            this.txtCourseName.TabIndex = 13;
            this.txtCourseName.Text = "";
            this.txtCourseName.TrailingIcon = null;
            // 
            // btnCourseUPDATE
            // 
            this.btnCourseUPDATE.AutoSize = false;
            this.btnCourseUPDATE.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseUPDATE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseUPDATE.Depth = 0;
            this.btnCourseUPDATE.DrawShadows = false;
            this.btnCourseUPDATE.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCourseUPDATE.HighEmphasis = true;
            this.btnCourseUPDATE.Icon = null;
            this.btnCourseUPDATE.Location = new System.Drawing.Point(277, 208);
            this.btnCourseUPDATE.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseUPDATE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseUPDATE.Name = "btnCourseUPDATE";
            this.btnCourseUPDATE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseUPDATE.Size = new System.Drawing.Size(130, 50);
            this.btnCourseUPDATE.TabIndex = 12;
            this.btnCourseUPDATE.Text = "UPDATE";
            this.btnCourseUPDATE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseUPDATE.UseAccentColor = false;
            this.btnCourseUPDATE.UseVisualStyleBackColor = true;
            this.btnCourseUPDATE.Click += new System.EventHandler(this.btnCourseUPDATE_Click);
            // 
            // btnCourseDELETE
            // 
            this.btnCourseDELETE.AutoSize = false;
            this.btnCourseDELETE.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseDELETE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseDELETE.Depth = 0;
            this.btnCourseDELETE.HighEmphasis = true;
            this.btnCourseDELETE.Icon = null;
            this.btnCourseDELETE.Location = new System.Drawing.Point(277, 133);
            this.btnCourseDELETE.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseDELETE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseDELETE.Name = "btnCourseDELETE";
            this.btnCourseDELETE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseDELETE.Size = new System.Drawing.Size(130, 50);
            this.btnCourseDELETE.TabIndex = 11;
            this.btnCourseDELETE.Text = "DELETE";
            this.btnCourseDELETE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseDELETE.UseAccentColor = false;
            this.btnCourseDELETE.UseVisualStyleBackColor = true;
            this.btnCourseDELETE.Click += new System.EventHandler(this.btnCourseDELETE_Click);
            // 
            // btnCourseADD
            // 
            this.btnCourseADD.AutoSize = false;
            this.btnCourseADD.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseADD.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseADD.Depth = 0;
            this.btnCourseADD.HighEmphasis = true;
            this.btnCourseADD.Icon = null;
            this.btnCourseADD.Location = new System.Drawing.Point(277, 57);
            this.btnCourseADD.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseADD.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseADD.Name = "btnCourseADD";
            this.btnCourseADD.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseADD.Size = new System.Drawing.Size(130, 50);
            this.btnCourseADD.TabIndex = 10;
            this.btnCourseADD.Text = "ADD";
            this.btnCourseADD.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseADD.UseAccentColor = false;
            this.btnCourseADD.UseVisualStyleBackColor = true;
            this.btnCourseADD.Click += new System.EventHandler(this.btnCourseADD_Click);
            // 
            // dgvCourse
            // 
            this.dgvCourse.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCourse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourse.Location = new System.Drawing.Point(3, 271);
            this.dgvCourse.Name = "dgvCourse";
            this.dgvCourse.RowHeadersWidth = 51;
            this.dgvCourse.RowTemplate.Height = 24;
            this.dgvCourse.Size = new System.Drawing.Size(700, 153);
            this.dgvCourse.TabIndex = 9;
            // 
            // txtCourseCode
            // 
            this.txtCourseCode.AnimateReadOnly = false;
            this.txtCourseCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseCode.Depth = 0;
            this.txtCourseCode.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseCode.Hint = "Course Code";
            this.txtCourseCode.LeadingIcon = null;
            this.txtCourseCode.Location = new System.Drawing.Point(6, 57);
            this.txtCourseCode.MaxLength = 50;
            this.txtCourseCode.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseCode.Multiline = false;
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Size = new System.Drawing.Size(234, 50);
            this.txtCourseCode.TabIndex = 8;
            this.txtCourseCode.Text = "";
            this.txtCourseCode.TrailingIcon = null;
            // 
            // tabReg
            // 
            this.tabReg.Controls.Add(this.materialLabel3);
            this.tabReg.Controls.Add(this.txtRegDate);
            this.tabReg.Controls.Add(this.txtCourseID);
            this.tabReg.Controls.Add(this.btnRegUPDATE);
            this.tabReg.Controls.Add(this.btnRegDELETE);
            this.tabReg.Controls.Add(this.btnRegADD);
            this.tabReg.Controls.Add(this.dgvReg);
            this.tabReg.Controls.Add(this.txtStuID);
            this.tabReg.ImageKey = "icons8-calendar-48.png";
            this.tabReg.Location = new System.Drawing.Point(4, 25);
            this.tabReg.Name = "tabReg";
            this.tabReg.Size = new System.Drawing.Size(781, 420);
            this.tabReg.TabIndex = 3;
            this.tabReg.Text = "Registerations";
            this.tabReg.UseVisualStyleBackColor = true;
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel3.Location = new System.Drawing.Point(6, 21);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(200, 19);
            this.materialLabel3.TabIndex = 23;
            this.materialLabel3.Text = "Registerations Management";
            // 
            // txtRegDate
            // 
            this.txtRegDate.AnimateReadOnly = false;
            this.txtRegDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRegDate.Depth = 0;
            this.txtRegDate.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtRegDate.Hint = "Registeration Date";
            this.txtRegDate.LeadingIcon = null;
            this.txtRegDate.Location = new System.Drawing.Point(6, 208);
            this.txtRegDate.MaxLength = 50;
            this.txtRegDate.MouseState = MaterialSkin.MouseState.OUT;
            this.txtRegDate.Multiline = false;
            this.txtRegDate.Name = "txtRegDate";
            this.txtRegDate.Size = new System.Drawing.Size(234, 50);
            this.txtRegDate.TabIndex = 22;
            this.txtRegDate.Text = "";
            this.txtRegDate.TrailingIcon = null;
            // 
            // txtCourseID
            // 
            this.txtCourseID.AnimateReadOnly = false;
            this.txtCourseID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseID.Depth = 0;
            this.txtCourseID.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseID.Hint = "Course ID";
            this.txtCourseID.LeadingIcon = null;
            this.txtCourseID.Location = new System.Drawing.Point(6, 133);
            this.txtCourseID.MaxLength = 50;
            this.txtCourseID.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseID.Multiline = false;
            this.txtCourseID.Name = "txtCourseID";
            this.txtCourseID.Size = new System.Drawing.Size(234, 50);
            this.txtCourseID.TabIndex = 21;
            this.txtCourseID.Text = "";
            this.txtCourseID.TrailingIcon = null;
            // 
            // btnRegUPDATE
            // 
            this.btnRegUPDATE.AutoSize = false;
            this.btnRegUPDATE.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegUPDATE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegUPDATE.Depth = 0;
            this.btnRegUPDATE.DrawShadows = false;
            this.btnRegUPDATE.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegUPDATE.HighEmphasis = true;
            this.btnRegUPDATE.Icon = null;
            this.btnRegUPDATE.Location = new System.Drawing.Point(277, 208);
            this.btnRegUPDATE.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegUPDATE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegUPDATE.Name = "btnRegUPDATE";
            this.btnRegUPDATE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegUPDATE.Size = new System.Drawing.Size(130, 50);
            this.btnRegUPDATE.TabIndex = 20;
            this.btnRegUPDATE.Text = "UPDATE";
            this.btnRegUPDATE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegUPDATE.UseAccentColor = false;
            this.btnRegUPDATE.UseVisualStyleBackColor = true;
            this.btnRegUPDATE.Click += new System.EventHandler(this.btnRegUPDATE_Click);
            // 
            // btnRegDELETE
            // 
            this.btnRegDELETE.AutoSize = false;
            this.btnRegDELETE.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegDELETE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegDELETE.Depth = 0;
            this.btnRegDELETE.HighEmphasis = true;
            this.btnRegDELETE.Icon = null;
            this.btnRegDELETE.Location = new System.Drawing.Point(277, 133);
            this.btnRegDELETE.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegDELETE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegDELETE.Name = "btnRegDELETE";
            this.btnRegDELETE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegDELETE.Size = new System.Drawing.Size(130, 50);
            this.btnRegDELETE.TabIndex = 19;
            this.btnRegDELETE.Text = "DELETE";
            this.btnRegDELETE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegDELETE.UseAccentColor = false;
            this.btnRegDELETE.UseVisualStyleBackColor = true;
            this.btnRegDELETE.Click += new System.EventHandler(this.btnRegDELETE_Click);
            // 
            // btnRegADD
            // 
            this.btnRegADD.AutoSize = false;
            this.btnRegADD.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRegADD.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegADD.Depth = 0;
            this.btnRegADD.HighEmphasis = true;
            this.btnRegADD.Icon = null;
            this.btnRegADD.Location = new System.Drawing.Point(277, 57);
            this.btnRegADD.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRegADD.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegADD.Name = "btnRegADD";
            this.btnRegADD.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegADD.Size = new System.Drawing.Size(130, 50);
            this.btnRegADD.TabIndex = 18;
            this.btnRegADD.Text = "ADD";
            this.btnRegADD.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegADD.UseAccentColor = false;
            this.btnRegADD.UseVisualStyleBackColor = true;
            this.btnRegADD.Click += new System.EventHandler(this.btnRegADD_Click);
            // 
            // dgvReg
            // 
            this.dgvReg.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvReg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReg.Location = new System.Drawing.Point(3, 271);
            this.dgvReg.Name = "dgvReg";
            this.dgvReg.RowHeadersWidth = 51;
            this.dgvReg.RowTemplate.Height = 24;
            this.dgvReg.Size = new System.Drawing.Size(700, 153);
            this.dgvReg.TabIndex = 17;
            // 
            // txtStuID
            // 
            this.txtStuID.AnimateReadOnly = false;
            this.txtStuID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuID.Depth = 0;
            this.txtStuID.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtStuID.Hint = "Student ID";
            this.txtStuID.LeadingIcon = null;
            this.txtStuID.Location = new System.Drawing.Point(6, 57);
            this.txtStuID.MaxLength = 50;
            this.txtStuID.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuID.Multiline = false;
            this.txtStuID.Name = "txtStuID";
            this.txtStuID.Size = new System.Drawing.Size(234, 50);
            this.txtStuID.TabIndex = 16;
            this.txtStuID.Text = "";
            this.txtStuID.TrailingIcon = null;
            // 
            // Settings
            // 
            this.Settings.ImageKey = "icons8-settings-48.png";
            this.Settings.Location = new System.Drawing.Point(4, 25);
            this.Settings.Name = "Settings";
            this.Settings.Size = new System.Drawing.Size(781, 420);
            this.Settings.TabIndex = 4;
            this.Settings.Text = "Settings";
            this.Settings.UseVisualStyleBackColor = true;
            // 
            // imageSIS
            // 
            this.imageSIS.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageSIS.ImageStream")));
            this.imageSIS.TransparentColor = System.Drawing.Color.Transparent;
            this.imageSIS.Images.SetKeyName(0, "icons8-book-48.png");
            this.imageSIS.Images.SetKeyName(1, "icons8-calendar-48.png");
            this.imageSIS.Images.SetKeyName(2, "icons8-home-48.png");
            this.imageSIS.Images.SetKeyName(3, "icons8-people-48.png");
            this.imageSIS.Images.SetKeyName(4, "icons8-search-48.png");
            this.imageSIS.Images.SetKeyName(5, "icons8-settings-48.png");
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "icons8-book-48.png");
            this.ımageList1.Images.SetKeyName(1, "icons8-calendar-48.png");
            this.ımageList1.Images.SetKeyName(2, "icons8-home-48.png");
            this.ımageList1.Images.SetKeyName(3, "icons8-people-48.png");
            this.ımageList1.Images.SetKeyName(4, "icons8-search-48.png");
            this.ımageList1.Images.SetKeyName(5, "icons8-settings-48.png");
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(795, 516);
            this.Controls.Add(this.materialTabControl1);
            this.DrawerIsOpen = true;
            this.DrawerShowIconsWhenHidden = true;
            this.DrawerTabControl = this.materialTabControl1;
            this.Name = "Form1";
            this.Text = "SIS | Student Information System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.materialTabControl1.ResumeLayout(false);
            this.tabStu.ResumeLayout(false);
            this.tabStu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStu)).EndInit();
            this.tabCourse.ResumeLayout(false);
            this.tabCourse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourse)).EndInit();
            this.tabReg.ResumeLayout(false);
            this.tabReg.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialTabControl materialTabControl1;
        private System.Windows.Forms.TabPage tabMainPage;
        private System.Windows.Forms.TabPage tabStu;
        private System.Windows.Forms.ImageList imageSIS;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.TabPage tabCourse;
        private System.Windows.Forms.TabPage tabReg;
        private System.Windows.Forms.TabPage Settings;
        private MaterialSkin.Controls.MaterialTextBox txtStuName;
        private System.Windows.Forms.DataGridView dgvStu;
        private MaterialSkin.Controls.MaterialTextBox txtStuEmail;
        private MaterialSkin.Controls.MaterialTextBox txtStuSurname;
        private MaterialSkin.Controls.MaterialButton btnUpdateStu;
        private MaterialSkin.Controls.MaterialButton btnDeleteStu;
        private MaterialSkin.Controls.MaterialButton btnAddStu;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialTextBox txtCourseCredit;
        private MaterialSkin.Controls.MaterialTextBox txtCourseName;
        private MaterialSkin.Controls.MaterialButton btnCourseUPDATE;
        private MaterialSkin.Controls.MaterialButton btnCourseDELETE;
        private MaterialSkin.Controls.MaterialButton btnCourseADD;
        private System.Windows.Forms.DataGridView dgvCourse;
        private MaterialSkin.Controls.MaterialTextBox txtCourseCode;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialTextBox txtRegDate;
        private MaterialSkin.Controls.MaterialTextBox txtCourseID;
        private MaterialSkin.Controls.MaterialButton btnRegUPDATE;
        private MaterialSkin.Controls.MaterialButton btnRegDELETE;
        private MaterialSkin.Controls.MaterialButton btnRegADD;
        private System.Windows.Forms.DataGridView dgvReg;
        private MaterialSkin.Controls.MaterialTextBox txtStuID;
    }
}

