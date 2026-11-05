'Imports MySql.Data.MySqlClient

'Public Class Login

'    Private Sub btnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
'        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
'            MessageBox.Show("Nama pengguna dan kata sandi tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'            Exit Sub
'        End If

'        Using conn As MySqlConnection = db.GetConnection()
'            If conn Is Nothing Then Exit Sub

'            Dim query As String = "SELECT id, username, password, nama, role, id_kelas FROM users WHERE username = @username AND (password = @password OR password = SHA2(@password, 256)) LIMIT 1"

'            Using cmd As New MySqlCommand(query, conn)
'                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
'                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())

'                Using reader As MySqlDataReader = cmd.ExecuteReader()
'                    If reader.Read() Then
'                        UserSession.Id = Convert.ToInt32(reader("id"))
'                        UserSession.Username = reader("username").ToString()
'                        UserSession.Nama = reader("nama").ToString()
'                        UserSession.Role = reader("role").ToString().ToLower()

'                        If Not IsDBNull(reader("id_kelas")) Then
'                            UserSession.IdKelas = Convert.ToInt32(reader("id_kelas"))
'                        Else
'                            UserSession.IdKelas = Nothing
'                        End If

'                        txtPassword.Clear()

'                        If UserSession.Role = "admin" Then
'                            Dim formAdmin As New Admin()
'                            formAdmin.Show()
'                            Me.Hide()
'                        ElseIf UserSession.Role = "dosen" Then
'                            Dim formDosen As New Dosen()
'                            formDosen.Show()
'                            Me.Hide()
'                        ElseIf UserSession.Role = "mahasiswa" Then
'                            Dim formHome As New Home()
'                            formHome.Show()
'                            Me.Hide()
'                        Else
'                            MessageBox.Show("Peran pengguna tidak dikenali.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'                        End If
'                    Else
'                        MessageBox.Show("Nama pengguna atau kata sandi salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                    End If
'                End Using
'            End Using
'        End Using
'    End Sub

'    Private Sub linkLupaPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLupaPassword.LinkClicked
'        MessageBox.Show("Silakan hubungi administrator untuk mereset kata sandi Anda.", "Lupa Kata Sandi", MessageBoxButtons.OK, MessageBoxIcon.Information)
'    End Sub

'    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

'    End Sub

'End Class

Imports MySql.Data.MySqlClient

Public Class Login

    Private jumlahGagal As Integer = 0
    Private Const MaxPercobaan As Integer = 5

    ' ============================================================
    ' Saat form dibuka
    ' ============================================================
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.AcceptButton = btnMasuk                  ' tekan Enter = klik Masuk
        txtPassword.UseSystemPasswordChar = True    ' sembunyikan password
        txtUsername.Focus()
    End Sub

    ' ============================================================
    ' Tombol Masuk
    ' ============================================================
    Private Sub btnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Nama pengguna dan kata sandi tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If jumlahGagal >= MaxPercobaan Then
            MessageBox.Show("Terlalu banyak percobaan gagal. Aplikasi akan ditutup.", "Login Diblokir", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Application.Exit()
            Exit Sub
        End If

        Try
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

                            jumlahGagal = 0
                            txtPassword.Clear()

                            Select Case UserSession.Role
                                Case "admin"
                                    BukaForm(New Admin())
                                Case "dosen"
                                    BukaForm(New Dosen())
                                Case "mahasiswa"
                                    BukaForm(New Home())
                                Case Else
                                    UserSession.Clear()
                                    MessageBox.Show("Peran pengguna tidak dikenali.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End Select
                        Else
                            jumlahGagal += 1
                            MessageBox.Show("Nama pengguna atau kata sandi salah!" & vbCrLf &
                                            "Sisa percobaan: " & (MaxPercobaan - jumlahGagal),
                                            "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            txtPassword.Clear()
                            txtPassword.Focus()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show("Kesalahan database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' Buka form tujuan lalu sembunyikan login.
    ' - Kalau user klik Logout (UserSession sudah di-Clear) -> login muncul lagi.
    ' - Kalau user menutup form dengan tombol X (masih login) -> aplikasi keluar,
    '   supaya tidak ada proses yang tertinggal di belakang.
    ' ============================================================
    Private Sub BukaForm(tujuan As Form)
        AddHandler tujuan.FormClosed,
            Sub(s, ev)
                If UserSession.IsLoggedIn() Then
                    Application.Exit()
                Else
                    txtUsername.Clear()
                    txtPassword.Clear()
                    Me.Show()
                    txtUsername.Focus()
                End If
            End Sub

        tujuan.Show()
        Me.Hide()
    End Sub

    ' ============================================================
    ' Link Lupa Kata Sandi
    ' ============================================================
    Private Sub linkLupaPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLupaPassword.LinkClicked
        MessageBox.Show("admin; pw: admin.", "Lupa Kata Sandi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


End Class
