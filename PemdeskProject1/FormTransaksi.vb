Imports MySql.Data.MySqlClient
Public Class FormTransaksi
    Private Sub CekButtonSimpan()
        If DataGridView1.Rows.Count = 1 AndAlso DataGridView1.Rows(0).IsNewRow Then
            btnSimpanTransaksi.Enabled = False
        Else
            btnSimpanTransaksi.Enabled = True
        End If
    End Sub

    Private Sub search_Click(sender As Object, e As EventArgs) Handles btnCariMenu.Click
        DataMenu.nmMenu.Text = ""
        DataMenu.ShowDialog()
        jumlah.Focus()

    End Sub
    Dim subtotal As Integer
    Dim totalall As Integer

    Private Sub tambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        subtotal = 0
        totalall = 0

        Dim sudahAda As Boolean = False

        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                If row.Cells(0).Value = kodemenu.Text Then   ' Cek kode menu
                    ' Jika sudah ada, update jumlah & subtotal
                    Dim qtyLama As Integer = CInt(row.Cells(3).Value)
                    Dim hargaSatuan As Integer = CInt(row.Cells(2).Value)

                    Dim qtyBaru As Integer = qtyLama + CInt(jumlah.Value)
                    row.Cells(3).Value = qtyBaru
                    row.Cells(4).Value = qtyBaru * hargaSatuan

                    sudahAda = True
                    Exit For
                End If
            End If
        Next

        If jumlah.Value <= 0 Then
            MsgBox("Jumlah tidak boleh 0!", MsgBoxStyle.Exclamation)
            jumlah.Focus()
            Exit Sub
        End If

        If Not sudahAda Then
            DataGridView1.Rows.Add("")
            Dim idx As Integer = DataGridView1.Rows.Count - 2

            DataGridView1.Rows(idx).Cells(0).Value = kodemenu.Text
            DataGridView1.Rows(idx).Cells(1).Value = namamenu.Text
            DataGridView1.Rows(idx).Cells(2).Value = harga.Text
            DataGridView1.Rows(idx).Cells(3).Value = jumlah.Value

            subtotal = CInt(harga.Text) * CInt(jumlah.Value)
            DataGridView1.Rows(idx).Cells(4).Value = subtotal
        End If

        totalall = 0
        For i As Integer = 0 To DataGridView1.Rows.Count - 2
            totalall += CInt(DataGridView1.Rows(i).Cells(4).Value)
        Next
        Gtot.Text = totalall
        Label11.Text = "Jumlah Item: " & DataGridView1.Rows.Count - 1
        Byr_TextChanged(sender, e)
        bersih(GroupBox2)
        jumlah.Value = 1
        btnCariMenu.Focus()
        CekButtonSimpan()
    End Sub

    Dim str As String
    Private Sub btnBaruTransaksi_Click(sender As Object, e As EventArgs) Handles btnBaruTransaksi.Click
        str = ""
        cm = New MySqlCommand("select case when max(convert(substring(kode_transaksi,3,20), decimal)) 
                                is null then 0 else " & "max(Convert(substring(kode_transaksi, 3, 20), Decimal)) 
                                End As nomer from transaksi", cn)
        dr = cm.ExecuteReader()
        If dr.HasRows Then
            dr.Read()
            kdtrans.Text = dr.Item(0) + 1
            For i As Integer = 0 To 7 - kdtrans.TextLength
                str = str & "0"
            Next
            kdtrans.Text = "TR" & str & kdtrans.Text
        End If
        dr.Close()
        cm.Dispose()
        bersih(GroupBox2)
        jumlah.Value = 1
        DataGridView1.Rows.Clear()
        Gtot.Text = "0"
        Byr.Text = "0"
        Sosok.Text = "0"
        Label11.Text = "Jumlah Item : 0"
        CekButtonSimpan()
    End Sub

    Private Sub TransaksiPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        btnBaruTransaksi_Click(sender, e)
        tgltrans.Text = Format(Date.Now, "dd MMMM yyyy")
        Timer1_Tick(sender, e)
        kodePegawai.Text = LoginKodePegawai
        namaPegawai.Text = LoginNamaPegawai
    End Sub

    Dim kembalian As Integer
    Private Sub Byr_TextChanged(sender As Object, e As EventArgs) Handles Byr.TextChanged
        Try
            kembalian = 0
            kembalian = CInt(Byr.Text) - CInt(Gtot.Text)
            Sosok.Text = kembalian
        Catch ex As Exception

        End Try


    End Sub

    Private Sub DataGridView1_DoubleClick(sender As Object, e As EventArgs) Handles DataGridView1.DoubleClick
        On Error Resume Next
        kodemenu.Text = DataGridView1.SelectedRows(0).Cells(0).Value
        namamenu.Text = DataGridView1.SelectedRows(0).Cells(1).Value
        harga.Text = DataGridView1.SelectedRows(0).Cells(2).Value
        jumlah.Value = DataGridView1.SelectedRows(0).Cells(3).Value
    End Sub

    Private Sub btnKurangi_Click(sender As Object, e As EventArgs) Handles btnKurangi.Click
        DataGridView1.Rows.RemoveAt(DataGridView1.CurrentRow.Index)
        totalall = 0
        For i As Integer = 0 To DataGridView1.Rows.Count - 2
            totalall += CInt(DataGridView1.Rows(i).Cells(4).Value)
        Next
        Gtot.Text = totalall
        Label11.Text = "Jumlah Item: " & DataGridView1.Rows.Count - 1
        Byr_TextChanged(sender, e)

        bersih(GroupBox2)
        jumlah.Value = 1
        CekButtonSimpan()
    End Sub

    Private Sub btnSimpanTransaksi_Click(sender As Object, e As EventArgs) Handles btnSimpanTransaksi.Click
        If CInt(Gtot.Text) > CInt(Byr.Text) Then
            MsgBox("Belum melakukan Pembayaran!")
            Exit Sub
        End If
        If MessageBox.Show("Apakah Anda ingin menyimpan data transaksi ini?", "Informasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then

            dml("INSERT INTO transaksi VALUES ('" & kdtrans.Text & "','" & kodePegawai.Text & "','" &
            Format(Date.Now, "yyyy-MM-dd HH:mm") & "'," &
            CInt(Gtot.Text) & "," & CInt(Byr.Text) & "," & CInt(Sosok.Text) & ")")

            For i As Integer = 0 To DataGridView1.Rows.Count - 2

                Dim kodeMenu As String = DataGridView1.Rows(i).Cells(0).Value
                Dim qty As Integer = CInt(DataGridView1.Rows(i).Cells(3).Value)

                dml("INSERT INTO transaksi_detail (kode_transaksi, kode_menu, harga_satuan, jumlah, subtotal) VALUES ('" &
                kdtrans.Text & "','" &
                kodeMenu & "'," &
                CInt(DataGridView1.Rows(i).Cells(2).Value) & "," &
                qty & "," &
                CInt(DataGridView1.Rows(i).Cells(4).Value) & ")")

                Dim cekStok As Integer = getStok(kodeMenu)
                If cekStok < qty Then
                    MsgBox("Stok menu " & kodeMenu & " tidak cukup!")
                    Exit Sub
                End If

                dml("UPDATE menu SET stok = stok - " & qty & " WHERE kode_menu = '" & kodeMenu & "'")

            Next

            MsgBox("Data Berhasil diinputkan")
            btnBaruTransaksi_Click(sender, e)
        End If



    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label12.Text = Format(Date.Now, "HH:mm:ss")
        Timer1.Start()
    End Sub

    Private Sub btnCariTransaksi_Click(sender As Object, e As EventArgs) Handles btnCariTransaksi.Click
        CariTransaksi.carikode.Clear()
        CariTransaksi.ShowDialog()
    End Sub

    Private Sub btnCetakTransaksi_Click(sender As Object, e As EventArgs) Handles btnCetakTransaksi.Click
        NotaTransaksi.ShowDialog()
    End Sub

    Private Sub btnLO_Click(sender As Object, e As EventArgs) Handles btnLO.Click
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Hide()
            FormLogin.Show()
        End If
    End Sub

    Private Sub btnLP_Click(sender As Object, e As EventArgs) Handles btnLP.Click
        FormLaporan.ShowDialog()
    End Sub

    Public Sub LoadTransaksi(kode As String)
        Try
            '=============== LOAD HEADER TRANSAKSI ===============
            cm = New MySqlCommand("
            SELECT t.kode_transaksi, t.tanggal, t.grandtotal, t.bayar, t.kembali,
                   p.kode_pegawai, p.nama_pegawai
            FROM transaksi t
            JOIN pegawai p ON t.kode_pegawai = p.kode_pegawai
            WHERE t.kode_transaksi='" & kode & "'", cn)
            dr = cm.ExecuteReader()

            If dr.Read Then
                kdtrans.Text = dr.Item("kode_transaksi")
                tgltrans.Text = Format(CDate(dr.Item("tanggal")), "dd MMMM yyyy")
                Gtot.Text = dr.Item("grandtotal")
                Byr.Text = dr.Item("bayar")
                Sosok.Text = dr.Item("kembali")
                kodePegawai.Text = dr.Item("kode_pegawai")
                namaPegawai.Text = dr.Item("nama_pegawai")
            End If
            dr.Close()
            cm.Dispose()

            '=============== LOAD DETAIL TRANSAKSI ===============
            DataGridView1.Rows.Clear()
            cm = New MySqlCommand("
            SELECT d.kode_menu, m.nama_menu, d.harga_satuan, d.jumlah, d.subtotal
            FROM transaksi_detail d
            JOIN menu m ON m.kode_menu = d.kode_menu
            WHERE d.kode_transaksi='" & kode & "'", cn)
            dr = cm.ExecuteReader()

            While dr.Read
                DataGridView1.Rows.Add(dr.Item(0), dr.Item(1), dr.Item(2), dr.Item(3), dr.Item(4))
            End While
            dr.Close()
            cm.Dispose()

            Label11.Text = "Jumlah Item : " & DataGridView1.Rows.Count - 1

        Catch ex As Exception
            MsgBox("Gagal memuat transaksi: " & ex.Message)
        End Try

        CekButtonSimpan()
    End Sub

End Class









