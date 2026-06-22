<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTransaksi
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormTransaksi))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.namaPegawai = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.jumlah = New System.Windows.Forms.NumericUpDown()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnBaruTransaksi = New System.Windows.Forms.Button()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.kodePegawai = New System.Windows.Forms.TextBox()
        Me.kdtrans = New System.Windows.Forms.TextBox()
        Me.tgltrans = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBoxFill = New System.Windows.Forms.GroupBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.btnKurangi = New System.Windows.Forms.Button()
        Me.kodemenu = New System.Windows.Forms.TextBox()
        Me.namamenu = New System.Windows.Forms.TextBox()
        Me.harga = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnCariMenu = New System.Windows.Forms.Button()
        Me.ImageList2 = New System.Windows.Forms.ImageList(Me.components)
        Me.btnSimpanTransaksi = New System.Windows.Forms.Button()
        Me.btnCetakTransaksi = New System.Windows.Forms.Button()
        Me.Gtot = New System.Windows.Forms.TextBox()
        Me.Byr = New System.Windows.Forms.TextBox()
        Me.Sosok = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.btnCariTransaksi = New System.Windows.Forms.Button()
        Me.btnLO = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.btnLP = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label14 = New System.Windows.Forms.Label()
        CType(Me.jumlah, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxFill.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(379, 23)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Kode Transaksi"
        '
        'namaPegawai
        '
        Me.namaPegawai.Location = New System.Drawing.Point(110, 57)
        Me.namaPegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.namaPegawai.Name = "namaPegawai"
        Me.namaPegawai.ReadOnly = True
        Me.namaPegawai.Size = New System.Drawing.Size(252, 23)
        Me.namaPegawai.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 60)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(102, 17)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Nama Pegawai"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(379, 63)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(119, 17)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Tanggal Transaki"
        '
        'btnTambah
        '
        Me.btnTambah.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTambah.Location = New System.Drawing.Point(842, 25)
        Me.btnTambah.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(50, 35)
        Me.btnTambah.TabIndex = 10
        Me.btnTambah.Text = "+"
        Me.btnTambah.UseVisualStyleBackColor = True
        '
        'jumlah
        '
        Me.jumlah.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.jumlah.Location = New System.Drawing.Point(729, 31)
        Me.jumlah.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.jumlah.Name = "jumlah"
        Me.jumlah.Size = New System.Drawing.Size(105, 24)
        Me.jumlah.TabIndex = 12
        Me.jumlah.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(587, 534)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(95, 17)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Grand Total"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(587, 569)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(50, 17)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Bayar"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(587, 606)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(83, 17)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Kembalian"
        '
        'btnBaruTransaksi
        '
        Me.btnBaruTransaksi.Location = New System.Drawing.Point(18, 585)
        Me.btnBaruTransaksi.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnBaruTransaksi.Name = "btnBaruTransaksi"
        Me.btnBaruTransaksi.Size = New System.Drawing.Size(93, 39)
        Me.btnBaruTransaksi.TabIndex = 25
        Me.btnBaruTransaksi.Text = "Baru"
        Me.btnBaruTransaksi.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(418, 538)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(89, 16)
        Me.Label11.TabIndex = 27
        Me.Label11.Text = "Jumlah Item"
        '
        'kodePegawai
        '
        Me.kodePegawai.Location = New System.Drawing.Point(110, 17)
        Me.kodePegawai.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.kodePegawai.Name = "kodePegawai"
        Me.kodePegawai.ReadOnly = True
        Me.kodePegawai.Size = New System.Drawing.Size(252, 23)
        Me.kodePegawai.TabIndex = 28
        '
        'kdtrans
        '
        Me.kdtrans.Location = New System.Drawing.Point(538, 17)
        Me.kdtrans.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.kdtrans.Name = "kdtrans"
        Me.kdtrans.ReadOnly = True
        Me.kdtrans.Size = New System.Drawing.Size(252, 23)
        Me.kdtrans.TabIndex = 33
        '
        'tgltrans
        '
        Me.tgltrans.Location = New System.Drawing.Point(538, 60)
        Me.tgltrans.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.tgltrans.Name = "tgltrans"
        Me.tgltrans.Size = New System.Drawing.Size(252, 23)
        Me.tgltrans.TabIndex = 34
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.DataGridView1.Location = New System.Drawing.Point(5, 71)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.ShowCellErrors = False
        Me.DataGridView1.Size = New System.Drawing.Size(956, 252)
        Me.DataGridView1.TabIndex = 35
        '
        'Column1
        '
        Me.Column1.HeaderText = "Kode"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 120
        '
        'Column2
        '
        Me.Column2.HeaderText = "Menu"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 400
        '
        'Column3
        '
        Me.Column3.HeaderText = "Harga"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 150
        '
        'Column4
        '
        Me.Column4.HeaderText = "Jumlah"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 80
        '
        'Column5
        '
        Me.Column5.HeaderText = "Total"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 160
        '
        'GroupBoxFill
        '
        Me.GroupBoxFill.Controls.Add(Me.Label13)
        Me.GroupBoxFill.Controls.Add(Me.tgltrans)
        Me.GroupBoxFill.Controls.Add(Me.kdtrans)
        Me.GroupBoxFill.Controls.Add(Me.kodePegawai)
        Me.GroupBoxFill.Controls.Add(Me.Label4)
        Me.GroupBoxFill.Controls.Add(Me.namaPegawai)
        Me.GroupBoxFill.Controls.Add(Me.Label3)
        Me.GroupBoxFill.Controls.Add(Me.Label1)
        Me.GroupBoxFill.Location = New System.Drawing.Point(9, 68)
        Me.GroupBoxFill.Name = "GroupBoxFill"
        Me.GroupBoxFill.Size = New System.Drawing.Size(812, 91)
        Me.GroupBoxFill.TabIndex = 36
        Me.GroupBoxFill.TabStop = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(4, 17)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(98, 17)
        Me.Label13.TabIndex = 35
        Me.Label13.Text = "Kode Pegawai"
        '
        'btnKurangi
        '
        Me.btnKurangi.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKurangi.Location = New System.Drawing.Point(901, 25)
        Me.btnKurangi.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnKurangi.Name = "btnKurangi"
        Me.btnKurangi.Size = New System.Drawing.Size(50, 35)
        Me.btnKurangi.TabIndex = 38
        Me.btnKurangi.Text = "-"
        Me.btnKurangi.UseVisualStyleBackColor = True
        '
        'kodemenu
        '
        Me.kodemenu.Location = New System.Drawing.Point(68, 31)
        Me.kodemenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.kodemenu.Name = "kodemenu"
        Me.kodemenu.Size = New System.Drawing.Size(115, 23)
        Me.kodemenu.TabIndex = 35
        '
        'namamenu
        '
        Me.namamenu.Location = New System.Drawing.Point(188, 31)
        Me.namamenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.namamenu.Name = "namamenu"
        Me.namamenu.Size = New System.Drawing.Size(381, 23)
        Me.namamenu.TabIndex = 39
        '
        'harga
        '
        Me.harga.Location = New System.Drawing.Point(574, 31)
        Me.harga.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.harga.Name = "harga"
        Me.harga.Size = New System.Drawing.Size(147, 23)
        Me.harga.TabIndex = 41
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(5, 330)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(394, 15)
        Me.Label2.TabIndex = 35
        Me.Label2.Text = "Double Klik Pada List untuk Pilih Data dan Ubah/hapus Data"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.harga)
        Me.GroupBox2.Controls.Add(Me.namamenu)
        Me.GroupBox2.Controls.Add(Me.kodemenu)
        Me.GroupBox2.Controls.Add(Me.btnKurangi)
        Me.GroupBox2.Controls.Add(Me.btnCariMenu)
        Me.GroupBox2.Controls.Add(Me.DataGridView1)
        Me.GroupBox2.Controls.Add(Me.jumlah)
        Me.GroupBox2.Controls.Add(Me.btnTambah)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(9, 165)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(967, 356)
        Me.GroupBox2.TabIndex = 42
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Menu Transaksi"
        '
        'btnCariMenu
        '
        Me.btnCariMenu.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCariMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCariMenu.ImageIndex = 0
        Me.btnCariMenu.ImageList = Me.ImageList2
        Me.btnCariMenu.Location = New System.Drawing.Point(9, 26)
        Me.btnCariMenu.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnCariMenu.Name = "btnCariMenu"
        Me.btnCariMenu.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.btnCariMenu.Size = New System.Drawing.Size(51, 33)
        Me.btnCariMenu.TabIndex = 37
        Me.btnCariMenu.UseVisualStyleBackColor = True
        '
        'ImageList2
        '
        Me.ImageList2.ImageStream = CType(resources.GetObject("ImageList2.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList2.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList2.Images.SetKeyName(0, "search-icon-png-9969.png")
        '
        'btnSimpanTransaksi
        '
        Me.btnSimpanTransaksi.Location = New System.Drawing.Point(119, 586)
        Me.btnSimpanTransaksi.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnSimpanTransaksi.Name = "btnSimpanTransaksi"
        Me.btnSimpanTransaksi.Size = New System.Drawing.Size(86, 39)
        Me.btnSimpanTransaksi.TabIndex = 43
        Me.btnSimpanTransaksi.Text = "Simpan"
        Me.btnSimpanTransaksi.UseVisualStyleBackColor = True
        '
        'btnCetakTransaksi
        '
        Me.btnCetakTransaksi.Location = New System.Drawing.Point(312, 586)
        Me.btnCetakTransaksi.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnCetakTransaksi.Name = "btnCetakTransaksi"
        Me.btnCetakTransaksi.Size = New System.Drawing.Size(96, 39)
        Me.btnCetakTransaksi.TabIndex = 44
        Me.btnCetakTransaksi.Text = "Cetak"
        Me.btnCetakTransaksi.UseVisualStyleBackColor = True
        '
        'Gtot
        '
        Me.Gtot.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Gtot.Location = New System.Drawing.Point(724, 531)
        Me.Gtot.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Gtot.Name = "Gtot"
        Me.Gtot.Size = New System.Drawing.Size(245, 23)
        Me.Gtot.TabIndex = 35
        '
        'Byr
        '
        Me.Byr.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Byr.Location = New System.Drawing.Point(724, 566)
        Me.Byr.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Byr.Name = "Byr"
        Me.Byr.Size = New System.Drawing.Size(245, 23)
        Me.Byr.TabIndex = 45
        '
        'Sosok
        '
        Me.Sosok.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sosok.Location = New System.Drawing.Point(725, 603)
        Me.Sosok.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Sosok.Name = "Sosok"
        Me.Sosok.Size = New System.Drawing.Size(245, 23)
        Me.Sosok.TabIndex = 46
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(688, 534)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(28, 17)
        Me.Label5.TabIndex = 47
        Me.Label5.Text = "Rp"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(688, 569)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(28, 17)
        Me.Label6.TabIndex = 48
        Me.Label6.Text = "Rp"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(689, 606)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(28, 17)
        Me.Label7.TabIndex = 49
        Me.Label7.Text = "Rp"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(863, 12)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(83, 24)
        Me.Label12.TabIndex = 50
        Me.Label12.Text = "Label12"
        '
        'Timer1
        '
        '
        'btnCariTransaksi
        '
        Me.btnCariTransaksi.Location = New System.Drawing.Point(213, 586)
        Me.btnCariTransaksi.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.btnCariTransaksi.Name = "btnCariTransaksi"
        Me.btnCariTransaksi.Size = New System.Drawing.Size(91, 39)
        Me.btnCariTransaksi.TabIndex = 51
        Me.btnCariTransaksi.Text = "Cari"
        Me.btnCariTransaksi.UseVisualStyleBackColor = True
        '
        'btnLO
        '
        Me.btnLO.ImageIndex = 0
        Me.btnLO.ImageList = Me.ImageList1
        Me.btnLO.Location = New System.Drawing.Point(851, 54)
        Me.btnLO.Name = "btnLO"
        Me.btnLO.Padding = New System.Windows.Forms.Padding(15, 0, 10, 20)
        Me.btnLO.Size = New System.Drawing.Size(108, 97)
        Me.btnLO.TabIndex = 52
        Me.btnLO.Text = "LogOut"
        Me.btnLO.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnLO.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "computer-icons-login-icon-design-logout-1017b934a63e15aca8f03342bd091d0d.png")
        '
        'btnLP
        '
        Me.btnLP.Location = New System.Drawing.Point(18, 531)
        Me.btnLP.Name = "btnLP"
        Me.btnLP.Size = New System.Drawing.Size(390, 40)
        Me.btnLP.TabIndex = 53
        Me.btnLP.Text = "Laporan Penjualan"
        Me.btnLP.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBox1.ErrorImage = Global.PemdeskProject1.My.Resources.Resources.Gemini_Generated_Image_4uio874uio874uio_removebg_preview
        Me.PictureBox1.Image = Global.PemdeskProject1.My.Resources.Resources.Gemini_Generated_Image_4uio874uio874uio_removebg_preview
        Me.PictureBox1.InitialImage = Global.PemdeskProject1.My.Resources.Resources.Gemini_Generated_Image_4uio874uio874uio_removebg_preview
        Me.PictureBox1.Location = New System.Drawing.Point(20, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(80, 70)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 54
        Me.PictureBox1.TabStop = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(112, 17)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(594, 42)
        Me.Label14.TabIndex = 55
        Me.Label14.Text = "Selamat Datang di Sinatra Cafe!"
        '
        'FormTransaksi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(988, 647)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnLP)
        Me.Controls.Add(Me.btnLO)
        Me.Controls.Add(Me.btnCariTransaksi)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Sosok)
        Me.Controls.Add(Me.Byr)
        Me.Controls.Add(Me.Gtot)
        Me.Controls.Add(Me.btnCetakTransaksi)
        Me.Controls.Add(Me.btnSimpanTransaksi)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBoxFill)
        Me.Controls.Add(Me.btnBaruTransaksi)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 2, 4, 2)
        Me.Name = "FormTransaksi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormTransaksi"
        CType(Me.jumlah, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxFill.ResumeLayout(False)
        Me.GroupBoxFill.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents namaPegawai As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents jumlah As NumericUpDown
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents btnBaruTransaksi As Button
    Friend WithEvents Label11 As Label
    Friend WithEvents kodePegawai As TextBox
    Friend WithEvents kdtrans As TextBox
    Friend WithEvents tgltrans As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBoxFill As GroupBox
    Friend WithEvents btnCariMenu As Button
    Friend WithEvents btnKurangi As Button
    Friend WithEvents kodemenu As TextBox
    Friend WithEvents namamenu As TextBox
    Friend WithEvents harga As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnSimpanTransaksi As Button
    Friend WithEvents btnCetakTransaksi As Button
    Friend WithEvents Gtot As TextBox
    Friend WithEvents Byr As TextBox
    Friend WithEvents Sosok As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label13 As Label
    Friend WithEvents btnCariTransaksi As Button
    Friend WithEvents btnLO As Button
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents btnLP As Button
    Friend WithEvents ImageList2 As ImageList
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label14 As Label
End Class
