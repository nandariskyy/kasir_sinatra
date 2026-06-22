
Imports MySql.Data.MySqlClient

Public Class DataMenu
    Private Sub DataMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        tampilDataMenu("Select kode_menu, nama_menu, harga_jual, stok from menu order by kode_menu asc")
    End Sub

    Sub tampilDataMenu(kueri As String)
        Try
            koneksi()
            DataGridViewMenu.Rows.Clear()
            cm = New MySqlCommand(kueri, cn)
            dr = cm.ExecuteReader()
            If dr.HasRows Then
                While dr.Read
                    DataGridViewMenu.Rows.Add()
                    DataGridViewMenu.Rows(DataGridViewMenu.Rows.Count - 2).Cells(0).Value = dr.Item(0)
                    DataGridViewMenu.Rows(DataGridViewMenu.Rows.Count - 2).Cells(1).Value = dr.Item(1)
                    DataGridViewMenu.Rows(DataGridViewMenu.Rows.Count - 2).Cells(2).Value = dr.Item(2)
                    DataGridViewMenu.Rows(DataGridViewMenu.Rows.Count - 2).Cells(3).Value = dr.Item(3)
                End While
            End If
            dr.Close()
            cm.Dispose()
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data menu: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCariData_Click(sender As Object, e As EventArgs) Handles btnCariData.Click
        tampilDataMenu("Select kode_menu, nama_menu, harga_jual, stok from menu where nama_menu like '%" & nmMenu.Text & "%' order by kode_menu asc")
    End Sub

    Private Sub DataGridViewMenu_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewMenu.CellDoubleClick
        FormTransaksi.kodemenu.Text = DataGridViewMenu.SelectedRows(0).Cells(0).Value
        FormTransaksi.namamenu.Text = DataGridViewMenu.SelectedRows(0).Cells(1).Value
        FormTransaksi.harga.Text = DataGridViewMenu.SelectedRows(0).Cells(2).Value
        Me.Close()
    End Sub

    Private Sub nmMenu_TextChanged(sender As Object, e As EventArgs) Handles nmMenu.TextChanged
        btnCariData_Click(sender, e)
    End Sub
End Class