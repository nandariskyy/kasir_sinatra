
Imports MySql.Data.MySqlClient

Public Class CariTransaksi
    Sub tampilLv(kueri As String)
        ListViewTransaksi.Items.Clear()
        cm = New MySqlCommand(kueri, cn)
        dr = cm.ExecuteReader()
        If dr.HasRows Then
            While dr.Read
                ListViewTransaksi.Items.Add(dr.Item(0))
                ListViewTransaksi.Items(ListViewTransaksi.Items.Count - 1).SubItems.Add(dr.Item(1))
                ListViewTransaksi.Items(ListViewTransaksi.Items.Count - 1).SubItems.Add(dr.Item(2))
            End While
            dr.Close()
        End If
        dr.Close()
        cm.Dispose()
    End Sub

    Private Sub btnCariKodeTransaksi_Click(sender As Object, e As EventArgs) Handles btnCariKodeTransaksi.Click
        tampilLv("select kode_transaksi, date_format(tanggal,'%d/%m/%Y') as tanggal, grandtotal from transaksi where kode_transaksi like '%" & carikode.Text & "%'")
    End Sub
    Private Sub ListViewTransaksi_DoubleClick(sender As Object, e As EventArgs) Handles ListViewTransaksi.DoubleClick
        Dim kode As String = ListViewTransaksi.SelectedItems(0).SubItems(0).Text
        FormTransaksi.kdtrans.Text = ListViewTransaksi.SelectedItems(0).SubItems(0).Text
        FormTransaksi.LoadTransaksi(kode)
        Close()
    End Sub
    Private Sub carikode_TextChanged(sender As Object, e As EventArgs) Handles carikode.TextChanged
        btnCariKodeTransaksi_Click(sender, e)
    End Sub
    Private Sub CariTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        tampilLv("select kode_transaksi, date_format(tanggal,'%d/%m/%Y') as tanggal, grandtotal from transaksi")
    End Sub


End Class