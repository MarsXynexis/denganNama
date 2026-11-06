Imports MySql.Data.MySqlClient

Public Class AkunSaya

    Private Sub AkunSaya_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        TextBoxPwBaru.UseSystemPasswordChar = True
        TextBoxKonfirPw.UseSystemPasswordChar = True

        MuatDetailAkun()
    End Sub

    Private Sub MuatDetailAkun()
        Dim nama As String = If(Not String.IsNullOrEmpty(UserSession.Nama), UserSession.Nama, "-")
        Dim username As String = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "-")
        Dim roleTeks As String = StrConv(UserSession.Role, VbStrConv.ProperCase)
        Dim kelasTeks As String = ""

        If UserSession.Role = "mahasiswa" AndAlso UserSession.IdKelas.HasValue Then
            Dim queryKelas As String = "SELECT rombel, prodi, angkatan FROM kelas WHERE id = @id LIMIT 1"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(queryKelas, conn)
                            cmd.Parameters.AddWithValue("@id", UserSession.IdKelas.Value)

                            Using reader As MySqlDataReader = cmd.ExecuteReader()
                                If reader.Read() Then
                                    kelasTeks = "Kelas: TI - " & reader("rombel").ToString() & " (" & reader("angkatan").ToString() & ")" & vbCrLf
                                End If
                            End Using
                        End Using
                    End If
                End Using
            Catch ex As Exception
            End Try
        End If

        LabelHeader.Text = "Nama: " & nama & vbCrLf &
                           kelasTeks &
                           "ID Pengguna / NIM: " & username & vbCrLf &
                           "Peran: " & roleTeks
    End Sub

    Private Sub ButtonSimpan_Click(sender As Object, e As EventArgs) Handles ButtonSImpan.Click
        Dim pwBaru As String = TextBoxPwBaru.Text.Trim()
        Dim konfirPw As String = TextBoxKonfirPw.Text.Trim()

        If String.IsNullOrWhiteSpace(pwBaru) Then
            MessageBox.Show("Kata sandi baru tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxPwBaru.Focus()
            Exit Sub
        End If

        If pwBaru.Length < 6 Then
            MessageBox.Show("Kata sandi baru minimal harus terdiri dari 6 karakter.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxPwBaru.Focus()
            Exit Sub
        End If

        If pwBaru <> konfirPw Then
            MessageBox.Show("Konfirmasi kata sandi tidak sesuai dengan kata sandi baru.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxKonfirPw.Focus()
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Dim query As String = "UPDATE users SET password = SHA2(@pw, 256) WHERE id = @id"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@pw", pwBaru)
                    cmd.Parameters.AddWithValue("@id", UserSession.Id)

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Kata sandi berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    Else
                        MessageBox.Show("Gagal memperbarui kata sandi.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan basis data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
