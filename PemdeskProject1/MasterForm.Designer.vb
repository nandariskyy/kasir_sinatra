<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MasterForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MasterForm))
        Me.MySqlCommand1 = New MySql.Data.MySqlClient.MySqlCommand()
        Me.MySqlConnection1 = New MySql.Data.MySqlClient.MySqlConnection()
        Me.MySqlDataAdapter1 = New MySql.Data.MySqlClient.MySqlDataAdapter()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btnLO1 = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.DataGridViewPegawai = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnHapusPegawai = New System.Windows.Forms.Button()
        Me.GroupBoxPegawai2 = New System.Windows.Forms.GroupBox()
        Me.cmbRole = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.mtbTelp = New System.Windows.Forms.MaskedTextBox()
        Me.rbperempuan = New System.Windows.Forms.RadioButton()
        Me.rbLaki = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBoxPegawai1 = New System.Windows.Forms.GroupBox()
        Me.password = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.alamat = New System.Windows.Forms.TextBox()
        Me.nmpegawai = New System.Windows.Forms.TextBox()
        Me.kdpegawai = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnUbahPegawai = New System.Windows.Forms.Button()
        Me.btnSimpanPegawai = New System.Windows.Forms.Button()
        Me.btnBaruPegawai = New System.Windows.Forms.Button()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btnLO2 = New System.Windows.Forms.Button()
        Me.DataGridViewMenu = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.HJ = New System.Windows.Forms.NumericUpDown()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Stk = New System.Windows.Forms.NumericUpDown()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.nmMenu = New System.Windows.Forms.TextBox()
        Me.kdMenu = New System.Windows.Forms.TextBox()
        Me.btnHapusMenu = New System.Windows.Forms.Button()
        Me.btnUbahMenu = New System.Windows.Forms.Button()
        Me.btnSimpanMenu = New System.Windows.Forms.Button()
        Me.btnBaruMenu = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.btnLO3 = New System.Windows.Forms.Button()
        Me.DataGridViewKategori = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnHapusKategori = New System.Windows.Forms.Button()
        Me.btnUbahKategori = New System.Windows.Forms.Button()
        Me.btnSimpanKategori = New System.Windows.Forms.Button()
        Me.btnBaruKategori = New System.Windows.Forms.Button()
        Me.nmKategori = New System.Windows.Forms.TextBox()
        Me.kdKategori = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBoxMenu = New System.Windows.Forms.GroupBox()
        Me.GroupBoxKategori = New System.Windows.Forms.GroupBox()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.DataGridViewPegawai, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxPegawai2.SuspendLayout()
        Me.GroupBoxPegawai1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        CType(Me.DataGridViewMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HJ, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Stk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        CType(Me.DataGridViewKategori, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxMenu.SuspendLayout()
        Me.GroupBoxKategori.SuspendLayout()
        Me.SuspendLayout()
        '
        'MySqlCommand1
        '
        Me.MySqlCommand1.CacheAge = 0
        Me.MySqlCommand1.Connection = Nothing
        Me.MySqlCommand1.EnableCaching = False
        Me.MySqlCommand1.Transaction = Nothing
        '
        'MySqlDataAdapter1
        '
        Me.MySqlDataAdapter1.DeleteCommand = Nothing
        Me.MySqlDataAdapter1.InsertCommand = Nothing
        Me.MySqlDataAdapter1.SelectCommand = Nothing
        Me.MySqlDataAdapter1.UpdateCommand = Nothing
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Location = New System.Drawing.Point(-4, -2)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1001, 551)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.btnLO1)
        Me.TabPage1.Controls.Add(Me.DataGridViewPegawai)
        Me.TabPage1.Controls.Add(Me.btnHapusPegawai)
        Me.TabPage1.Controls.Add(Me.GroupBoxPegawai2)
        Me.TabPage1.Controls.Add(Me.GroupBoxPegawai1)
        Me.TabPage1.Controls.Add(Me.btnUbahPegawai)
        Me.TabPage1.Controls.Add(Me.btnSimpanPegawai)
        Me.TabPage1.Controls.Add(Me.btnBaruPegawai)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.TabPage1.Size = New System.Drawing.Size(993, 522)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Pegawai"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'btnLO1
        '
        Me.ErrorProvider1.SetIconAlignment(Me.btnLO1, System.Windows.Forms.ErrorIconAlignment.TopRight)
        Me.btnLO1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLO1.ImageIndex = 0
        Me.btnLO1.ImageList = Me.ImageList1
        Me.btnLO1.Location = New System.Drawing.Point(857, 25)
        Me.btnLO1.Name = "btnLO1"
        Me.btnLO1.Padding = New System.Windows.Forms.Padding(15, 20, 5, 25)
        Me.btnLO1.Size = New System.Drawing.Size(110, 97)
        Me.btnLO1.TabIndex = 26
        Me.btnLO1.Text = "LogOut"
        Me.btnLO1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnLO1.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "computer-icons-login-icon-design-logout-1017b934a63e15aca8f03342bd091d0d.png")
        '
        'DataGridViewPegawai
        '
        Me.DataGridViewPegawai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPegawai.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column4, Me.Column3, Me.Column5, Me.Column6, Me.Column7})
        Me.DataGridViewPegawai.Location = New System.Drawing.Point(13, 191)
        Me.DataGridViewPegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.DataGridViewPegawai.Name = "DataGridViewPegawai"
        Me.DataGridViewPegawai.RowHeadersWidth = 51
        Me.DataGridViewPegawai.RowTemplate.Height = 24
        Me.DataGridViewPegawai.Size = New System.Drawing.Size(965, 315)
        Me.DataGridViewPegawai.TabIndex = 25
        '
        'Column1
        '
        Me.Column1.HeaderText = "Kode Pegawai"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 110
        '
        'Column2
        '
        Me.Column2.HeaderText = "Nama Pegawai"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 160
        '
        'Column4
        '
        Me.Column4.HeaderText = "Role"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 110
        '
        'Column3
        '
        Me.Column3.HeaderText = "Alamat"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 150
        '
        'Column5
        '
        Me.Column5.HeaderText = "Kelamin"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 130
        '
        'Column6
        '
        Me.Column6.HeaderText = "Telepon"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 145
        '
        'Column7
        '
        Me.Column7.HeaderText = "Password"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.Width = 110
        '
        'btnHapusPegawai
        '
        Me.btnHapusPegawai.Location = New System.Drawing.Point(756, 143)
        Me.btnHapusPegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnHapusPegawai.Name = "btnHapusPegawai"
        Me.btnHapusPegawai.Size = New System.Drawing.Size(86, 38)
        Me.btnHapusPegawai.TabIndex = 24
        Me.btnHapusPegawai.Text = "Hapus"
        Me.btnHapusPegawai.UseVisualStyleBackColor = True
        '
        'GroupBoxPegawai2
        '
        Me.GroupBoxPegawai2.Controls.Add(Me.cmbRole)
        Me.GroupBoxPegawai2.Controls.Add(Me.Label8)
        Me.GroupBoxPegawai2.Controls.Add(Me.mtbTelp)
        Me.GroupBoxPegawai2.Controls.Add(Me.rbperempuan)
        Me.GroupBoxPegawai2.Controls.Add(Me.rbLaki)
        Me.GroupBoxPegawai2.Controls.Add(Me.Label5)
        Me.GroupBoxPegawai2.Controls.Add(Me.Label4)
        Me.GroupBoxPegawai2.Location = New System.Drawing.Point(471, 5)
        Me.GroupBoxPegawai2.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.GroupBoxPegawai2.Name = "GroupBoxPegawai2"
        Me.GroupBoxPegawai2.Padding = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.GroupBoxPegawai2.Size = New System.Drawing.Size(371, 134)
        Me.GroupBoxPegawai2.TabIndex = 23
        Me.GroupBoxPegawai2.TabStop = False
        '
        'cmbRole
        '
        Me.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRole.FormattingEnabled = True
        Me.cmbRole.Items.AddRange(New Object() {"Admin", "Kasir"})
        Me.cmbRole.Location = New System.Drawing.Point(91, 20)
        Me.cmbRole.Margin = New System.Windows.Forms.Padding(5)
        Me.cmbRole.Name = "cmbRole"
        Me.cmbRole.Size = New System.Drawing.Size(271, 24)
        Me.cmbRole.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(21, 22)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(37, 17)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Role"
        '
        'mtbTelp
        '
        Me.mtbTelp.Location = New System.Drawing.Point(91, 100)
        Me.mtbTelp.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.mtbTelp.Mask = "9999-0000-00000"
        Me.mtbTelp.Name = "mtbTelp"
        Me.mtbTelp.Size = New System.Drawing.Size(154, 23)
        Me.mtbTelp.TabIndex = 10
        '
        'rbperempuan
        '
        Me.rbperempuan.AutoSize = True
        Me.rbperempuan.Location = New System.Drawing.Point(201, 59)
        Me.rbperempuan.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.rbperempuan.Name = "rbperempuan"
        Me.rbperempuan.Size = New System.Drawing.Size(99, 21)
        Me.rbperempuan.TabIndex = 9
        Me.rbperempuan.TabStop = True
        Me.rbperempuan.Text = "Perempuan"
        Me.rbperempuan.UseVisualStyleBackColor = True
        '
        'rbLaki
        '
        Me.rbLaki.AutoSize = True
        Me.rbLaki.Location = New System.Drawing.Point(91, 59)
        Me.rbLaki.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.rbLaki.Name = "rbLaki"
        Me.rbLaki.Size = New System.Drawing.Size(82, 21)
        Me.rbLaki.TabIndex = 8
        Me.rbLaki.TabStop = True
        Me.rbLaki.Text = "Laki Laki"
        Me.rbLaki.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(21, 102)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(36, 17)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Telp"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(21, 59)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 17)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Kelamin"
        '
        'GroupBoxPegawai1
        '
        Me.GroupBoxPegawai1.Controls.Add(Me.password)
        Me.GroupBoxPegawai1.Controls.Add(Me.Label6)
        Me.GroupBoxPegawai1.Controls.Add(Me.alamat)
        Me.GroupBoxPegawai1.Controls.Add(Me.nmpegawai)
        Me.GroupBoxPegawai1.Controls.Add(Me.kdpegawai)
        Me.GroupBoxPegawai1.Controls.Add(Me.Label3)
        Me.GroupBoxPegawai1.Controls.Add(Me.Label2)
        Me.GroupBoxPegawai1.Controls.Add(Me.Label1)
        Me.GroupBoxPegawai1.Location = New System.Drawing.Point(29, -8)
        Me.GroupBoxPegawai1.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.GroupBoxPegawai1.Name = "GroupBoxPegawai1"
        Me.GroupBoxPegawai1.Padding = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.GroupBoxPegawai1.Size = New System.Drawing.Size(434, 192)
        Me.GroupBoxPegawai1.TabIndex = 22
        Me.GroupBoxPegawai1.TabStop = False
        '
        'password
        '
        Me.password.Location = New System.Drawing.Point(112, 157)
        Me.password.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.password.Name = "password"
        Me.password.Size = New System.Drawing.Size(303, 23)
        Me.password.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(1, 160)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 17)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Password"
        '
        'alamat
        '
        Me.alamat.Location = New System.Drawing.Point(112, 107)
        Me.alamat.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.alamat.Name = "alamat"
        Me.alamat.Size = New System.Drawing.Size(303, 23)
        Me.alamat.TabIndex = 7
        '
        'nmpegawai
        '
        Me.nmpegawai.Location = New System.Drawing.Point(112, 57)
        Me.nmpegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.nmpegawai.Name = "nmpegawai"
        Me.nmpegawai.Size = New System.Drawing.Size(303, 23)
        Me.nmpegawai.TabIndex = 6
        '
        'kdpegawai
        '
        Me.kdpegawai.Location = New System.Drawing.Point(112, 13)
        Me.kdpegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.kdpegawai.Name = "kdpegawai"
        Me.kdpegawai.Size = New System.Drawing.Size(303, 23)
        Me.kdpegawai.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(1, 109)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 17)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Alamat"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1, 62)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(102, 17)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Nama Pegawai"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(1, 15)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Kode Pegawai"
        '
        'btnUbahPegawai
        '
        Me.btnUbahPegawai.Location = New System.Drawing.Point(661, 143)
        Me.btnUbahPegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnUbahPegawai.Name = "btnUbahPegawai"
        Me.btnUbahPegawai.Size = New System.Drawing.Size(86, 38)
        Me.btnUbahPegawai.TabIndex = 20
        Me.btnUbahPegawai.Text = "Ubah"
        Me.btnUbahPegawai.UseVisualStyleBackColor = True
        '
        'btnSimpanPegawai
        '
        Me.btnSimpanPegawai.Location = New System.Drawing.Point(566, 143)
        Me.btnSimpanPegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnSimpanPegawai.Name = "btnSimpanPegawai"
        Me.btnSimpanPegawai.Size = New System.Drawing.Size(86, 38)
        Me.btnSimpanPegawai.TabIndex = 19
        Me.btnSimpanPegawai.Text = "Simpan"
        Me.btnSimpanPegawai.UseVisualStyleBackColor = True
        '
        'btnBaruPegawai
        '
        Me.btnBaruPegawai.Location = New System.Drawing.Point(471, 143)
        Me.btnBaruPegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnBaruPegawai.Name = "btnBaruPegawai"
        Me.btnBaruPegawai.Size = New System.Drawing.Size(86, 38)
        Me.btnBaruPegawai.TabIndex = 18
        Me.btnBaruPegawai.Text = "Baru"
        Me.btnBaruPegawai.UseVisualStyleBackColor = True
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.GroupBoxMenu)
        Me.TabPage2.Controls.Add(Me.btnLO2)
        Me.TabPage2.Controls.Add(Me.DataGridViewMenu)
        Me.TabPage2.Controls.Add(Me.btnHapusMenu)
        Me.TabPage2.Controls.Add(Me.btnUbahMenu)
        Me.TabPage2.Controls.Add(Me.btnSimpanMenu)
        Me.TabPage2.Controls.Add(Me.btnBaruMenu)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.TabPage2.Size = New System.Drawing.Size(993, 522)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Menu"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'btnLO2
        '
        Me.btnLO2.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLO2.ImageIndex = 0
        Me.btnLO2.ImageList = Me.ImageList1
        Me.btnLO2.Location = New System.Drawing.Point(823, 40)
        Me.btnLO2.Name = "btnLO2"
        Me.btnLO2.Padding = New System.Windows.Forms.Padding(10, 15, 0, 20)
        Me.btnLO2.Size = New System.Drawing.Size(114, 86)
        Me.btnLO2.TabIndex = 31
        Me.btnLO2.Text = "LogOut"
        Me.btnLO2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnLO2.UseVisualStyleBackColor = True
        '
        'DataGridViewMenu
        '
        Me.DataGridViewMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewMenu.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn3})
        Me.DataGridViewMenu.Location = New System.Drawing.Point(13, 219)
        Me.DataGridViewMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.DataGridViewMenu.Name = "DataGridViewMenu"
        Me.DataGridViewMenu.RowHeadersWidth = 51
        Me.DataGridViewMenu.RowTemplate.Height = 24
        Me.DataGridViewMenu.Size = New System.Drawing.Size(960, 288)
        Me.DataGridViewMenu.TabIndex = 30
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "Kode Menu"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Width = 125
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "Nama Menu"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 490
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "Harga Jual"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 180
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "Stok"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 125
        '
        'HJ
        '
        Me.HJ.Location = New System.Drawing.Point(236, 80)
        Me.HJ.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.HJ.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.HJ.Name = "HJ"
        Me.HJ.Size = New System.Drawing.Size(489, 23)
        Me.HJ.TabIndex = 29
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(16, 124)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(36, 17)
        Me.Label7.TabIndex = 28
        Me.Label7.Text = "Stok"
        '
        'Stk
        '
        Me.Stk.Location = New System.Drawing.Point(236, 118)
        Me.Stk.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Stk.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.Stk.Name = "Stk"
        Me.Stk.Size = New System.Drawing.Size(489, 23)
        Me.Stk.TabIndex = 27
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(16, 86)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(77, 17)
        Me.Label9.TabIndex = 26
        Me.Label9.Text = "Harga Jual"
        '
        'nmMenu
        '
        Me.nmMenu.Location = New System.Drawing.Point(234, 44)
        Me.nmMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.nmMenu.Name = "nmMenu"
        Me.nmMenu.Size = New System.Drawing.Size(490, 23)
        Me.nmMenu.TabIndex = 24
        '
        'kdMenu
        '
        Me.kdMenu.Location = New System.Drawing.Point(234, 7)
        Me.kdMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.kdMenu.Name = "kdMenu"
        Me.kdMenu.Size = New System.Drawing.Size(490, 23)
        Me.kdMenu.TabIndex = 23
        '
        'btnHapusMenu
        '
        Me.btnHapusMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnHapusMenu.Location = New System.Drawing.Point(454, 172)
        Me.btnHapusMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnHapusMenu.Name = "btnHapusMenu"
        Me.btnHapusMenu.Size = New System.Drawing.Size(111, 40)
        Me.btnHapusMenu.TabIndex = 22
        Me.btnHapusMenu.Text = "Hapus"
        Me.btnHapusMenu.UseVisualStyleBackColor = False
        '
        'btnUbahMenu
        '
        Me.btnUbahMenu.Location = New System.Drawing.Point(309, 172)
        Me.btnUbahMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnUbahMenu.Name = "btnUbahMenu"
        Me.btnUbahMenu.Size = New System.Drawing.Size(111, 40)
        Me.btnUbahMenu.TabIndex = 21
        Me.btnUbahMenu.Text = "Ubah"
        Me.btnUbahMenu.UseVisualStyleBackColor = True
        '
        'btnSimpanMenu
        '
        Me.btnSimpanMenu.Location = New System.Drawing.Point(165, 172)
        Me.btnSimpanMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnSimpanMenu.Name = "btnSimpanMenu"
        Me.btnSimpanMenu.Size = New System.Drawing.Size(111, 40)
        Me.btnSimpanMenu.TabIndex = 20
        Me.btnSimpanMenu.Text = "Simpan"
        Me.btnSimpanMenu.UseVisualStyleBackColor = True
        '
        'btnBaruMenu
        '
        Me.btnBaruMenu.Location = New System.Drawing.Point(24, 172)
        Me.btnBaruMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnBaruMenu.Name = "btnBaruMenu"
        Me.btnBaruMenu.Size = New System.Drawing.Size(111, 40)
        Me.btnBaruMenu.TabIndex = 19
        Me.btnBaruMenu.Text = "Baru"
        Me.btnBaruMenu.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(16, 101)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(0, 17)
        Me.Label10.TabIndex = 18
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(16, 47)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(84, 17)
        Me.Label11.TabIndex = 17
        Me.Label11.Text = "Nama Menu"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(16, 11)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(80, 17)
        Me.Label12.TabIndex = 16
        Me.Label12.Text = "Kode Menu"
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.GroupBoxKategori)
        Me.TabPage3.Controls.Add(Me.btnLO3)
        Me.TabPage3.Controls.Add(Me.DataGridViewKategori)
        Me.TabPage3.Controls.Add(Me.btnHapusKategori)
        Me.TabPage3.Controls.Add(Me.btnUbahKategori)
        Me.TabPage3.Controls.Add(Me.btnSimpanKategori)
        Me.TabPage3.Controls.Add(Me.btnBaruKategori)
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(993, 522)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Kategori"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'btnLO3
        '
        Me.ErrorProvider1.SetIconAlignment(Me.btnLO3, System.Windows.Forms.ErrorIconAlignment.TopRight)
        Me.btnLO3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLO3.ImageIndex = 0
        Me.btnLO3.ImageList = Me.ImageList1
        Me.btnLO3.Location = New System.Drawing.Point(841, 42)
        Me.btnLO3.Name = "btnLO3"
        Me.btnLO3.Padding = New System.Windows.Forms.Padding(10, 15, 0, 0)
        Me.btnLO3.Size = New System.Drawing.Size(110, 78)
        Me.btnLO3.TabIndex = 34
        Me.btnLO3.Text = "LogOut"
        Me.btnLO3.UseVisualStyleBackColor = True
        '
        'DataGridViewKategori
        '
        Me.DataGridViewKategori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewKategori.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6})
        Me.DataGridViewKategori.Location = New System.Drawing.Point(14, 171)
        Me.DataGridViewKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.DataGridViewKategori.Name = "DataGridViewKategori"
        Me.DataGridViewKategori.RowHeadersWidth = 51
        Me.DataGridViewKategori.RowTemplate.Height = 24
        Me.DataGridViewKategori.Size = New System.Drawing.Size(962, 321)
        Me.DataGridViewKategori.TabIndex = 33
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.HeaderText = "Kode Kategori"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 125
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.HeaderText = "Nama Kategori"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 6
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 800
        '
        'btnHapusKategori
        '
        Me.btnHapusKategori.BackColor = System.Drawing.SystemColors.Control
        Me.btnHapusKategori.Location = New System.Drawing.Point(481, 112)
        Me.btnHapusKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnHapusKategori.Name = "btnHapusKategori"
        Me.btnHapusKategori.Size = New System.Drawing.Size(101, 40)
        Me.btnHapusKategori.TabIndex = 32
        Me.btnHapusKategori.Text = "Hapus"
        Me.btnHapusKategori.UseVisualStyleBackColor = False
        '
        'btnUbahKategori
        '
        Me.btnUbahKategori.Location = New System.Drawing.Point(336, 112)
        Me.btnUbahKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnUbahKategori.Name = "btnUbahKategori"
        Me.btnUbahKategori.Size = New System.Drawing.Size(101, 40)
        Me.btnUbahKategori.TabIndex = 31
        Me.btnUbahKategori.Text = "Ubah"
        Me.btnUbahKategori.UseVisualStyleBackColor = True
        '
        'btnSimpanKategori
        '
        Me.btnSimpanKategori.Location = New System.Drawing.Point(194, 112)
        Me.btnSimpanKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnSimpanKategori.Name = "btnSimpanKategori"
        Me.btnSimpanKategori.Size = New System.Drawing.Size(101, 40)
        Me.btnSimpanKategori.TabIndex = 30
        Me.btnSimpanKategori.Text = "Simpan"
        Me.btnSimpanKategori.UseVisualStyleBackColor = True
        '
        'btnBaruKategori
        '
        Me.btnBaruKategori.Location = New System.Drawing.Point(51, 112)
        Me.btnBaruKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnBaruKategori.Name = "btnBaruKategori"
        Me.btnBaruKategori.Size = New System.Drawing.Size(101, 40)
        Me.btnBaruKategori.TabIndex = 29
        Me.btnBaruKategori.Text = "Baru"
        Me.btnBaruKategori.UseVisualStyleBackColor = True
        '
        'nmKategori
        '
        Me.nmKategori.Location = New System.Drawing.Point(180, 46)
        Me.nmKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.nmKategori.Name = "nmKategori"
        Me.nmKategori.Size = New System.Drawing.Size(593, 23)
        Me.nmKategori.TabIndex = 28
        '
        'kdKategori
        '
        Me.kdKategori.Location = New System.Drawing.Point(180, 8)
        Me.kdKategori.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.kdKategori.Name = "kdKategori"
        Me.kdKategori.Size = New System.Drawing.Size(593, 23)
        Me.kdKategori.TabIndex = 27
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(0, 48)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(102, 17)
        Me.Label13.TabIndex = 26
        Me.Label13.Text = "Nama Kategori"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(0, 10)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(98, 17)
        Me.Label14.TabIndex = 25
        Me.Label14.Text = "Kode Kategori"
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'GroupBoxMenu
        '
        Me.GroupBoxMenu.Controls.Add(Me.HJ)
        Me.GroupBoxMenu.Controls.Add(Me.Label7)
        Me.GroupBoxMenu.Controls.Add(Me.Stk)
        Me.GroupBoxMenu.Controls.Add(Me.Label9)
        Me.GroupBoxMenu.Controls.Add(Me.nmMenu)
        Me.GroupBoxMenu.Controls.Add(Me.kdMenu)
        Me.GroupBoxMenu.Controls.Add(Me.Label10)
        Me.GroupBoxMenu.Controls.Add(Me.Label11)
        Me.GroupBoxMenu.Controls.Add(Me.Label12)
        Me.GroupBoxMenu.Location = New System.Drawing.Point(0, 8)
        Me.GroupBoxMenu.Name = "GroupBoxMenu"
        Me.GroupBoxMenu.Size = New System.Drawing.Size(728, 154)
        Me.GroupBoxMenu.TabIndex = 32
        Me.GroupBoxMenu.TabStop = False
        '
        'GroupBoxKategori
        '
        Me.GroupBoxKategori.Controls.Add(Me.nmKategori)
        Me.GroupBoxKategori.Controls.Add(Me.kdKategori)
        Me.GroupBoxKategori.Controls.Add(Me.Label13)
        Me.GroupBoxKategori.Controls.Add(Me.Label14)
        Me.GroupBoxKategori.Location = New System.Drawing.Point(14, 12)
        Me.GroupBoxKategori.Name = "GroupBoxKategori"
        Me.GroupBoxKategori.Size = New System.Drawing.Size(776, 87)
        Me.GroupBoxKategori.TabIndex = 35
        Me.GroupBoxKategori.TabStop = False
        '
        'MasterForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1005, 562)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Name = "MasterForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Master Form"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.DataGridViewPegawai, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxPegawai2.ResumeLayout(False)
        Me.GroupBoxPegawai2.PerformLayout()
        Me.GroupBoxPegawai1.ResumeLayout(False)
        Me.GroupBoxPegawai1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        CType(Me.DataGridViewMenu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HJ, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Stk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        CType(Me.DataGridViewKategori, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxMenu.ResumeLayout(False)
        Me.GroupBoxMenu.PerformLayout()
        Me.GroupBoxKategori.ResumeLayout(False)
        Me.GroupBoxKategori.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
    Friend WithEvents MySqlConnection1 As MySql.Data.MySqlClient.MySqlConnection
    Friend WithEvents MySqlDataAdapter1 As MySql.Data.MySqlClient.MySqlDataAdapter
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents btnHapusPegawai As Button
    Friend WithEvents GroupBoxPegawai2 As GroupBox
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents mtbTelp As MaskedTextBox
    Friend WithEvents rbperempuan As RadioButton
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBoxPegawai1 As GroupBox
    Friend WithEvents password As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents alamat As TextBox
    Friend WithEvents nmpegawai As TextBox
    Friend WithEvents kdpegawai As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnUbahPegawai As Button
    Friend WithEvents btnSimpanPegawai As Button
    Friend WithEvents btnBaruPegawai As Button
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents HJ As NumericUpDown
    Friend WithEvents Label7 As Label
    Friend WithEvents Stk As NumericUpDown
    Friend WithEvents Label9 As Label
    Friend WithEvents nmMenu As TextBox
    Friend WithEvents kdMenu As TextBox
    Friend WithEvents btnHapusMenu As Button
    Friend WithEvents btnUbahMenu As Button
    Friend WithEvents btnSimpanMenu As Button
    Friend WithEvents btnBaruMenu As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents nmKategori As TextBox
    Friend WithEvents kdKategori As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents btnHapusKategori As Button
    Friend WithEvents btnUbahKategori As Button
    Friend WithEvents btnSimpanKategori As Button
    Friend WithEvents btnBaruKategori As Button
    Friend WithEvents DataGridViewMenu As DataGridView
    Friend WithEvents DataGridViewKategori As DataGridView
    Friend WithEvents DataGridViewPegawai As DataGridView
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents btnLO1 As Button
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents btnLO2 As Button
    Friend WithEvents btnLO3 As Button
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents GroupBoxMenu As GroupBox
    Friend WithEvents GroupBoxKategori As GroupBox
End Class
