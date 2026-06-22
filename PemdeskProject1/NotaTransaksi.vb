Imports MySql.Data.MySqlClient

Public Class NotaTransaksi
    Dim data1 As New DataSet1
    Dim notareport As CetakNota

    Private Sub CetakNota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        cm = cn.CreateCommand()
        cm.CommandText = "select p.kode_transaksi, p.kode_pegawai, nama_pegawai, 
        date_format(tanggal,'%d/%m/%Y') as tanggal,
        grandtotal, bayar, kembali, d.kode_menu, nama_menu, 
        harga_satuan, jumlah, subtotal
        from transaksi p join transaksi_detail d on
        p.kode_transaksi=d.kode_transaksi 
        join pegawai pg on pg.kode_pegawai=p.kode_pegawai 
        join menu m on m.kode_menu=d.kode_menu where p.kode_transaksi='" & FormTransaksi.kdtrans.Text & "' order by kode_transaksi desc"
        da = New MySqlDataAdapter
        da.SelectCommand = cm
        data1.Clear()
        da.Fill(data1, "DataTable1")
        notareport = New CetakNota
        notareport.SetDataSource(data1)

        Me.WindowState = FormWindowState.Maximized
        CrystalReportViewer2.Dock = DockStyle.Fill
        CrystalReportViewer2.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        CrystalReportViewer2.Zoom(2)
        CrystalReportViewer2.ReportSource = notareport
    End Sub
End Class