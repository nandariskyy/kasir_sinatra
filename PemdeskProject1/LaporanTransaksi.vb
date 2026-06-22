Imports MySql.Data.MySqlClient

Public Class LaporanTransaksi

    Public Shared tglAwal As Date
    Public Shared tglAkhir As Date

    Dim data1 As New DataSet1
    Dim Laporanreport As New CetakLaporan

    Private Sub LaporanTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        cm = cn.CreateCommand()
        cm.CommandText = "SELECT 
        p.kode_transaksi,
        DATE_FORMAT(p.tanggal, '%d/%m/%Y') AS tanggal,
        p.grandtotal AS grandtotal,
        p.bayar,
        p.kembali,
        pg.nama_pegawai
        FROM transaksi p
        JOIN pegawai pg ON pg.kode_pegawai = p.kode_pegawai
        WHERE DATE(p.tanggal) BETWEEN '" & Format(tglAwal, "yyyy-MM-dd") & "'
            AND '" & Format(tglAkhir, "yyyy-MM-dd") & "'
        ORDER BY p.kode_transaksi DESC"

        da = New MySqlDataAdapter(cm)
        data1.Clear()
        da.Fill(data1, "DataTable1")

        Dim cmTotal As New MySqlCommand("
        SELECT SUM(grandtotal) FROM transaksi
        WHERE DATE(tanggal) BETWEEN '" & Format(tglAwal, "yyyy-MM-dd") & "'
        AND '" & Format(tglAkhir, "yyyy-MM-dd") & "'", cn)

        Dim totalPendapatan As Double = 0
        Dim hasil = cmTotal.ExecuteScalar()
        If Not IsDBNull(hasil) Then totalPendapatan = hasil

        Laporanreport = New CetakLaporan
        Laporanreport.SetDataSource(data1)

        Laporanreport.SetDataSource(data1.Tables("DataTable1"))
        Laporanreport.SetParameterValue("tglAwal", tglAwal.ToString("dd/MM/yyyy"))
        Laporanreport.SetParameterValue("tglAkhir", tglAkhir.ToString("dd/MM/yyyy"))
        Laporanreport.SetParameterValue("TotalPendapatan", totalPendapatan)

        Me.WindowState = FormWindowState.Maximized
        CrystalReportViewer2.Dock = DockStyle.Fill
        CrystalReportViewer2.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        CrystalReportViewer2.Zoom(1)

        CrystalReportViewer2.ReportSource = Laporanreport
    End Sub
End Class
