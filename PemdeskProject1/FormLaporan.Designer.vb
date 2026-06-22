<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLaporan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.search = New System.Windows.Forms.Button()
        Me.tglAwal = New System.Windows.Forms.DateTimePicker()
        Me.DGVLaporan = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tglAkhir = New System.Windows.Forms.DateTimePicker()
        Me.refresh = New System.Windows.Forms.Button()
        Me.btnCetakLaporan = New System.Windows.Forms.Button()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DGVLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 55)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 17)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Tanggal Awal"
        '
        'search
        '
        Me.search.Location = New System.Drawing.Point(659, 49)
        Me.search.Margin = New System.Windows.Forms.Padding(4)
        Me.search.Name = "search"
        Me.search.Size = New System.Drawing.Size(134, 34)
        Me.search.TabIndex = 2
        Me.search.Text = "Cari"
        Me.search.UseVisualStyleBackColor = True
        '
        'tglAwal
        '
        Me.tglAwal.Location = New System.Drawing.Point(220, 55)
        Me.tglAwal.Margin = New System.Windows.Forms.Padding(4)
        Me.tglAwal.Name = "tglAwal"
        Me.tglAwal.Size = New System.Drawing.Size(382, 23)
        Me.tglAwal.TabIndex = 3
        '
        'DGVLaporan
        '
        Me.DGVLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVLaporan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6})
        Me.DGVLaporan.Location = New System.Drawing.Point(30, 149)
        Me.DGVLaporan.Margin = New System.Windows.Forms.Padding(4)
        Me.DGVLaporan.Name = "DGVLaporan"
        Me.DGVLaporan.RowHeadersWidth = 51
        Me.DGVLaporan.RowTemplate.Height = 24
        Me.DGVLaporan.Size = New System.Drawing.Size(1005, 399)
        Me.DGVLaporan.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(38, 100)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 17)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Tanggal Akhir"
        '
        'tglAkhir
        '
        Me.tglAkhir.Location = New System.Drawing.Point(220, 94)
        Me.tglAkhir.Margin = New System.Windows.Forms.Padding(4)
        Me.tglAkhir.Name = "tglAkhir"
        Me.tglAkhir.Size = New System.Drawing.Size(382, 23)
        Me.tglAkhir.TabIndex = 6
        '
        'refresh
        '
        Me.refresh.Location = New System.Drawing.Point(659, 90)
        Me.refresh.Margin = New System.Windows.Forms.Padding(4)
        Me.refresh.Name = "refresh"
        Me.refresh.Size = New System.Drawing.Size(134, 34)
        Me.refresh.TabIndex = 7
        Me.refresh.Text = "Refresh"
        Me.refresh.UseVisualStyleBackColor = True
        '
        'btnCetakLaporan
        '
        Me.btnCetakLaporan.Location = New System.Drawing.Point(818, 49)
        Me.btnCetakLaporan.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCetakLaporan.Name = "btnCetakLaporan"
        Me.btnCetakLaporan.Size = New System.Drawing.Size(134, 71)
        Me.btnCetakLaporan.TabIndex = 8
        Me.btnCetakLaporan.Text = "Cetak"
        Me.btnCetakLaporan.UseVisualStyleBackColor = True
        '
        'Column1
        '
        Me.Column1.HeaderText = "Kode Transaksi"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 135
        '
        'Column2
        '
        Me.Column2.HeaderText = "Tanggal"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 140
        '
        'Column3
        '
        Me.Column3.HeaderText = "Total"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 150
        '
        'Column4
        '
        Me.Column4.HeaderText = "Bayar"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 185
        '
        'Column5
        '
        Me.Column5.HeaderText = "Kembali"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 185
        '
        'Column6
        '
        Me.Column6.HeaderText = "Pegawai"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 160
        '
        'FormLaporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1068, 562)
        Me.Controls.Add(Me.btnCetakLaporan)
        Me.Controls.Add(Me.refresh)
        Me.Controls.Add(Me.tglAkhir)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DGVLaporan)
        Me.Controls.Add(Me.tglAwal)
        Me.Controls.Add(Me.search)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FormLaporan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormLaporan"
        CType(Me.DGVLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents search As Button
    Friend WithEvents tglAwal As DateTimePicker
    Friend WithEvents DGVLaporan As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents tglAkhir As DateTimePicker
    Friend WithEvents refresh As Button
    Friend WithEvents btnCetakLaporan As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
End Class
