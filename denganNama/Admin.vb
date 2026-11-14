Imports MySql.Data.MySqlClient

Public Class Admin

    Private Sub Admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen

        If Not String.IsNullOrEmpty(UserSession.Nama) Then
            Dim nip As String = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "198001012010011001")
            LabelHeader.Text = "Nama: " & UserSession.Nama & vbCrLf &
                               "Jurusan: Teknik Informatika dan Komputer" & vbCrLf &
                               "NIP: " & nip
        End If

        ListViewMhs.FullRowSelect = True
        ListViewMhs.GridLines = True
        ListViewDosen.FullRowSelect = True
        ListViewDosen.GridLines = True
        ListViewKelas.FullRowSelect = True
        ListViewKelas.GridLines = True

        MuatDaftarKelas()
        MuatDaftarMahasiswa()
        MuatDaftarDosen()
    End Sub

    Private Sub MuatDaftarKelas()
        ListViewKelas.Items.Clear()

        Dim query As String = "SELECT k.id, k.rombel, k.prodi, k.angkatan, COUNT(u.id) AS total_mhs " &
                              "FROM kelas k " &
                              "LEFT JOIN users u ON k.id = u.id_kelas AND u.role = 'mahasiswa' AND u.aktif = TRUE " &
                              "WHERE k.aktif = TRUE " &
                              "GROUP BY k.id, k.rombel, k.prodi, k.angkatan " &
                              "ORDER BY k.angkatan DESC, k.rombel ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = Convert.ToInt32(reader("id"))
                                item.SubItems.Add("TI - " & reader("rombel").ToString())
                                item.SubItems.Add(reader("prodi").ToString())
                                item.SubItems.Add(reader("angkatan").ToString())
                                item.SubItems.Add(reader("total_mhs").ToString() & " Mahasiswa")
                                item.SubItems.Add("Aktif")

                                ListViewKelas.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data kelas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ListViewKelas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewKelas.SelectedIndexChanged
        If ListViewKelas.SelectedItems.Count = 0 Then Exit Sub

        Dim item As ListViewItem = ListViewKelas.SelectedItems(0)
        Dim rombelFull As String = item.SubItems(1).Text.Replace("TI - ", "").Trim()
        ComboBox1.Text = rombelFull
        ComboBox2.Text = item.SubItems(2).Text
        TextBox1.Text = item.SubItems(3).Text
        ComboBox3.Text = item.SubItems(5).Text
    End Sub

    Private Sub ListViewKelas_DoubleClick(sender As Object, e As EventArgs) Handles ListViewKelas.DoubleClick
        If ListViewKelas.SelectedItems.Count = 0 Then Exit Sub

        Dim item As ListViewItem = ListViewKelas.SelectedItems(0)
        Dim idKelas As Integer = Convert.ToInt32(item.Tag)
        Dim namaKelas As String = item.SubItems(1).Text
        Dim prodi As String = item.SubItems(2).Text
        Dim angkatanText As String = item.SubItems(3).Text
        Dim angkatan As Integer = 2025
        Integer.TryParse(angkatanText, angkatan)

        Dim formDetail As New DetailKelas(idKelas, namaKelas, prodi, angkatan)
        formDetail.ShowDialog(Me)
        MuatDaftarKelas()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim keyword As String = TextBox2.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDaftarKelas()
            Exit Sub
        End If

        For i As Integer = ListViewKelas.Items.Count - 1 To 0 Step -1
            Dim item As ListViewItem = ListViewKelas.Items(i)
            Dim nama As String = item.SubItems(1).Text.ToLower()
            Dim prodi As String = item.SubItems(2).Text.ToLower()
            Dim angkatan As String = item.SubItems(3).Text.ToLower()

            If Not (nama.Contains(keyword) OrElse prodi.Contains(keyword) OrElse angkatan.Contains(keyword)) Then
                ListViewKelas.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If String.IsNullOrWhiteSpace(ComboBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Silakan lengkapi nama rombel dan tahun angkatan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim rombel As String = ComboBox1.Text.Replace("TI - ", "").Trim()
        Dim prodi As String = If(ComboBox2.SelectedIndex >= 0, ComboBox2.Text.Trim(), "Sarjana Terapan Teknik Informatika")
        Dim angkatan As Integer = 2025
        Integer.TryParse(TextBox1.Text.Trim(), angkatan)

        Dim query As String = "INSERT INTO kelas (rombel, prodi, angkatan, aktif) VALUES (@rombel, @prodi, @angkatan, TRUE)"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@rombel", rombel)
                        cmd.Parameters.AddWithValue("@prodi", prodi)
                        cmd.Parameters.AddWithValue("@angkatan", angkatan)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDaftarKelas()
            ComboBox1.SelectedIndex = -1
            ComboBox2.SelectedIndex = -1
            TextBox1.Clear()
            ComboBox3.SelectedIndex = -1
            MessageBox.Show("Kelas TI - " & rombel & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan kelas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ListViewKelas.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris kelas yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewKelas.SelectedItems(0)
        Dim idKelas As Integer = Convert.ToInt32(item.Tag)
        Dim rombel As String = ComboBox1.Text.Replace("TI - ", "").Trim()
        Dim prodi As String = If(ComboBox2.SelectedIndex >= 0, ComboBox2.Text.Trim(), item.SubItems(2).Text)
        Dim angkatan As Integer = 2025
        Integer.TryParse(TextBox1.Text.Trim(), angkatan)

        Dim query As String = "UPDATE kelas SET rombel = @rombel, prodi = @prodi, angkatan = @angkatan WHERE id = @id"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@rombel", rombel)
                        cmd.Parameters.AddWithValue("@prodi", prodi)
                        cmd.Parameters.AddWithValue("@angkatan", angkatan)
                        cmd.Parameters.AddWithValue("@id", idKelas)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDaftarKelas()
            MessageBox.Show("Data kelas berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui kelas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If ListViewKelas.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris kelas yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewKelas.SelectedItems(0)
        Dim idKelas As Integer = Convert.ToInt32(item.Tag)
        Dim namaKelas As String = item.SubItems(1).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus kelas " & namaKelas & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim query As String = "UPDATE kelas SET aktif = FALSE WHERE id = @id"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id", idKelas)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MuatDaftarKelas()
                MessageBox.Show("Kelas berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus kelas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        TextBox1.Clear()
        ComboBox3.SelectedIndex = -1
        TextBox2.Clear()
        MuatDaftarKelas()
    End Sub

    Private Sub MuatDaftarMahasiswa()
        ListViewMhs.Items.Clear()

        Dim query As String = "SELECT u.id, u.username, u.nama, k.rombel, u.aktif " &
                              "FROM users u " &
                              "LEFT JOIN kelas k ON u.id_kelas = k.id " &
                              "WHERE u.role = 'mahasiswa' AND u.aktif = TRUE " &
                              "ORDER BY u.username ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = Convert.ToInt32(reader("id"))
                                item.SubItems.Add(reader("username").ToString())
                                item.SubItems.Add(reader("nama").ToString())

                                Dim rombel As String = If(Not IsDBNull(reader("rombel")), "TI - " & reader("rombel").ToString(), "-")
                                item.SubItems.Add(rombel)
                                item.SubItems.Add("Aktif")

                                ListViewMhs.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data mahasiswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonCariMhs_Click(sender As Object, e As EventArgs) Handles ButtonCariMhs.Click
        Dim keyword As String = TextBoxCariMhs.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDaftarMahasiswa()
            Exit Sub
        End If

        For i As Integer = ListViewMhs.Items.Count - 1 To 0 Step -1
            Dim item As ListViewItem = ListViewMhs.Items(i)
            Dim nim As String = item.SubItems(1).Text.ToLower()
            Dim nama As String = item.SubItems(2).Text.ToLower()
            Dim kelas As String = item.SubItems(3).Text.ToLower()

            If Not (nim.Contains(keyword) OrElse nama.Contains(keyword) OrElse kelas.Contains(keyword)) Then
                ListViewMhs.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub ButtonTambahMhs_Click(sender As Object, e As EventArgs) Handles ButtonTambahMhs.Click
        Dim nim As String = InputBox("Masukkan NIM Mahasiswa:", "Tambah Mahasiswa", "")
        If String.IsNullOrWhiteSpace(nim) Then Exit Sub

        Dim nama As String = InputBox("Masukkan Nama Lengkap Mahasiswa:", "Tambah Mahasiswa", "")
        If String.IsNullOrWhiteSpace(nama) Then Exit Sub

        Dim rombel As String = InputBox("Masukkan Rombel Kelas (contoh: C atau A):", "Pilih Kelas", "C")
        Dim idKelas As Object = DBNull.Value

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    If Not String.IsNullOrWhiteSpace(rombel) Then
                        Dim queryKelas As String = "SELECT id FROM kelas WHERE rombel = @rombel AND aktif = TRUE LIMIT 1"
                        Using cmdKelas As New MySqlCommand(queryKelas, conn)
                            cmdKelas.Parameters.AddWithValue("@rombel", rombel.Replace("TI - ", "").Trim())
                            Dim res = cmdKelas.ExecuteScalar()
                            If res IsNot Nothing Then idKelas = res
                        End Using
                    End If

                    Dim queryInsert As String = "INSERT INTO users (username, password, nama, role, id_kelas, aktif) VALUES (@nim, SHA2('mhs', 256), @nama, 'mahasiswa', @id_kelas, TRUE)"
                    Using cmd As New MySqlCommand(queryInsert, conn)
                        cmd.Parameters.AddWithValue("@nim", nim.Trim())
                        cmd.Parameters.AddWithValue("@nama", nama.Trim())
                        cmd.Parameters.AddWithValue("@id_kelas", idKelas)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDaftarMahasiswa()
            MuatDaftarKelas()
            MessageBox.Show("Mahasiswa " & nama.Trim() & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan mahasiswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtoneditMhs_Click(sender As Object, e As EventArgs) Handles ButtoneditMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewMhs.SelectedItems(0)
        Dim idMhs As Integer = Convert.ToInt32(item.Tag)
        Dim namaLama As String = item.SubItems(2).Text
        Dim namaBaru As String = InputBox("Ubah Nama Mahasiswa:", "Edit Mahasiswa", namaLama)

        If String.IsNullOrWhiteSpace(namaBaru) OrElse namaBaru.Trim() = namaLama Then Exit Sub

        Dim query As String = "UPDATE users SET nama = @nama WHERE id = @id"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@nama", namaBaru.Trim())
                        cmd.Parameters.AddWithValue("@id", idMhs)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDaftarMahasiswa()
            MessageBox.Show("Data mahasiswa berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui mahasiswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonHapusMhs_Click(sender As Object, e As EventArgs) Handles ButtonHapusMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewMhs.SelectedItems(0)
        Dim idMhs As Integer = Convert.ToInt32(item.Tag)
        Dim namaMhs As String = item.SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data mahasiswa " & namaMhs & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim query As String = "UPDATE users SET aktif = FALSE WHERE id = @id"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id", idMhs)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MuatDaftarMahasiswa()
                MuatDaftarKelas()
                MessageBox.Show("Data mahasiswa berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus mahasiswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonResetPw_Click(sender As Object, e As EventArgs) Handles ButtonResetPw.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin direset kata sandinya.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewMhs.SelectedItems(0)
        Dim idMhs As Integer = Convert.ToInt32(item.Tag)
        Dim namaMhs As String = item.SubItems(2).Text
        Dim nimMhs As String = item.SubItems(1).Text

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin mereset kata sandi mahasiswa " & namaMhs & " (" & nimMhs & ") ke '123456'?",
            "Konfirmasi Reset Kata Sandi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then
            Dim query As String = "UPDATE users SET password = SHA2('123456', 256) WHERE id = @id"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id", idMhs)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MessageBox.Show("Kata sandi mahasiswa " & namaMhs & " berhasil direset ke '123456'.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal mereset kata sandi: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub MuatDaftarDosen()
        ListViewDosen.Items.Clear()

        Dim query As String = "SELECT id, username, nama, aktif FROM users WHERE role = 'dosen' AND aktif = TRUE ORDER BY nama ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = Convert.ToInt32(reader("id"))
                                item.SubItems.Add(reader("username").ToString())
                                item.SubItems.Add(reader("nama").ToString())
                                item.SubItems.Add("Aktif")

                                ListViewDosen.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data dosen: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonCariDosen_Click(sender As Object, e As EventArgs) Handles ButtonCariDosen.Click
        Dim keyword As String = TextBoxCariDosen.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDaftarDosen()
            Exit Sub
        End If

        For i As Integer = ListViewDosen.Items.Count - 1 To 0 Step -1
            Dim item As ListViewItem = ListViewDosen.Items(i)
            Dim nip As String = item.SubItems(1).Text.ToLower()
            Dim nama As String = item.SubItems(2).Text.ToLower()

            If Not (nip.Contains(keyword) OrElse nama.Contains(keyword)) Then
                ListViewDosen.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TextBoxCariDosen.Clear()
        MuatDaftarDosen()
        MessageBox.Show("Daftar dosen berhasil dimuat ulang.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonTambahDosen_Click(sender As Object, e As EventArgs) Handles ButtonTambahDosen.Click
        Dim nip As String = InputBox("Masukkan NIP Dosen:", "Tambah Dosen", "")
        If String.IsNullOrWhiteSpace(nip) Then Exit Sub

        Dim nama As String = InputBox("Masukkan Nama Lengkap Dosen beserta Gelar:", "Tambah Dosen", "")
        If String.IsNullOrWhiteSpace(nama) Then Exit Sub

        Dim query As String = "INSERT INTO users (username, password, nama, role, aktif) VALUES (@nip, SHA2('dosen', 256), @nama, 'dosen', TRUE)"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@nip", nip.Trim())
                        cmd.Parameters.AddWithValue("@nama", nama.Trim())
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDaftarDosen()
            MessageBox.Show("Dosen " & nama.Trim() & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan dosen: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonEditDosen_Click(sender As Object, e As EventArgs) Handles ButtonEditDosen.Click
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris dosen yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewDosen.SelectedItems(0)
        Dim idDosen As Integer = Convert.ToInt32(item.Tag)
        Dim namaLama As String = item.SubItems(2).Text
        Dim namaBaru As String = InputBox("Ubah Nama Dosen:", "Edit Dosen", namaLama)

        If String.IsNullOrWhiteSpace(namaBaru) OrElse namaBaru.Trim() = namaLama Then Exit Sub

        Dim query As String = "UPDATE users SET nama = @nama WHERE id = @id"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@nama", namaBaru.Trim())
                        cmd.Parameters.AddWithValue("@id", idDosen)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDaftarDosen()
            MessageBox.Show("Data dosen berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui dosen: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonHapusDosen_Click(sender As Object, e As EventArgs) Handles ButtonHapusDosen.Click
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris dosen yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewDosen.SelectedItems(0)
        Dim idDosen As Integer = Convert.ToInt32(item.Tag)
        Dim namaDosen As String = item.SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data dosen " & namaDosen & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim query As String = "UPDATE users SET aktif = FALSE WHERE id = @id"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id", idDosen)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MuatDaftarDosen()
                MessageBox.Show("Data dosen berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus dosen: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonAkun_Click(sender As Object, e As EventArgs) Handles ButtonAkun.Click, AkunSayaToolStripMenuItem.Click
        Dim formAkun As New AkunSaya()
        formAkun.ShowDialog(Me)
    End Sub

    Private Sub ButtonLogout_Click(sender As Object, e As EventArgs) Handles ButtonLogout.Click, LogOutToolStripMenuItem.Click
        UserSession.Clear()

        Me.Close()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ListViewDosen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewDosen.SelectedIndexChanged

    End Sub

    Private Sub ListViewMhs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewMhs.SelectedIndexChanged

    End Sub

    Private Sub ComboBox4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox4.SelectedIndexChanged

    End Sub
End Class