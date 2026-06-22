Imports MySql.Data.MySqlClient

Public Class FormLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            koneksi()
            cm = New MySqlCommand(
            "SELECT * FROM pegawai WHERE " &
            "nama_pegawai='" & nmPegawai.Text & "' AND " &
            "role='" & cmbRole.Text & "' AND " &
            "password='" & txtPassword.Text & "'", cn)
            dr = cm.ExecuteReader()

            If dr.Read() Then
                Dim role As String = dr("role").ToString()
                Dim nama As String = dr("nama_pegawai").ToString()

                MessageBox.Show("Login berhasil! Selamat datang, " & nama, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

                LoginKodePegawai = dr("kode_pegawai").ToString()
                LoginNamaPegawai = dr("nama_pegawai").ToString()

                If role.ToLower() = "admin" Then
                    MasterForm.Show()
                ElseIf role.ToLower() = "kasir" Then
                    FormTransaksi.Show()
                Else
                    MessageBox.Show("Role tidak dikenali!", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                Me.Hide()
            Else
                MessageBox.Show("Nama, Role, atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            dr.Close()
            cn.Close()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try
    End Sub

    Private Sub btnTA_Click(sender As Object, e As EventArgs) Handles btnTA.Click
        If MessageBox.Show("Yakin ingin keluar dari aplikasi?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
    End Sub
End Class