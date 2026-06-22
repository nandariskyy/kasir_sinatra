Imports MySql.Data
Imports MySql.Data.MySqlClient

Public Class MasterForm
    Dim jnskelamin As String

    '===================================
    ' FUNCTION VALIDASI ERROR PROVIDER 
    '===================================
    Function ValidasiKosong(ctrl As Control, pesan As String, Optional ctrl2 As Control = Nothing) As Boolean

        '===================== TEXTBOX =====================
        If TypeOf ctrl Is TextBox Then
            If String.IsNullOrWhiteSpace(ctrl.Text) Then
                ErrorProvider1.SetError(ctrl, pesan)
                MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ctrl.Focus()
                Return False
            Else
                ErrorProvider1.SetError(ctrl, "")
            End If
            Return True
        End If

        '================== COMBOBOX =======================
        If TypeOf ctrl Is ComboBox Then
            Dim cmb As ComboBox = CType(ctrl, ComboBox)
            If cmb.SelectedIndex = -1 Then
                ErrorProvider1.SetError(cmb, pesan)
                MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmb.Focus()
                Return False
            Else
                ErrorProvider1.SetError(cmb, "")
            End If
            Return True
        End If

        '================== MASKED TEXTBOX =================
        If TypeOf ctrl Is MaskedTextBox Then
            Dim mtb As MaskedTextBox = CType(ctrl, MaskedTextBox)
            If Not mtb.MaskCompleted Then
                ErrorProvider1.SetError(mtb, pesan)
                MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mtb.Focus()
                Return False
            Else
                ErrorProvider1.SetError(mtb, "")
            End If
            Return True
        End If

        '================== RADIO BUTTON ==============
        If TypeOf ctrl Is RadioButton AndAlso TypeOf ctrl2 Is RadioButton Then
            Dim rb1 As RadioButton = CType(ctrl, RadioButton)
            Dim rb2 As RadioButton = CType(ctrl2, RadioButton)

            If Not rb1.Checked AndAlso Not rb2.Checked Then
                ErrorProvider1.SetError(rb2, pesan)
                MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                rb1.Focus()
                Return False
            Else
                ErrorProvider1.SetError(rb2, "")
            End If
            Return True
        End If

        '================== NUMERIC UP DOWN ================
        If TypeOf ctrl Is NumericUpDown Then
            Dim num As NumericUpDown = CType(ctrl, NumericUpDown)
            If num.Value <= 0 Then
                ErrorProvider1.SetError(num, pesan)
                MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                num.Focus()
                Return False
            Else
                ErrorProvider1.SetError(num, "")
            End If
            Return True
        End If

        Return True
    End Function

    Private Sub MasterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        tampilPegawai()
        tampilMenu()
        tampilKategori()
    End Sub

    '===========================================================
    ' ===================== TAB PEGAWAI (TABPAGE1) =============
    '===========================================================
    Sub tampilPegawai()
        Try
            koneksi()
            DataGridViewPegawai.Rows.Clear()
            cm = New MySqlCommand("Select kode_pegawai, nama_pegawai, role, alamat, kelamin, telp, password FROM pegawai order by kode_pegawai asc", cn)
            dr = cm.ExecuteReader()
            If dr.HasRows Then
                While dr.Read
                    DataGridViewPegawai.Rows.Add()
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(0).Value = dr.Item(0)
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(1).Value = dr.Item(1)
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(2).Value = dr.Item(2)
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(3).Value = dr.Item(3)
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(4).Value = dr.Item(4)
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(5).Value = dr.Item(5)
                    DataGridViewPegawai.Rows(DataGridViewPegawai.Rows.Count - 2).Cells(6).Value = dr.Item(6)
                End While
            End If
            dr.Close()
            cm.Dispose()
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data pegawai: " & ex.Message)
        End Try
    End Sub

    Private Sub btnBaruPegawai_Click(sender As Object, e As EventArgs) Handles btnBaruPegawai.Click
        bersih(GroupBoxPegawai1)
        bersih(GroupBoxPegawai2)
        rbLaki.Checked = False
        rbperempuan.Checked = False
        kdpegawai.Focus()
        kdpegawai.ReadOnly = False
        btnSimpanPegawai.Enabled = True
    End Sub

    Private Sub btnSimpanPegawai_Click(sender As Object, e As EventArgs) Handles btnSimpanPegawai.Click

        '==================== VALIDASI ====================
        If Not ValidasiKosong(kdpegawai, "Kode Pegawai wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(nmpegawai, "Nama Pegawai wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(cmbRole, "Role wajib dipilih!") Then Exit Sub
        If Not ValidasiKosong(alamat, "Alamat wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(mtbTelp, "Telepon wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(password, "Password wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(rbLaki, "Pilih jenis kelamin", rbperempuan) Then Exit Sub

        If rbLaki.Checked Then
            jnskelamin = "Laki-Laki"
        Else
            jnskelamin = "Perempuan"
        End If
        Try
            koneksi()
            dml("INSERT INTO pegawai VALUES ('" &
            kdpegawai.Text & "','" &
            nmpegawai.Text & "','" &
            cmbRole.Text & "','" &
            alamat.Text & "','" &
            jnskelamin & "','" &
            mtbTelp.Text & "','" &
            password.Text & "')")

            MessageBox.Show("Data pegawai berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            tampilPegawai()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data pegawai: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUbahPegawai_Click(sender As Object, e As EventArgs) Handles btnUbahPegawai.Click

        '==================== VALIDASI ====================
        If Not ValidasiKosong(kdpegawai, "Kode Pegawai wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(nmpegawai, "Nama Pegawai wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(cmbRole, "Role wajib dipilih!") Then Exit Sub
        If Not ValidasiKosong(alamat, "Alamat wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(mtbTelp, "Telepon wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(password, "Password wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(rbLaki, "Pilih jenis kelamin", rbperempuan) Then Exit Sub

        If rbLaki.Checked Then
            jnskelamin = "Laki-Laki"
        Else
            jnskelamin = "Perempuan"
        End If

        Try
            koneksi()
            dml("UPDATE pegawai SET " &
                "nama_pegawai='" & nmpegawai.Text & "', " &
                "role='" & cmbRole.Text & "', " &
                "alamat='" & alamat.Text & "', " &
                "kelamin='" & jnskelamin & "', " &
                "telp='" & mtbTelp.Text & "', " &
                "password='" & password.Text & "' " &
                "WHERE kode_pegawai='" & kdpegawai.Text & "'")

            MessageBox.Show("Data pegawai berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilPegawai()

        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data pegawai: " & ex.Message)
        End Try
    End Sub

    Private Sub btnHapusPegawai_Click(sender As Object, e As EventArgs) Handles btnHapusPegawai.Click
        Try
            koneksi()
            dml("DELETE FROM pegawai WHERE kode_pegawai='" & kdpegawai.Text & "'")


            MessageBox.Show("Data pegawai berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilPegawai()

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data pegawai: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridViewPelanggan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPegawai.CellClick

        If e.RowIndex < 0 OrElse DataGridViewPegawai.Rows.Count = 0 Then Exit Sub

        Dim row As DataGridViewRow = DataGridViewPegawai.Rows(e.RowIndex)
        If row.Cells(0).Value Is Nothing Then Exit Sub

        kdpegawai.Text = row.Cells(0).Value.ToString()
        nmpegawai.Text = row.Cells(1).Value.ToString()
        cmbRole.Text = row.Cells(2).Value.ToString()
        alamat.Text = row.Cells(3).Value.ToString()

        If row.Cells(4).Value.ToString() = "Laki-Laki" Then
            rbLaki.Checked = True
        Else
            rbperempuan.Checked = True
        End If

        mtbTelp.Text = row.Cells(5).Value.ToString()
        password.Text = row.Cells(6).Value.ToString()

        kdpegawai.ReadOnly = True
        btnSimpanPegawai.Enabled = False
    End Sub

    '===========================================================
    ' ===================== TAB MENU (TABPAGE2) ================
    '===========================================================

    Sub tampilMenu()
        Try
            koneksi()
            DataGridViewMenu.Rows.Clear()
            cm = New MySqlCommand("Select kode_menu, nama_menu, harga_jual, stok from menu order by kode_menu asc", cn)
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

    Private Sub btnBaruMenu_Click(sender As Object, e As EventArgs) Handles btnBaruMenu.Click
        bersih(GroupBoxMenu)
        kdMenu.ReadOnly = False
        btnSimpanMenu.Enabled = True
    End Sub

    Private Sub btnSimpanMenu_Click(sender As Object, e As EventArgs) Handles btnSimpanMenu.Click

        '==================== VALIDASI ====================
        If Not ValidasiKosong(kdMenu, "Kode menu wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(nmMenu, "Nama menu wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(HJ, "Harga jual harus lebih dari 0!") Then Exit Sub
        If Not ValidasiKosong(Stk, "Stok harus lebih dari 0!") Then Exit Sub

        Try
            koneksi()
            dml("INSERT INTO menu (kode_menu, nama_menu, harga_jual, stok) VALUES ('" &
            kdMenu.Text & "','" &
            nmMenu.Text & "'," &
            HJ.Value & "," &
            Stk.Value & ")")

            MessageBox.Show("Data berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilMenu()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUbahMenu_Click(sender As Object, e As EventArgs) Handles btnUbahMenu.Click

        '==================== VALIDASI ====================
        If Not ValidasiKosong(kdMenu, "Kode menu wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(nmMenu, "Nama menu wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(HJ, "Harga jual harus lebih dari 0!") Then Exit Sub
        If Not ValidasiKosong(Stk, "Stok harus lebih dari 0!") Then Exit Sub

        Try
            koneksi()
            dml("UPDATE menu SET nama_menu='" & nmMenu.Text &
            "', harga_jual=" & HJ.Value &
            ", stok=" & Stk.Value &
            " WHERE kode_menu='" & kdMenu.Text & "'")


            MessageBox.Show("Data menu berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilMenu()
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data menu: " & ex.Message)
        End Try
    End Sub

    Private Sub btnHapusMenu_Click(sender As Object, e As EventArgs) Handles btnHapusMenu.Click
        Try
            koneksi()
            dml("DELETE FROM menu WHERE kode_menu='" & kdMenu.Text & "'")

            MessageBox.Show("Data menu berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilMenu()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data menu: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridViewMenu_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewMenu.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridViewMenu.Rows(e.RowIndex)
            kdMenu.Text = row.Cells(0).Value.ToString()
            nmMenu.Text = row.Cells(1).Value.ToString()
            HJ.Value = CDec(row.Cells(2).Value)
            Stk.Value = CDec(row.Cells(3).Value)
        End If

        kdMenu.ReadOnly = True
        btnSimpanMenu.Enabled = False
    End Sub

    '===========================================================
    ' ===================== TAB KATEGORI (TABPAGE3) ============
    '===========================================================

    Sub tampilKategori()
        Try
            DataGridViewKategori.Rows.Clear()
            cm = New MySqlCommand("Select kode_kategori, nama_kategori from kategori order by kode_kategori asc", cn)
            dr = cm.ExecuteReader()
            If dr.HasRows Then
                While dr.Read
                    DataGridViewKategori.Rows.Add()
                    DataGridViewKategori.Rows(DataGridViewKategori.Rows.Count - 2).Cells(0).Value = dr.Item(0)
                    DataGridViewKategori.Rows(DataGridViewKategori.Rows.Count - 2).Cells(1).Value = dr.Item(1)
                End While
            End If
            dr.Close()
            cm.Dispose()
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data kategori: " & ex.Message)
        End Try
    End Sub

    Private Sub btnBaruKategori_Click(sender As Object, e As EventArgs) Handles btnBaruKategori.Click
        bersih(GroupBoxKategori)
        kdKategori.ReadOnly = False
        btnSimpanKategori.Enabled = True
    End Sub

    Private Sub btnSimpanKategori_Click(sender As Object, e As EventArgs) Handles btnSimpanKategori.Click

        '==================== VALIDASI ====================
        If Not ValidasiKosong(kdKategori, "Kode kategori wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(nmKategori, "Nama kategori wajib diisi!") Then Exit Sub

        Try
            koneksi()
            dml("INSERT INTO kategori (kode_kategori, nama_kategori) VALUES ('" &
            kdKategori.Text & "','" &
            nmKategori.Text & "')")

            MessageBox.Show("Data kategori berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilKategori()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data kategori: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUbahKategori_Click(sender As Object, e As EventArgs) Handles btnUbahKategori.Click

        '==================== VALIDASI ====================
        If Not ValidasiKosong(kdKategori, "Kode kategori wajib diisi!") Then Exit Sub
        If Not ValidasiKosong(nmKategori, "Nama kategori wajib diisi!") Then Exit Sub

        Try
            koneksi()
            dml("UPDATE kategori SET " &
                "nama_kategori='" & nmKategori.Text & "' " &
                "WHERE kode_kategori='" & kdKategori.Text & "'")


            MessageBox.Show("Data kategori berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilKategori()
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data kategori: " & ex.Message)
        End Try
    End Sub

    Private Sub btnHapusKategori_Click(sender As Object, e As EventArgs) Handles btnHapusKategori.Click
        Try
            koneksi()
            dml("DELETE FROM kategori WHERE kode_kategori='" & kdKategori.Text & "'")

            MessageBox.Show("Data kategori berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tampilKategori()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data kategori: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvKategori_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewKategori.CellClick
        If e.RowIndex >= 0 Then
            kdKategori.Text = DataGridViewKategori.Item(0, e.RowIndex).Value
            nmKategori.Text = DataGridViewKategori.Item(1, e.RowIndex).Value
            kdKategori.ReadOnly = True
            btnSimpanKategori.Enabled = False
        End If
    End Sub

    Private Sub btnLO1_Click(sender As Object, e As EventArgs) Handles btnLO1.Click
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Hide()               'Sembunyikan form sekarang
            FormLogin.Show()        'Tampilkan form login
        End If
    End Sub

    Private Sub btnLO2_Click(sender As Object, e As EventArgs) Handles btnLO2.Click
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Hide()               'Sembunyikan form sekarang
            FormLogin.Show()        'Tampilkan form login
        End If
    End Sub

    Private Sub btnLO3_Click(sender As Object, e As EventArgs) Handles btnLO3.Click
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Hide()               'Sembunyikan form sekarang
            FormLogin.Show()        'Tampilkan form login
        End If
    End Sub
End Class
