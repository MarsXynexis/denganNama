Imports MySql.Data.MySqlClient

Public Class AkunSaya

    Private Sub AkunSaya_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterParent
        Me.AcceptButton = ButtonSImpan

        TextBoxPwBaru.UseSystemPasswordChar = True
        TextBoxKonfirPw.UseSystemPasswordChar = True

        If Not UserSession.IsLoggedIn() Then
            MessageBox.Show("Sesi pengguna tidak valid. Silakan masuk terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If

        MuatProfilPengguna()
    End Sub

    Private Sub MuatProfilPengguna()
        Select Case UserSession.Role
            Case "mahasiswa"
                Dim infoKelas As String = "-"

                If UserSession.IdKelas.HasValue Then
                    Try
                        Using conn As MySqlConnection = db.GetConnection()
                            If conn IsNot Nothing Then
                                Dim queryKelas As String = "SELECT CONCAT('TI - ', rombel) FROM kelas WHERE id = @id LIMIT 1"

                                Using cmd As New MySqlCommand(queryKelas, conn)
                                    cmd.Parameters.AddWithValue("@id", UserSession.IdKelas.Value)

                                    Dim hasil As Object = cmd.ExecuteScalar()

                                    If hasil IsNot Nothing AndAlso Not IsDBNull(hasil) Then
                                        infoKelas = hasil.ToString()
                                    End If
                                End Using
                            End If
                        End Using
                    Catch ex As Exception
                    End Try
                End If

                LabelHeader.Text = "Nama: " & UserSession.Nama & vbCrLf &
                                   "Kelas: " & infoKelas & vbCrLf &
                                   "NIM: " & UserSession.Username & vbCrLf &
                                   "Peran: Mahasiswa"

            Case "dosen"
                LabelHeader.Text = "Nama: " & UserSession.Nama & vbCrLf &
                                   "Jurusan: Teknik Informatika dan Komputer" & vbCrLf &
                                   "NIP: " & UserSession.Username & vbCrLf &
                                   "Peran: Dosen Pengampu"

            Case Else
                LabelHeader.Text = "Nama: " & UserSession.Nama & vbCrLf &
                                   "Username: " & UserSession.Username & vbCrLf &
                                   "Peran: Administrator Sistem"
        End Select
    End Sub

    Private Sub ButtonSimpan_Click(sender As Object, e As EventArgs) Handles ButtonSImpan.Click
        Dim passwordBaru As String = TextBoxPwBaru.Text.Trim()
        Dim konfirmasiPw As String = TextBoxKonfirPw.Text.Trim()

        If String.IsNullOrWhiteSpace(passwordBaru) Then
            MessageBox.Show("Silakan masukkan kata sandi baru.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxPwBaru.Focus()
            Exit Sub
        End If

        If passwordBaru.Length < 6 Then
            MessageBox.Show("Kata sandi baru minimal harus terdiri dari 6 karakter.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxPwBaru.Focus()
            Exit Sub
        End If

        If passwordBaru <> konfirmasiPw Then
            MessageBox.Show("Konfirmasi kata sandi tidak cocok. Silakan ulangi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxKonfirPw.Clear()
            TextBoxKonfirPw.Focus()
            Exit Sub
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin memperbarui kata sandi akun Anda?",
            "Konfirmasi Ubah Kata Sandi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Dim query As String = "UPDATE users SET password = SHA2(@password, 256) WHERE id = @id"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@password", passwordBaru)
                    cmd.Parameters.AddWithValue("@id", UserSession.Id)

                    Dim barisTerpengaruh As Integer = cmd.ExecuteNonQuery()

                    If barisTerpengaruh > 0 Then
                        MessageBox.Show("Kata sandi berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    Else
                        MessageBox.Show("Gagal memperbarui kata sandi. Pengguna tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan basis data: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
