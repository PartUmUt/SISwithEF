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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.dtpRegDate = new System.Windows.Forms.DateTimePicker();
            this.cmbCourse = new MaterialSkin.Controls.MaterialComboBox();
            this.cmbStu = new MaterialSkin.Controls.MaterialComboBox();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.btnRegUPDATE = new MaterialSkin.Controls.MaterialButton();
            this.btnRegDELETE = new MaterialSkin.Controls.MaterialButton();
            this.btnRegADD = new MaterialSkin.Controls.MaterialButton();
            this.dgvReg = new System.Windows.Forms.DataGridView();
            this.tabPrint = new System.Windows.Forms.TabPage();
            this.btnWordCourse = new MaterialSkin.Controls.MaterialButton();
            this.btnPDFCourse = new MaterialSkin.Controls.MaterialButton();
            this.btnExcelCourse = new MaterialSkin.Controls.MaterialButton();
            this.btnPrintCourse = new MaterialSkin.Controls.MaterialButton();
            this.btnWordStu = new MaterialSkin.Controls.MaterialButton();
            this.btnPDFStu = new MaterialSkin.Controls.MaterialButton();
            this.btnExcelStu = new MaterialSkin.Controls.MaterialButton();
            this.btnPrintStu = new MaterialSkin.Controls.MaterialButton();
            this.lstCourses = new System.Windows.Forms.ListBox();
            this.lstStu = new System.Windows.Forms.ListBox();
            this.Settings = new System.Windows.Forms.TabPage();
            this.btnTurkish = new MaterialSkin.Controls.MaterialButton();
            this.btnEnglish = new MaterialSkin.Controls.MaterialButton();
            this.imageSIS = new System.Windows.Forms.ImageList(this.components);
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.docStu = new System.Drawing.Printing.PrintDocument();
            this.docCourse = new System.Drawing.Printing.PrintDocument();
            this.materialTabControl1.SuspendLayout();
            this.tabStu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStu)).BeginInit();
            this.tabCourse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourse)).BeginInit();
            this.tabReg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReg)).BeginInit();
            this.tabPrint.SuspendLayout();
            this.Settings.SuspendLayout();
            this.SuspendLayout();
            // 
            // materialTabControl1
            // 
            this.materialTabControl1.Controls.Add(this.tabMainPage);
            this.materialTabControl1.Controls.Add(this.tabStu);
            this.materialTabControl1.Controls.Add(this.tabCourse);
            this.materialTabControl1.Controls.Add(this.tabReg);
            this.materialTabControl1.Controls.Add(this.tabPrint);
            this.materialTabControl1.Controls.Add(this.Settings);
            this.materialTabControl1.Depth = 0;
            resources.ApplyResources(this.materialTabControl1, "materialTabControl1");
            this.materialTabControl1.ImageList = this.imageSIS;
            this.materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl1.Multiline = true;
            this.materialTabControl1.Name = "materialTabControl1";
            this.materialTabControl1.SelectedIndex = 0;
            // 
            // tabMainPage
            // 
            resources.ApplyResources(this.tabMainPage, "tabMainPage");
            this.tabMainPage.Name = "tabMainPage";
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
            resources.ApplyResources(this.tabStu, "tabStu");
            this.tabStu.Name = "tabStu";
            this.tabStu.UseVisualStyleBackColor = true;
            // 
            // materialLabel1
            // 
            resources.ApplyResources(this.materialLabel1, "materialLabel1");
            this.materialLabel1.Depth = 0;
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            // 
            // txtStuEmail
            // 
            this.txtStuEmail.AnimateReadOnly = false;
            this.txtStuEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuEmail.Depth = 0;
            resources.ApplyResources(this.txtStuEmail, "txtStuEmail");
            this.txtStuEmail.LeadingIcon = null;
            this.txtStuEmail.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuEmail.Name = "txtStuEmail";
            this.txtStuEmail.TrailingIcon = null;
            // 
            // txtStuSurname
            // 
            this.txtStuSurname.AnimateReadOnly = false;
            this.txtStuSurname.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuSurname.Depth = 0;
            resources.ApplyResources(this.txtStuSurname, "txtStuSurname");
            this.txtStuSurname.LeadingIcon = null;
            this.txtStuSurname.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuSurname.Name = "txtStuSurname";
            this.txtStuSurname.TrailingIcon = null;
            // 
            // btnUpdateStu
            // 
            resources.ApplyResources(this.btnUpdateStu, "btnUpdateStu");
            this.btnUpdateStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnUpdateStu.Depth = 0;
            this.btnUpdateStu.DrawShadows = false;
            this.btnUpdateStu.HighEmphasis = true;
            this.btnUpdateStu.Icon = null;
            this.btnUpdateStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnUpdateStu.Name = "btnUpdateStu";
            this.btnUpdateStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnUpdateStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnUpdateStu.UseAccentColor = false;
            this.btnUpdateStu.UseVisualStyleBackColor = true;
            this.btnUpdateStu.Click += new System.EventHandler(this.btnUpdateStu_Click);
            // 
            // btnDeleteStu
            // 
            resources.ApplyResources(this.btnDeleteStu, "btnDeleteStu");
            this.btnDeleteStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDeleteStu.Depth = 0;
            this.btnDeleteStu.HighEmphasis = true;
            this.btnDeleteStu.Icon = null;
            this.btnDeleteStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDeleteStu.Name = "btnDeleteStu";
            this.btnDeleteStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDeleteStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDeleteStu.UseAccentColor = false;
            this.btnDeleteStu.UseVisualStyleBackColor = true;
            this.btnDeleteStu.Click += new System.EventHandler(this.btnDeleteStu_Click);
            // 
            // btnAddStu
            // 
            resources.ApplyResources(this.btnAddStu, "btnAddStu");
            this.btnAddStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAddStu.Depth = 0;
            this.btnAddStu.HighEmphasis = true;
            this.btnAddStu.Icon = null;
            this.btnAddStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAddStu.Name = "btnAddStu";
            this.btnAddStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAddStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAddStu.UseAccentColor = false;
            this.btnAddStu.UseVisualStyleBackColor = true;
            this.btnAddStu.Click += new System.EventHandler(this.btnAddStu_Click);
            // 
            // dgvStu
            // 
            this.dgvStu.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvStu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStu.DefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgvStu, "dgvStu");
            this.dgvStu.Name = "dgvStu";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStu.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStu.RowTemplate.Height = 24;
            this.dgvStu.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStu_CellContentClick);
            // 
            // txtStuName
            // 
            this.txtStuName.AnimateReadOnly = false;
            this.txtStuName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStuName.Depth = 0;
            resources.ApplyResources(this.txtStuName, "txtStuName");
            this.txtStuName.LeadingIcon = null;
            this.txtStuName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtStuName.Name = "txtStuName";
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
            resources.ApplyResources(this.tabCourse, "tabCourse");
            this.tabCourse.Name = "tabCourse";
            this.tabCourse.UseVisualStyleBackColor = true;
            // 
            // materialLabel2
            // 
            resources.ApplyResources(this.materialLabel2, "materialLabel2");
            this.materialLabel2.Depth = 0;
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            // 
            // txtCourseCredit
            // 
            this.txtCourseCredit.AnimateReadOnly = false;
            this.txtCourseCredit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseCredit.Depth = 0;
            resources.ApplyResources(this.txtCourseCredit, "txtCourseCredit");
            this.txtCourseCredit.LeadingIcon = null;
            this.txtCourseCredit.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseCredit.Name = "txtCourseCredit";
            this.txtCourseCredit.TrailingIcon = null;
            // 
            // txtCourseName
            // 
            this.txtCourseName.AnimateReadOnly = false;
            this.txtCourseName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseName.Depth = 0;
            resources.ApplyResources(this.txtCourseName, "txtCourseName");
            this.txtCourseName.LeadingIcon = null;
            this.txtCourseName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.TrailingIcon = null;
            // 
            // btnCourseUPDATE
            // 
            resources.ApplyResources(this.btnCourseUPDATE, "btnCourseUPDATE");
            this.btnCourseUPDATE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseUPDATE.Depth = 0;
            this.btnCourseUPDATE.DrawShadows = false;
            this.btnCourseUPDATE.HighEmphasis = true;
            this.btnCourseUPDATE.Icon = null;
            this.btnCourseUPDATE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseUPDATE.Name = "btnCourseUPDATE";
            this.btnCourseUPDATE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseUPDATE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseUPDATE.UseAccentColor = false;
            this.btnCourseUPDATE.UseVisualStyleBackColor = true;
            this.btnCourseUPDATE.Click += new System.EventHandler(this.btnCourseUPDATE_Click);
            // 
            // btnCourseDELETE
            // 
            resources.ApplyResources(this.btnCourseDELETE, "btnCourseDELETE");
            this.btnCourseDELETE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseDELETE.Depth = 0;
            this.btnCourseDELETE.HighEmphasis = true;
            this.btnCourseDELETE.Icon = null;
            this.btnCourseDELETE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseDELETE.Name = "btnCourseDELETE";
            this.btnCourseDELETE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseDELETE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseDELETE.UseAccentColor = false;
            this.btnCourseDELETE.UseVisualStyleBackColor = true;
            this.btnCourseDELETE.Click += new System.EventHandler(this.btnCourseDELETE_Click);
            // 
            // btnCourseADD
            // 
            resources.ApplyResources(this.btnCourseADD, "btnCourseADD");
            this.btnCourseADD.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseADD.Depth = 0;
            this.btnCourseADD.HighEmphasis = true;
            this.btnCourseADD.Icon = null;
            this.btnCourseADD.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseADD.Name = "btnCourseADD";
            this.btnCourseADD.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseADD.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseADD.UseAccentColor = false;
            this.btnCourseADD.UseVisualStyleBackColor = true;
            this.btnCourseADD.Click += new System.EventHandler(this.btnCourseADD_Click);
            // 
            // dgvCourse
            // 
            this.dgvCourse.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCourse.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCourse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCourse.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.dgvCourse, "dgvCourse");
            this.dgvCourse.Name = "dgvCourse";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCourse.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvCourse.RowTemplate.Height = 24;
            this.dgvCourse.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCourse_CellContentClick);
            // 
            // txtCourseCode
            // 
            this.txtCourseCode.AnimateReadOnly = false;
            this.txtCourseCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCourseCode.Depth = 0;
            resources.ApplyResources(this.txtCourseCode, "txtCourseCode");
            this.txtCourseCode.LeadingIcon = null;
            this.txtCourseCode.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.TrailingIcon = null;
            // 
            // tabReg
            // 
            this.tabReg.Controls.Add(this.dtpRegDate);
            this.tabReg.Controls.Add(this.cmbCourse);
            this.tabReg.Controls.Add(this.cmbStu);
            this.tabReg.Controls.Add(this.materialLabel3);
            this.tabReg.Controls.Add(this.btnRegUPDATE);
            this.tabReg.Controls.Add(this.btnRegDELETE);
            this.tabReg.Controls.Add(this.btnRegADD);
            this.tabReg.Controls.Add(this.dgvReg);
            resources.ApplyResources(this.tabReg, "tabReg");
            this.tabReg.Name = "tabReg";
            this.tabReg.UseVisualStyleBackColor = true;
            // 
            // dtpRegDate
            // 
            resources.ApplyResources(this.dtpRegDate, "dtpRegDate");
            this.dtpRegDate.Name = "dtpRegDate";
            // 
            // cmbCourse
            // 
            this.cmbCourse.AutoResize = false;
            this.cmbCourse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbCourse.Depth = 0;
            this.cmbCourse.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbCourse.DropDownHeight = 174;
            this.cmbCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCourse.DropDownWidth = 121;
            resources.ApplyResources(this.cmbCourse, "cmbCourse");
            this.cmbCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbCourse.FormattingEnabled = true;
            this.cmbCourse.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.StartIndex = 0;
            // 
            // cmbStu
            // 
            this.cmbStu.AutoResize = false;
            this.cmbStu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbStu.Depth = 0;
            this.cmbStu.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbStu.DropDownHeight = 174;
            this.cmbStu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStu.DropDownWidth = 121;
            resources.ApplyResources(this.cmbStu, "cmbStu");
            this.cmbStu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbStu.FormattingEnabled = true;
            this.cmbStu.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbStu.Name = "cmbStu";
            this.cmbStu.StartIndex = 0;
            // 
            // materialLabel3
            // 
            resources.ApplyResources(this.materialLabel3, "materialLabel3");
            this.materialLabel3.Depth = 0;
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            // 
            // btnRegUPDATE
            // 
            resources.ApplyResources(this.btnRegUPDATE, "btnRegUPDATE");
            this.btnRegUPDATE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegUPDATE.Depth = 0;
            this.btnRegUPDATE.DrawShadows = false;
            this.btnRegUPDATE.HighEmphasis = true;
            this.btnRegUPDATE.Icon = null;
            this.btnRegUPDATE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegUPDATE.Name = "btnRegUPDATE";
            this.btnRegUPDATE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegUPDATE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegUPDATE.UseAccentColor = false;
            this.btnRegUPDATE.UseVisualStyleBackColor = true;
            this.btnRegUPDATE.Click += new System.EventHandler(this.btnRegUPDATE_Click);
            // 
            // btnRegDELETE
            // 
            resources.ApplyResources(this.btnRegDELETE, "btnRegDELETE");
            this.btnRegDELETE.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegDELETE.Depth = 0;
            this.btnRegDELETE.HighEmphasis = true;
            this.btnRegDELETE.Icon = null;
            this.btnRegDELETE.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegDELETE.Name = "btnRegDELETE";
            this.btnRegDELETE.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegDELETE.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegDELETE.UseAccentColor = false;
            this.btnRegDELETE.UseVisualStyleBackColor = true;
            this.btnRegDELETE.Click += new System.EventHandler(this.btnRegDELETE_Click);
            // 
            // btnRegADD
            // 
            resources.ApplyResources(this.btnRegADD, "btnRegADD");
            this.btnRegADD.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRegADD.Depth = 0;
            this.btnRegADD.HighEmphasis = true;
            this.btnRegADD.Icon = null;
            this.btnRegADD.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRegADD.Name = "btnRegADD";
            this.btnRegADD.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRegADD.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRegADD.UseAccentColor = false;
            this.btnRegADD.UseVisualStyleBackColor = true;
            this.btnRegADD.Click += new System.EventHandler(this.btnRegADD_Click);
            // 
            // dgvReg
            // 
            this.dgvReg.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvReg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReg.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.dgvReg, "dgvReg");
            this.dgvReg.Name = "dgvReg";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReg.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvReg.RowTemplate.Height = 24;
            this.dgvReg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReg_CellContentClick);
            // 
            // tabPrint
            // 
            this.tabPrint.Controls.Add(this.btnWordCourse);
            this.tabPrint.Controls.Add(this.btnPDFCourse);
            this.tabPrint.Controls.Add(this.btnExcelCourse);
            this.tabPrint.Controls.Add(this.btnPrintCourse);
            this.tabPrint.Controls.Add(this.btnWordStu);
            this.tabPrint.Controls.Add(this.btnPDFStu);
            this.tabPrint.Controls.Add(this.btnExcelStu);
            this.tabPrint.Controls.Add(this.btnPrintStu);
            this.tabPrint.Controls.Add(this.lstCourses);
            this.tabPrint.Controls.Add(this.lstStu);
            resources.ApplyResources(this.tabPrint, "tabPrint");
            this.tabPrint.Name = "tabPrint";
            this.tabPrint.UseVisualStyleBackColor = true;
            // 
            // btnWordCourse
            // 
            resources.ApplyResources(this.btnWordCourse, "btnWordCourse");
            this.btnWordCourse.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnWordCourse.Depth = 0;
            this.btnWordCourse.HighEmphasis = true;
            this.btnWordCourse.Icon = null;
            this.btnWordCourse.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnWordCourse.Name = "btnWordCourse";
            this.btnWordCourse.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnWordCourse.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnWordCourse.UseAccentColor = false;
            this.btnWordCourse.UseVisualStyleBackColor = true;
            this.btnWordCourse.Click += new System.EventHandler(this.btnWordCourse_Click);
            // 
            // btnPDFCourse
            // 
            resources.ApplyResources(this.btnPDFCourse, "btnPDFCourse");
            this.btnPDFCourse.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPDFCourse.Depth = 0;
            this.btnPDFCourse.HighEmphasis = true;
            this.btnPDFCourse.Icon = null;
            this.btnPDFCourse.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPDFCourse.Name = "btnPDFCourse";
            this.btnPDFCourse.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPDFCourse.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPDFCourse.UseAccentColor = false;
            this.btnPDFCourse.UseVisualStyleBackColor = true;
            this.btnPDFCourse.Click += new System.EventHandler(this.btnPDFCourse_Click);
            // 
            // btnExcelCourse
            // 
            resources.ApplyResources(this.btnExcelCourse, "btnExcelCourse");
            this.btnExcelCourse.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExcelCourse.Depth = 0;
            this.btnExcelCourse.HighEmphasis = true;
            this.btnExcelCourse.Icon = null;
            this.btnExcelCourse.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExcelCourse.Name = "btnExcelCourse";
            this.btnExcelCourse.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExcelCourse.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExcelCourse.UseAccentColor = false;
            this.btnExcelCourse.UseVisualStyleBackColor = true;
            this.btnExcelCourse.Click += new System.EventHandler(this.btnExcelCourse_Click);
            // 
            // btnPrintCourse
            // 
            resources.ApplyResources(this.btnPrintCourse, "btnPrintCourse");
            this.btnPrintCourse.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPrintCourse.Depth = 0;
            this.btnPrintCourse.HighEmphasis = true;
            this.btnPrintCourse.Icon = null;
            this.btnPrintCourse.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPrintCourse.Name = "btnPrintCourse";
            this.btnPrintCourse.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPrintCourse.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPrintCourse.UseAccentColor = false;
            this.btnPrintCourse.UseVisualStyleBackColor = true;
            this.btnPrintCourse.Click += new System.EventHandler(this.btnPrintCourse_Click);
            // 
            // btnWordStu
            // 
            resources.ApplyResources(this.btnWordStu, "btnWordStu");
            this.btnWordStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnWordStu.Depth = 0;
            this.btnWordStu.HighEmphasis = true;
            this.btnWordStu.Icon = null;
            this.btnWordStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnWordStu.Name = "btnWordStu";
            this.btnWordStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnWordStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnWordStu.UseAccentColor = false;
            this.btnWordStu.UseVisualStyleBackColor = true;
            this.btnWordStu.Click += new System.EventHandler(this.btnWordStu_Click);
            // 
            // btnPDFStu
            // 
            resources.ApplyResources(this.btnPDFStu, "btnPDFStu");
            this.btnPDFStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPDFStu.Depth = 0;
            this.btnPDFStu.HighEmphasis = true;
            this.btnPDFStu.Icon = null;
            this.btnPDFStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPDFStu.Name = "btnPDFStu";
            this.btnPDFStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPDFStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPDFStu.UseAccentColor = false;
            this.btnPDFStu.UseVisualStyleBackColor = true;
            this.btnPDFStu.Click += new System.EventHandler(this.btnPDFStu_Click);
            // 
            // btnExcelStu
            // 
            resources.ApplyResources(this.btnExcelStu, "btnExcelStu");
            this.btnExcelStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExcelStu.Depth = 0;
            this.btnExcelStu.HighEmphasis = true;
            this.btnExcelStu.Icon = null;
            this.btnExcelStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExcelStu.Name = "btnExcelStu";
            this.btnExcelStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExcelStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExcelStu.UseAccentColor = false;
            this.btnExcelStu.UseVisualStyleBackColor = true;
            this.btnExcelStu.Click += new System.EventHandler(this.btnExcelStu_Click);
            // 
            // btnPrintStu
            // 
            resources.ApplyResources(this.btnPrintStu, "btnPrintStu");
            this.btnPrintStu.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPrintStu.Depth = 0;
            this.btnPrintStu.HighEmphasis = true;
            this.btnPrintStu.Icon = null;
            this.btnPrintStu.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPrintStu.Name = "btnPrintStu";
            this.btnPrintStu.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPrintStu.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPrintStu.UseAccentColor = false;
            this.btnPrintStu.UseVisualStyleBackColor = true;
            this.btnPrintStu.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lstCourses
            // 
            this.lstCourses.FormattingEnabled = true;
            resources.ApplyResources(this.lstCourses, "lstCourses");
            this.lstCourses.Name = "lstCourses";
            // 
            // lstStu
            // 
            this.lstStu.FormattingEnabled = true;
            resources.ApplyResources(this.lstStu, "lstStu");
            this.lstStu.Name = "lstStu";
            this.lstStu.SelectedIndexChanged += new System.EventHandler(this.lstStu_SelectedIndexChanged);
            // 
            // Settings
            // 
            this.Settings.Controls.Add(this.btnTurkish);
            this.Settings.Controls.Add(this.btnEnglish);
            resources.ApplyResources(this.Settings, "Settings");
            this.Settings.Name = "Settings";
            this.Settings.UseVisualStyleBackColor = true;
            // 
            // btnTurkish
            // 
            resources.ApplyResources(this.btnTurkish, "btnTurkish");
            this.btnTurkish.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTurkish.Depth = 0;
            this.btnTurkish.HighEmphasis = true;
            this.btnTurkish.Icon = null;
            this.btnTurkish.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnTurkish.Name = "btnTurkish";
            this.btnTurkish.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnTurkish.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnTurkish.UseAccentColor = false;
            this.btnTurkish.UseVisualStyleBackColor = true;
            this.btnTurkish.Click += new System.EventHandler(this.btnTurkish_Click);
            // 
            // btnEnglish
            // 
            resources.ApplyResources(this.btnEnglish, "btnEnglish");
            this.btnEnglish.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEnglish.Depth = 0;
            this.btnEnglish.HighEmphasis = true;
            this.btnEnglish.Icon = null;
            this.btnEnglish.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEnglish.Name = "btnEnglish";
            this.btnEnglish.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEnglish.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEnglish.UseAccentColor = false;
            this.btnEnglish.UseVisualStyleBackColor = true;
            this.btnEnglish.Click += new System.EventHandler(this.btnEnglish_Click);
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
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // docStu
            // 
            this.docStu.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.docStu_PrintPage);
            // 
            // docCourse
            // 
            this.docCourse.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.docCourse_PrintPage);
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.materialTabControl1);
            this.DrawerIsOpen = true;
            this.DrawerShowIconsWhenHidden = true;
            this.DrawerTabControl = this.materialTabControl1;
            this.Name = "Form1";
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
            this.tabPrint.ResumeLayout(false);
            this.Settings.ResumeLayout(false);
            this.Settings.PerformLayout();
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
        private MaterialSkin.Controls.MaterialButton btnRegUPDATE;
        private MaterialSkin.Controls.MaterialButton btnRegDELETE;
        private MaterialSkin.Controls.MaterialButton btnRegADD;
        private System.Windows.Forms.DataGridView dgvReg;
        private MaterialSkin.Controls.MaterialComboBox cmbCourse;
        private MaterialSkin.Controls.MaterialComboBox cmbStu;
        private System.Windows.Forms.DateTimePicker dtpRegDate;
        private MaterialSkin.Controls.MaterialButton btnTurkish;
        private MaterialSkin.Controls.MaterialButton btnEnglish;
        private System.Windows.Forms.TabPage tabPrint;
        private System.Windows.Forms.ListBox lstStu;
        private System.Windows.Forms.ListBox lstCourses;
        private MaterialSkin.Controls.MaterialButton btnPrintStu;
        private MaterialSkin.Controls.MaterialButton btnWordStu;
        private MaterialSkin.Controls.MaterialButton btnPDFStu;
        private MaterialSkin.Controls.MaterialButton btnExcelStu;
        private MaterialSkin.Controls.MaterialButton btnWordCourse;
        private MaterialSkin.Controls.MaterialButton btnPDFCourse;
        private MaterialSkin.Controls.MaterialButton btnExcelCourse;
        private MaterialSkin.Controls.MaterialButton btnPrintCourse;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Drawing.Printing.PrintDocument docStu;
        private System.Drawing.Printing.PrintDocument docCourse;
    }
}

