Imports MySql.Data.MySqlClient

Public Class FormLaporan

    Private Sub FormLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tglAwal.Value = Today
        tglAkhir.Value = Today
        koneksi()
        TampilGrid("SELECT kode_transaksi, DATE_FORMAT(tanggal,'%d/%m/%Y') AS tanggal, grandtotal , bayar , kembali , nama_pegawai
                    FROM transaksi 
                    JOIN pegawai ON transaksi.kode_pegawai = pegawai.kode_pegawai 
                    ORDER BY kode_transaksi DESC")
    End Sub

    '==============================================
    '  FUNGSI TAMPILKAN DATA KE DATAGRIDVIEW
    '==============================================
    Sub TampilGrid(kueri As String)
        Try
            koneksi()
            DGVLaporan.Rows.Clear()

            cm = New MySqlCommand(kueri, cn)
            dr = cm.ExecuteReader()

            If dr.HasRows Then
                While dr.Read
                    DGVLaporan.Rows.Add()
                    DGVLaporan.Rows(DGVLaporan.Rows.Count - 2).Cells(0).Value = dr.Item(0)
                    DGVLaporan.Rows(DGVLaporan.Rows.Count - 2).Cells(1).Value = dr.Item(1)
                    DGVLaporan.Rows(DGVLaporan.Rows.Count - 2).Cells(2).Value = dr.Item(2)
                    DGVLaporan.Rows(DGVLaporan.Rows.Count - 2).Cells(3).Value = dr.Item(3)
                    DGVLaporan.Rows(DGVLaporan.Rows.Count - 2).Cells(4).Value = dr.Item(4)
                    DGVLaporan.Rows(DGVLaporan.Rows.Count - 2).Cells(5).Value = dr.Item(5)
                End While
            End If

            dr.Close()
            cm.Dispose()

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data laporan: " & ex.Message)
        End Try
    End Sub



    '==============================================
    '  BUTTON CARI BERDASARKAN RANGE TANGGAL
    '==============================================
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles search.Click
        Dim t1 As String = Format(tglAwal.Value, "yyyy-MM-dd")
        Dim t2 As String = Format(tglAkhir.Value, "yyyy-MM-dd")

        Dim query As String =
            "SELECT kode_transaksi, DATE_FORMAT(tanggal,'%d/%m/%Y') AS tanggal, grandtotal , bayar , kembali , nama_pegawai
             FROM transaksi 
            JOIN pegawai ON transaksi.kode_pegawai = pegawai.kode_pegawai 
             WHERE DATE(tanggal) BETWEEN '" & t1 & "' AND '" & t2 & "' 
             ORDER BY kode_transaksi DESC"

        TampilGrid(query)
    End Sub


    '==============================================
    '  BUTTON REFRESH / TAMPILKAN SEMUA DATA
    '==============================================
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles refresh.Click
        tglAwal.Value = Today
        tglAkhir.Value = Today

        TampilGrid("SELECT kode_transaksi, DATE_FORMAT(tanggal,'%d/%m/%Y') AS tanggal, grandtotal , bayar , kembali, nama_pegawai
                    FROM transaksi 
                    JOIN pegawai ON transaksi.kode_pegawai = pegawai.kode_pegawai 
                    ORDER BY kode_transaksi DESC")
    End Sub


    '==============================================
    '  BUTTON CETAK LAPORAN (MANGGIL FORM CETAK)
    '==============================================
    Private Sub btnCetakLaporan_Click(sender As Object, e As EventArgs) Handles btnCetakLaporan.Click
        LaporanTransaksi.tglAwal = tglAwal.Value
        LaporanTransaksi.tglAkhir = tglAkhir.Value
        LaporanTransaksi.ShowDialog()
    End Sub

End Class
