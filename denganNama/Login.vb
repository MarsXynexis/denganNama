Imports MySql.Data.MySqlClient

Public Class Login

    Private Sub btnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Nama pengguna dan kata sandi tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using conn As MySqlConnection = db.GetConnection()
            If conn Is Nothing Then Exit Sub

            Dim query As String = "SELECT id, username, password, nama, role, id_kelas FROM users WHERE username = @username AND (password = @password OR password = SHA2(@password, 256)) LIMIT 1"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        UserSession.Id = Convert.ToInt32(reader("id"))
                        UserSession.Username = reader("username").ToString()
                        UserSession.Nama = reader("nama").ToString()
                        UserSession.Role = reader("role").ToString().ToLower()

                        If Not IsDBNull(reader("id_kelas")) Then
                            UserSession.IdKelas = Convert.ToInt32(reader("id_kelas"))
                        Else
                            UserSession.IdKelas = Nothing
                        End If

                        txtPassword.Clear()

                        If UserSession.Role = "admin" Then
                            Dim formAdmin As New Admin()
                            formAdmin.Show()
                            Me.Hide()
                        ElseIf UserSession.Role = "dosen" Then
                            Dim formDosen As New Dosen()
                            formDosen.Show()
                            Me.Hide()
                        ElseIf UserSession.Role = "mahasiswa" Then
                            Dim formHome As New Home()
                            formHome.Show()
                            Me.Hide()
                        Else
                            MessageBox.Show("Peran pengguna tidak dikenali.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Else
                        MessageBox.Show("Nama pengguna atau kata sandi salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub linkLupaPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLupaPassword.LinkClicked
        MessageBox.Show("Silakan hubungi administrator untuk mereset kata sandi Anda.", "Lupa Kata Sandi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

End Class
