<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CariTransaksi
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
        Me.carikode = New System.Windows.Forms.TextBox()
        Me.btnCariKodeTransaksi = New System.Windows.Forms.Button()
        Me.ListViewTransaksi = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 20)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(203, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Kode Transaksi Penjualan"
        '
        'carikode
        '
        Me.carikode.Location = New System.Drawing.Point(249, 20)
        Me.carikode.Name = "carikode"
        Me.carikode.Size = New System.Drawing.Size(291, 26)
        Me.carikode.TabIndex = 1
        '
        'btnCariKodeTransaksi
        '
        Me.btnCariKodeTransaksi.Location = New System.Drawing.Point(577, 14)
        Me.btnCariKodeTransaksi.Name = "btnCariKodeTransaksi"
        Me.btnCariKodeTransaksi.Size = New System.Drawing.Size(110, 41)
        Me.btnCariKodeTransaksi.TabIndex = 2
        Me.btnCariKodeTransaksi.Text = "Cari"
        Me.btnCariKodeTransaksi.UseVisualStyleBackColor = True
        '
        'ListViewTransaksi
        '
        Me.ListViewTransaksi.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3})
        Me.ListViewTransaksi.HideSelection = False
        Me.ListViewTransaksi.Location = New System.Drawing.Point(17, 61)
        Me.ListViewTransaksi.Name = "ListViewTransaksi"
        Me.ListViewTransaksi.Size = New System.Drawing.Size(670, 355)
        Me.ListViewTransaksi.TabIndex = 3
        Me.ListViewTransaksi.UseCompatibleStateImageBehavior = False
        Me.ListViewTransaksi.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Kode Penjualan"
        Me.ColumnHeader1.Width = 240
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Tanggal"
        Me.ColumnHeader2.Width = 200
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Grand Total"
        Me.ColumnHeader3.Width = 200
        '
        'CariTransaksi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(710, 437)
        Me.Controls.Add(Me.ListViewTransaksi)
        Me.Controls.Add(Me.btnCariKodeTransaksi)
        Me.Controls.Add(Me.carikode)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "CariTransaksi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cari Transaksi"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents carikode As TextBox
    Friend WithEvents btnCariKodeTransaksi As Button
    Friend WithEvents ListViewTransaksi As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
End Class
