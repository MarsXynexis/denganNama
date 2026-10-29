Imports MySql.Data.MySqlClient

Public Class Login

    Private Sub btnMasuk_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Nama pengguna dan kata sandi tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using conn As MySqlConnection = db.GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim query As String = "SELECT COUNT(*) FROM users WHERE username = @username AND password = @password"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("Login berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Nama pengguna atau kata sandi salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        End Using
    End Sub

    Private Sub linkLupaPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        MessageBox.Show("Silakan hubungi administrator untuk mereset kata sandi Anda.", "Lupa Kata Sandi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class