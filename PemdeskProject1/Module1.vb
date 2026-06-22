Imports MySql.Data.MySqlClient

Module Module1
    Public cn As New MySqlConnection
    Public cm As New MySqlCommand
    Public ds As New DataSet
    Public dr As MySqlDataReader
    Public da As MySqlDataAdapter
    Public LoginKodePegawai As String
    Public LoginNamaPegawai As String

    '======================
    ' KONEKSI DATABASE
    '======================
    Public Sub koneksi()
        Try
            If cn.State = ConnectionState.Open Then cn.Close()
            cn = New MySqlConnection("Server=localhost;Port=3306;Database=dbsinatra;Uid=root;Pwd=")
            cn.Open()
        Catch ex As Exception
            MessageBox.Show("Koneksi gagal: " & ex.Message)
        End Try
    End Sub

    Public Sub dml(kueri As String)
        Try
            cm = New MySqlCommand(kueri, cn)
            cm.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Error DML: " & ex.Message)
        End Try
    End Sub

    Public Sub bersih(grb As GroupBox)
        Dim ctr As Control
        For Each ctr In grb.Controls
            If TypeOf (ctr) Is TextBox Then
                ctr.Text = ""
            ElseIf TypeOf (ctr) Is MaskedTextBox Then
                ctr.Text = ""
            ElseIf TypeOf (ctr) Is NumericUpDown Then
                ctr.Text = "0"
            End If
        Next
    End Sub

    Function getStok(kode As String) As Integer
        Dim dt As New DataTable
        da = New MySqlDataAdapter("SELECT stok FROM menu WHERE kode_menu='" & kode & "'", cn)
        da.Fill(dt)
        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)(0)
        Else
            Return 0
        End If
    End Function
End Module
