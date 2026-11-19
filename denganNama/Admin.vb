Imports System.Globalization
Imports MySql.Data.MySqlClient

Public Class Admin

    Private Class PilihanPeriodeItem
        Public Property Id As Integer
        Public Property Nama As String

        Public Sub New(idPeriode As Integer, namaPeriode As String)
            Id = idPeriode
            Nama = namaPeriode
        End Sub

        Public Overrides Function ToString() As String
            Return Nama
        End Function
    End Class

    Private Class DataPeriodeSetup
        Public Property Id As Integer
        Public Property NamaPeriode As String = ""
        Public Property TahunAjaran As Integer
        Public Property Semester As String = ""
        Public Property TanggalMulai As DateTime
        Public Property TanggalSelesai As DateTime
        Public Property StatusAktif As Boolean
    End Class

    Private Class DataRekapDosen
        Public Property IdDosen As Integer
        Public Property Nip As String = ""
        Public Property NamaDosen As String = ""
        Public Property JumlahKelas As Integer
        Public Property JumlahResponden As Integer
        Public Property InputFuzzy As InputKategoriFuzzy
        Public Property HasilFuzzy As HasilEvaluasiFuzzy
    End Class

    Private sedangMemuatSetup As Boolean = False

    Private sedangMemuatRekap As Boolean = False

    Private cacheRekapDosen As New List(Of DataRekapDosen)()

    Private Sub Admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen

        If Not String.IsNullOrEmpty(UserSession.Nama) Then
            Dim nip As String = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "-")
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

        If ComboBox1.Items.Count = 0 Then
            ComboBox1.Items.AddRange(New Object() {"A", "B", "C", "D"})
        End If

        If ComboBox2.Items.Count = 0 Then
            ComboBox2.Items.AddRange(New Object() {"Sarjana Terapan Teknik Informatika", "Sarjana Terapan Teknik Multimedia dan Jaringan", "Sarjana Terapan Teknik Multimedia Digital"})
        End If

        If ComboBox3.Items.Count = 0 Then
            ComboBox3.Items.AddRange(New Object() {"Aktif", "Non-Aktif"})
        End If

        sedangMemuatSetup = True
        ComboBoxSemesterPeriode.SelectedIndex = 0
        ComboBoxKategoriSoal.SelectedIndex = 0
        ComboBoxFilterSoal.SelectedIndex = 0
        TextBoxTahunPeriode.Text = DateTime.Now.Year.ToString()
        DateTimePickerMulai.Value = DateTime.Now.Date
        DateTimePickerSelesai.Value = DateTime.Now.Date.AddMonths(1)
        sedangMemuatSetup = False

        MuatDaftarKelas()
        MuatDaftarMahasiswa()
        MuatDaftarDosen()
        MuatDaftarPeriodeSetup()
        MuatDaftarSoalSetup()
    End Sub

    Private Sub TabControl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl.SelectedIndexChanged
        If TabControl.SelectedTab Is TabPageRekap Then
            MuatRekapitulasiEdom(False)
        End If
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
        MuatDaftarMahasiswa()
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

        Dim rombel As String = ComboBox1.Text.Replace("TI - ", "").Trim().ToUpper()
        Dim prodi As String = If(Not String.IsNullOrWhiteSpace(ComboBox2.Text), ComboBox2.Text.Trim(), "Sarjana Terapan Teknik Informatika")
        Dim angkatan As Integer = 2025
        Integer.TryParse(TextBox1.Text.Trim(), angkatan)

        Dim query As String = "INSERT INTO kelas (rombel, prodi, angkatan, aktif) VALUES (@rombel, @prodi, @angkatan, TRUE) ON DUPLICATE KEY UPDATE aktif = TRUE"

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
        Dim rombel As String = ComboBox1.Text.Replace("TI - ", "").Trim().ToUpper()
        Dim prodi As String = If(Not String.IsNullOrWhiteSpace(ComboBox2.Text), ComboBox2.Text.Trim(), item.SubItems(2).Text)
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
        ComboBox1.Text = ""
        ComboBox2.SelectedIndex = -1
        ComboBox2.Text = ""
        TextBox1.Clear()
        ComboBox3.SelectedIndex = -1
        ComboBox3.Text = ""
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

                    Dim queryInsert As String = "INSERT INTO users (username, password, nama, role, id_kelas, aktif) VALUES (@nim, SHA2('mhs', 256), @nama, 'mahasiswa', @id_kelas, TRUE) ON DUPLICATE KEY UPDATE nama = VALUES(nama), id_kelas = VALUES(id_kelas), aktif = TRUE"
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
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris dosen yang ingin direset kata sandinya.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewDosen.SelectedItems(0)
        Dim idDosen As Integer = Convert.ToInt32(item.Tag)
        Dim nipDosen As String = item.SubItems(1).Text
        Dim namaDosen As String = item.SubItems(2).Text

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin mereset kata sandi dosen " & namaDosen & " (" & nipDosen & ") ke '123456'?",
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
                            cmd.Parameters.AddWithValue("@id", idDosen)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MessageBox.Show("Kata sandi dosen " & namaDosen & " berhasil direset ke '123456'.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal mereset kata sandi dosen: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonTambahDosen_Click(sender As Object, e As EventArgs) Handles ButtonTambahDosen.Click
        Dim nip As String = InputBox("Masukkan NIP Dosen:", "Tambah Dosen", "")
        If String.IsNullOrWhiteSpace(nip) Then Exit Sub

        Dim nama As String = InputBox("Masukkan Nama Lengkap Dosen beserta Gelar:", "Tambah Dosen", "")
        If String.IsNullOrWhiteSpace(nama) Then Exit Sub

        Dim query As String = "INSERT INTO users (username, password, nama, role, aktif) VALUES (@nip, SHA2('dosen', 256), @nama, 'dosen', TRUE) ON DUPLICATE KEY UPDATE nama = VALUES(nama), aktif = TRUE"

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

    Private Sub MuatDaftarPeriodeSetup()
        ListViewPeriode.Items.Clear()

        Dim idRekapSebelumnya As Integer = 0
        Dim itemRekapSebelum As PilihanPeriodeItem = TryCast(ComboBoxRekapPeriode.SelectedItem, PilihanPeriodeItem)

        If itemRekapSebelum IsNot Nothing Then
            idRekapSebelumnya = itemRekapSebelum.Id
        End If

        sedangMemuatRekap = True
        ComboBoxRekapPeriode.Items.Clear()

        Dim query As String = "SELECT id, nama_periode, tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status_aktif " &
                              "FROM periode_edom ORDER BY tahun_ajaran DESC, semester DESC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1
                            Dim indeksPilihRekap As Integer = -1
                            Dim indeks As Integer = 0

                            While reader.Read()
                                Dim data As New DataPeriodeSetup()
                                data.Id = Convert.ToInt32(reader("id"))
                                data.NamaPeriode = reader("nama_periode").ToString()
                                data.TahunAjaran = Convert.ToInt32(reader("tahun_ajaran"))
                                data.Semester = reader("semester").ToString()
                                data.TanggalMulai = Convert.ToDateTime(reader("tanggal_mulai"))
                                data.TanggalSelesai = Convert.ToDateTime(reader("tanggal_selesai"))
                                data.StatusAktif = Convert.ToBoolean(reader("status_aktif"))

                                Dim item As New ListViewItem(nomor.ToString())
                                item.UseItemStyleForSubItems = False
                                item.Tag = data
                                item.SubItems.Add(data.NamaPeriode)
                                item.SubItems.Add(data.TanggalMulai.ToString("dd/MM/yyyy"))
                                item.SubItems.Add(data.TanggalSelesai.ToString("dd/MM/yyyy"))

                                Dim teksStatus As String = If(data.StatusAktif, "Aktif (Dibuka)", "Ditutup")
                                Dim subStatus As New ListViewItem.ListViewSubItem(item, teksStatus)
                                subStatus.ForeColor = If(data.StatusAktif, Color.DarkGreen, Color.Crimson)
                                item.SubItems.Add(subStatus)

                                ListViewPeriode.Items.Add(item)

                                ComboBoxRekapPeriode.Items.Add(New PilihanPeriodeItem(data.Id, data.NamaPeriode))

                                If idRekapSebelumnya > 0 AndAlso data.Id = idRekapSebelumnya Then
                                    indeksPilihRekap = indeks
                                ElseIf idRekapSebelumnya <= 0 AndAlso data.StatusAktif AndAlso indeksPilihRekap = -1 Then
                                    indeksPilihRekap = indeks
                                End If

                                nomor += 1
                                indeks += 1
                            End While

                            If ComboBoxRekapPeriode.Items.Count > 0 Then
                                ComboBoxRekapPeriode.SelectedIndex = If(indeksPilihRekap >= 0, indeksPilihRekap, 0)
                            End If
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar sesi periode EDOM: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            sedangMemuatRekap = False
        End Try
    End Sub

    Private Sub ListViewPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewPeriode.SelectedIndexChanged
        If ListViewPeriode.SelectedItems.Count = 0 Then Exit Sub

        Dim data As DataPeriodeSetup = TryCast(ListViewPeriode.SelectedItems(0).Tag, DataPeriodeSetup)

        If data Is Nothing Then Exit Sub

        TextBoxTahunPeriode.Text = data.TahunAjaran.ToString()
        ComboBoxSemesterPeriode.SelectedItem = data.Semester
        DateTimePickerMulai.Value = data.TanggalMulai
        DateTimePickerSelesai.Value = data.TanggalSelesai
    End Sub

    Private Function AmbilInputTahunAjaran(ByRef tahunOut As Integer) As Boolean
        Dim mentah As String = TextBoxTahunPeriode.Text.Trim()

        If mentah.Length >= 4 Then
            mentah = mentah.Substring(0, 4)
        End If

        If Not Integer.TryParse(mentah, tahunOut) OrElse tahunOut < 2000 OrElse tahunOut > 2100 Then
            MessageBox.Show("Masukkan tahun ajaran 4 digit yang valid (contoh: 2025).", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxTahunPeriode.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ButtonTambahPeriode_Click(sender As Object, e As EventArgs) Handles ButtonTambahPeriode.Click
        Dim tahun As Integer = 0
        If Not AmbilInputTahunAjaran(tahun) Then Exit Sub

        If ComboBoxSemesterPeriode.SelectedItem Is Nothing Then
            MessageBox.Show("Silakan pilih semester (Ganjil atau Genap).", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim tglMulai As DateTime = DateTimePickerMulai.Value.Date
        Dim tglSelesai As DateTime = DateTimePickerSelesai.Value.Date

        If tglSelesai < tglMulai Then
            MessageBox.Show("Tanggal selesai tidak boleh lebih awal dari tanggal mulai.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim semester As String = ComboBoxSemesterPeriode.SelectedItem.ToString()
        Dim namaPeriode As String = tahun.ToString() & "/" & (tahun + 1).ToString() & " " & semester
        Dim query As String = "INSERT INTO periode_edom (nama_periode, tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status_aktif) VALUES (@nama, @tahun, @semester, @mulai, @selesai, FALSE)"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", namaPeriode)
                    cmd.Parameters.AddWithValue("@tahun", tahun)
                    cmd.Parameters.AddWithValue("@semester", semester)
                    cmd.Parameters.AddWithValue("@mulai", tglMulai.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@selesai", tglSelesai.ToString("yyyy-MM-dd"))
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MuatDaftarPeriodeSetup()
            MessageBox.Show("Sesi periode " & namaPeriode & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("Sesi periode " & namaPeriode & " sudah terdaftar. Silakan pilih barisnya lalu klik Update Sesi.", "Periode Sudah Ada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Gagal menambahkan sesi periode: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan sesi periode: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonUpdatePeriode_Click(sender As Object, e As EventArgs) Handles ButtonUpdatePeriode.Click
        If ListViewPeriode.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih sesi periode pada tabel terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim data As DataPeriodeSetup = TryCast(ListViewPeriode.SelectedItems(0).Tag, DataPeriodeSetup)
        If data Is Nothing Then Exit Sub

        Dim tahun As Integer = 0
        If Not AmbilInputTahunAjaran(tahun) Then Exit Sub

        If ComboBoxSemesterPeriode.SelectedItem Is Nothing Then
            MessageBox.Show("Silakan pilih semester (Ganjil atau Genap).", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim tglMulai As DateTime = DateTimePickerMulai.Value.Date
        Dim tglSelesai As DateTime = DateTimePickerSelesai.Value.Date

        If tglSelesai < tglMulai Then
            MessageBox.Show("Tanggal selesai tidak boleh lebih awal dari tanggal mulai.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim semester As String = ComboBoxSemesterPeriode.SelectedItem.ToString()
        Dim namaPeriode As String = tahun.ToString() & "/" & (tahun + 1).ToString() & " " & semester
        Dim query As String = "UPDATE periode_edom SET nama_periode = @nama, tahun_ajaran = @tahun, semester = @semester, tanggal_mulai = @mulai, tanggal_selesai = @selesai WHERE id = @id"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", namaPeriode)
                    cmd.Parameters.AddWithValue("@tahun", tahun)
                    cmd.Parameters.AddWithValue("@semester", semester)
                    cmd.Parameters.AddWithValue("@mulai", tglMulai.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@selesai", tglSelesai.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@id", data.Id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MuatDaftarPeriodeSetup()
            MessageBox.Show("Sesi periode " & namaPeriode & " berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui sesi periode: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonAktifkanPeriode_Click(sender As Object, e As EventArgs) Handles ButtonAktifkanPeriode.Click
        If ListViewPeriode.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih sesi periode yang ingin dibuka atau ditutup.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim data As DataPeriodeSetup = TryCast(ListViewPeriode.SelectedItems(0).Tag, DataPeriodeSetup)
        If data Is Nothing Then Exit Sub

        If Not data.StatusAktif Then
            Dim konfirmasi As DialogResult = MessageBox.Show(
                "Buka sesi pengisian EDOM untuk periode " & data.NamaPeriode & "?" & vbCrLf &
                "Sesi periode lain yang sedang aktif akan otomatis ditutup.",
                "Konfirmasi Buka Sesi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If konfirmasi <> DialogResult.Yes Then Exit Sub

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn Is Nothing Then Exit Sub

                    Using trans As MySqlTransaction = conn.BeginTransaction()
                        Try
                            Using cmdTutup As New MySqlCommand("UPDATE periode_edom SET status_aktif = FALSE", conn, trans)
                                cmdTutup.ExecuteNonQuery()
                            End Using

                            Using cmdBuka As New MySqlCommand("UPDATE periode_edom SET status_aktif = TRUE WHERE id = @id", conn, trans)
                                cmdBuka.Parameters.AddWithValue("@id", data.Id)
                                cmdBuka.ExecuteNonQuery()
                            End Using

                            trans.Commit()
                        Catch ex As Exception
                            trans.Rollback()
                            Throw
                        End Try
                    End Using
                End Using

                MuatDaftarPeriodeSetup()
                MessageBox.Show("Sesi periode " & data.NamaPeriode & " sekarang berstatus Aktif (Dibuka).", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal mengaktifkan sesi periode: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            Dim konfirmasi As DialogResult = MessageBox.Show(
                "Tutup sesi pengisian EDOM untuk periode " & data.NamaPeriode & "?",
                "Konfirmasi Tutup Sesi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If konfirmasi <> DialogResult.Yes Then Exit Sub

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn Is Nothing Then Exit Sub

                    Using cmd As New MySqlCommand("UPDATE periode_edom SET status_aktif = FALSE WHERE id = @id", conn)
                        cmd.Parameters.AddWithValue("@id", data.Id)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MuatDaftarPeriodeSetup()
                MessageBox.Show("Sesi periode " & data.NamaPeriode & " berhasil ditutup.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menutup sesi periode: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonHapusPeriode_Click(sender As Object, e As EventArgs) Handles ButtonHapusPeriode.Click
        If ListViewPeriode.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih sesi periode yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim data As DataPeriodeSetup = TryCast(ListViewPeriode.SelectedItems(0).Tag, DataPeriodeSetup)
        If data Is Nothing Then Exit Sub

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus sesi periode " & data.NamaPeriode & "?",
            "Konfirmasi Hapus Sesi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Dim jumlahPengampu As Integer = 0

                Using cmdCek As New MySqlCommand("SELECT COUNT(*) FROM pengampu WHERE id_periode = @id", conn)
                    cmdCek.Parameters.AddWithValue("@id", data.Id)
                    jumlahPengampu = Convert.ToInt32(cmdCek.ExecuteScalar())
                End Using

                If jumlahPengampu > 0 Then
                    MessageBox.Show("Sesi periode " & data.NamaPeriode & " sudah memiliki data penugasan pengampu sehingga tidak dapat dihapus. Silakan gunakan tombol Buka / Tutup Sesi.", "Tidak Dapat Dihapus", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Using cmdHapus As New MySqlCommand("DELETE FROM periode_edom WHERE id = @id", conn)
                    cmdHapus.Parameters.AddWithValue("@id", data.Id)
                    cmdHapus.ExecuteNonQuery()
                End Using
            End Using

            ResetFormPeriode()
            MuatDaftarPeriodeSetup()
            MessageBox.Show("Sesi periode berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus sesi periode: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonResetPeriode_Click(sender As Object, e As EventArgs) Handles ButtonResetPeriode.Click
        ResetFormPeriode()
    End Sub

    Private Sub ResetFormPeriode()
        ListViewPeriode.SelectedItems.Clear()
        TextBoxTahunPeriode.Text = DateTime.Now.Year.ToString()
        ComboBoxSemesterPeriode.SelectedIndex = 0
        DateTimePickerMulai.Value = DateTime.Now.Date
        DateTimePickerSelesai.Value = DateTime.Now.Date.AddMonths(1)
    End Sub

    Private Sub MuatDaftarSoalSetup()
        ListViewSoal.Items.Clear()

        Dim filterKat As String = ""

        If ComboBoxFilterSoal.SelectedItem IsNot Nothing AndAlso ComboBoxFilterSoal.SelectedIndex > 0 Then
            filterKat = ComboBoxFilterSoal.SelectedItem.ToString().ToLower()
        End If

        Dim query As String = "SELECT id, kategori, pertanyaan FROM pertanyaan WHERE aktif = TRUE "

        If Not String.IsNullOrEmpty(filterKat) Then
            query &= "AND LOWER(kategori) = @kategori "
        End If

        query &= "ORDER BY FIELD(LOWER(kategori), 'pedagogik', 'profesional', 'kepribadian', 'sosial'), id ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        If Not String.IsNullOrEmpty(filterKat) Then
                            cmd.Parameters.AddWithValue("@kategori", filterKat)
                        End If

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim idSoal As Integer = Convert.ToInt32(reader("id"))
                                Dim katMentah As String = reader("kategori").ToString().ToLower()
                                Dim katTampil As String = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(katMentah)

                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = idSoal
                                item.SubItems.Add(katTampil)
                                item.SubItems.Add(reader("pertanyaan").ToString())

                                ListViewSoal.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar instrumen pertanyaan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ComboBoxFilterSoal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxFilterSoal.SelectedIndexChanged
        If sedangMemuatSetup Then Exit Sub

        MuatDaftarSoalSetup()
    End Sub

    Private Sub ListViewSoal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewSoal.SelectedIndexChanged
        If ListViewSoal.SelectedItems.Count = 0 Then Exit Sub

        Dim item As ListViewItem = ListViewSoal.SelectedItems(0)
        ComboBoxKategoriSoal.SelectedItem = item.SubItems(1).Text
        TextBoxTeksSoal.Text = item.SubItems(2).Text
    End Sub

    Private Sub ButtonTambahSoal_Click(sender As Object, e As EventArgs) Handles ButtonTambahSoal.Click
        If ComboBoxKategoriSoal.SelectedItem Is Nothing Then
            MessageBox.Show("Silakan pilih kategori kompetensi pertanyaan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim teksSoal As String = TextBoxTeksSoal.Text.Trim()

        If String.IsNullOrWhiteSpace(teksSoal) Then
            MessageBox.Show("Teks pertanyaan kuesioner tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxTeksSoal.Focus()
            Exit Sub
        End If

        Dim kategoriDb As String = ComboBoxKategoriSoal.SelectedItem.ToString().ToLower()
        Dim query As String = "INSERT INTO pertanyaan (kategori, pertanyaan, aktif) VALUES (@kategori, @pertanyaan, TRUE)"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@kategori", kategoriDb)
                    cmd.Parameters.AddWithValue("@pertanyaan", teksSoal)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            TextBoxTeksSoal.Clear()
            MuatDaftarSoalSetup()
            MessageBox.Show("Butir pertanyaan baru berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan pertanyaan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonUpdateSoal_Click(sender As Object, e As EventArgs) Handles ButtonUpdateSoal.Click
        If ListViewSoal.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih butir pertanyaan pada tabel yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ComboBoxKategoriSoal.SelectedItem Is Nothing Then
            MessageBox.Show("Silakan pilih kategori kompetensi pertanyaan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim teksSoal As String = TextBoxTeksSoal.Text.Trim()

        If String.IsNullOrWhiteSpace(teksSoal) Then
            MessageBox.Show("Teks pertanyaan kuesioner tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxTeksSoal.Focus()
            Exit Sub
        End If

        Dim idSoal As Integer = Convert.ToInt32(ListViewSoal.SelectedItems(0).Tag)
        Dim kategoriDb As String = ComboBoxKategoriSoal.SelectedItem.ToString().ToLower()
        Dim query As String = "UPDATE pertanyaan SET kategori = @kategori, pertanyaan = @pertanyaan WHERE id = @id"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@kategori", kategoriDb)
                    cmd.Parameters.AddWithValue("@pertanyaan", teksSoal)
                    cmd.Parameters.AddWithValue("@id", idSoal)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            TextBoxTeksSoal.Clear()
            MuatDaftarSoalSetup()
            MessageBox.Show("Butir pertanyaan berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui pertanyaan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonHapusSoal_Click(sender As Object, e As EventArgs) Handles ButtonHapusSoal.Click
        If ListViewSoal.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih butir pertanyaan yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewSoal.SelectedItems(0)
        Dim idSoal As Integer = Convert.ToInt32(item.Tag)
        Dim kategoriSoal As String = item.SubItems(1).Text.ToLower()

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menonaktifkan butir pertanyaan ini dari instrumen EDOM?",
            "Konfirmasi Hapus Pertanyaan",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Dim sisaAktif As Integer = 0

                Using cmdCek As New MySqlCommand("SELECT COUNT(*) FROM pertanyaan WHERE LOWER(kategori) = @kategori AND aktif = TRUE", conn)
                    cmdCek.Parameters.AddWithValue("@kategori", kategoriSoal)
                    sisaAktif = Convert.ToInt32(cmdCek.ExecuteScalar())
                End Using

                If sisaAktif <= 1 Then
                    MessageBox.Show("Setiap kategori kompetensi wajib menyisakan minimal 1 butir pertanyaan aktif.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Using cmdHapus As New MySqlCommand("UPDATE pertanyaan SET aktif = FALSE WHERE id = @id", conn)
                    cmdHapus.Parameters.AddWithValue("@id", idSoal)
                    cmdHapus.ExecuteNonQuery()
                End Using
            End Using

            TextBoxTeksSoal.Clear()
            MuatDaftarSoalSetup()
            MessageBox.Show("Butir pertanyaan berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus pertanyaan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonResetSoal_Click(sender As Object, e As EventArgs) Handles ButtonResetSoal.Click
        ListViewSoal.SelectedItems.Clear()
        TextBoxTeksSoal.Clear()
        ComboBoxKategoriSoal.SelectedIndex = 0
        ComboBoxFilterSoal.SelectedIndex = 0
    End Sub

    Private Sub ComboBoxRekapPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxRekapPeriode.SelectedIndexChanged
        If sedangMemuatRekap Then Exit Sub

        MuatRekapitulasiEdom(False)
    End Sub

    Private Sub ButtonHitungRekap_Click(sender As Object, e As EventArgs) Handles ButtonHitungRekap.Click
        MuatRekapitulasiEdom(True)
    End Sub

    Private Sub ButtonCariRekap_Click(sender As Object, e As EventArgs) Handles ButtonCariRekap.Click
        RenderTabelRekap()
    End Sub

    Private Sub MuatRekapitulasiEdom(simpanKeDatabase As Boolean)
        ListViewRekap.Items.Clear()
        cacheRekapDosen.Clear()

        Dim itemPeriode As PilihanPeriodeItem = TryCast(ComboBoxRekapPeriode.SelectedItem, PilihanPeriodeItem)
        If itemPeriode Is Nothing Then Exit Sub

        Dim query As String = "SELECT u.id AS id_dosen, u.username AS nip, u.nama AS nama_dosen, " &
                              "COUNT(DISTINCT p.id) AS jml_kelas, " &
                              "COALESCE(SUM(sub_pk.jml_resp), 0) AS jml_responden, " &
                              "COALESCE(SUM(sub_j.tot_ped), 0) AS tot_ped, " &
                              "COALESCE(SUM(sub_j.jml_ped), 0) AS jml_ped, " &
                              "COALESCE(SUM(sub_j.tot_prof), 0) AS tot_prof, " &
                              "COALESCE(SUM(sub_j.jml_prof), 0) AS jml_prof, " &
                              "COALESCE(SUM(sub_j.tot_kep), 0) AS tot_kep, " &
                              "COALESCE(SUM(sub_j.jml_kep), 0) AS jml_kep, " &
                              "COALESCE(SUM(sub_j.tot_sos), 0) AS tot_sos, " &
                              "COALESCE(SUM(sub_j.jml_sos), 0) AS jml_sos " &
                              "FROM users u " &
                              "LEFT JOIN pengampu p ON p.id_dosen = u.id AND p.id_periode = @idPeriode AND p.aktif = TRUE " &
                              "LEFT JOIN (SELECT id_pengampu, COUNT(*) AS jml_resp FROM pengisian_kuesioner GROUP BY id_pengampu) sub_pk ON sub_pk.id_pengampu = p.id " &
                              "LEFT JOIN ( " &
                              "    SELECT j.id_pengampu, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'pedagogik' THEN j.nilai ELSE 0 END) AS tot_ped, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'pedagogik' THEN 1 ELSE 0 END) AS jml_ped, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'profesional' THEN j.nilai ELSE 0 END) AS tot_prof, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'profesional' THEN 1 ELSE 0 END) AS jml_prof, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'kepribadian' THEN j.nilai ELSE 0 END) AS tot_kep, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'kepribadian' THEN 1 ELSE 0 END) AS jml_kep, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'sosial' THEN j.nilai ELSE 0 END) AS tot_sos, " &
                              "           SUM(CASE WHEN LOWER(pt.kategori) = 'sosial' THEN 1 ELSE 0 END) AS jml_sos " &
                              "    FROM jawaban j JOIN pertanyaan pt ON j.id_pertanyaan = pt.id " &
                              "    GROUP BY j.id_pengampu " &
                              ") sub_j ON sub_j.id_pengampu = p.id " &
                              "WHERE u.role = 'dosen' AND u.aktif = TRUE " &
                              "GROUP BY u.id, u.username, u.nama " &
                              "ORDER BY u.nama ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idPeriode", itemPeriode.Id)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim rekap As New DataRekapDosen()
                            rekap.IdDosen = Convert.ToInt32(reader("id_dosen"))
                            rekap.Nip = reader("nip").ToString()
                            rekap.NamaDosen = reader("nama_dosen").ToString()
                            rekap.JumlahKelas = Convert.ToInt32(reader("jml_kelas"))
                            rekap.JumlahResponden = Convert.ToInt32(reader("jml_responden"))

                            Dim inp As New InputKategoriFuzzy()
                            inp.TotPed = Convert.ToDouble(reader("tot_ped"))
                            inp.JmlPed = Convert.ToInt32(reader("jml_ped"))
                            inp.TotProf = Convert.ToDouble(reader("tot_prof"))
                            inp.JmlProf = Convert.ToInt32(reader("jml_prof"))
                            inp.TotKep = Convert.ToDouble(reader("tot_kep"))
                            inp.JmlKep = Convert.ToInt32(reader("jml_kep"))
                            inp.TotSos = Convert.ToDouble(reader("tot_sos"))
                            inp.JmlSos = Convert.ToInt32(reader("jml_sos"))
                            rekap.InputFuzzy = inp

                            cacheRekapDosen.Add(rekap)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data rekapitulasi dosen: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        Dim batchInput As New List(Of InputKategoriFuzzy)()
        Dim mapIndeks As New Dictionary(Of Integer, Integer)()

        For i As Integer = 0 To cacheRekapDosen.Count - 1
            Dim r As DataRekapDosen = cacheRekapDosen(i)
            Dim adaJawaban As Boolean = (r.InputFuzzy.JmlPed > 0 OrElse r.InputFuzzy.JmlProf > 0 OrElse r.InputFuzzy.JmlKep > 0 OrElse r.InputFuzzy.JmlSos > 0)

            If adaJawaban Then
                mapIndeks(i) = batchInput.Count
                batchInput.Add(r.InputFuzzy)
            End If
        Next

        If batchInput.Count > 0 Then
            Try
                Dim hasilBatch As List(Of HasilEvaluasiFuzzy) = FuzzyHelper.HitungBatchFuzzy(batchInput)

                For Each kvp In mapIndeks
                    If kvp.Value < hasilBatch.Count Then
                        cacheRekapDosen(kvp.Key).HasilFuzzy = hasilBatch(kvp.Value)
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show("Gagal mengeksekusi perhitungan Fuzzy Sugeno Python: " & ex.Message, "Kesalahan Fuzzy Engine", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End If

        If simpanKeDatabase Then
            SimpanHasilFuzzyKeDatabase(itemPeriode.Id)
        End If

        RenderTabelRekap()
    End Sub

    Private Sub SimpanHasilFuzzyKeDatabase(idPeriode As Integer)
        Dim jumlahDisimpan As Integer = 0
        Dim queryUpsert As String = "INSERT INTO hasil_fuzzy_dosen (id_dosen, id_periode, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, skor_akhir_fuzzy, predikat, rekomendasi) " &
                                    "VALUES (@idDosen, @idPeriode, @ped, @prof, @kep, @sos, @akhir, @predikat, @rekomendasi) " &
                                    "ON DUPLICATE KEY UPDATE " &
                                    "skor_pedagogik = VALUES(skor_pedagogik), " &
                                    "skor_profesional = VALUES(skor_profesional), " &
                                    "skor_kepribadian = VALUES(skor_kepribadian), " &
                                    "skor_sosial = VALUES(skor_sosial), " &
                                    "skor_akhir_fuzzy = VALUES(skor_akhir_fuzzy), " &
                                    "predikat = VALUES(predikat), " &
                                    "rekomendasi = VALUES(rekomendasi)"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using trans As MySqlTransaction = conn.BeginTransaction()
                    Try
                        For Each r As DataRekapDosen In cacheRekapDosen
                            If r.HasilFuzzy Is Nothing Then Continue For

                            Using cmd As New MySqlCommand(queryUpsert, conn, trans)
                                cmd.Parameters.AddWithValue("@idDosen", r.IdDosen)
                                cmd.Parameters.AddWithValue("@idPeriode", idPeriode)
                                cmd.Parameters.AddWithValue("@ped", r.HasilFuzzy.Pedagogik)
                                cmd.Parameters.AddWithValue("@prof", r.HasilFuzzy.Profesional)
                                cmd.Parameters.AddWithValue("@kep", r.HasilFuzzy.Kepribadian)
                                cmd.Parameters.AddWithValue("@sos", r.HasilFuzzy.Sosial)
                                cmd.Parameters.AddWithValue("@akhir", r.HasilFuzzy.SkorAkhir)
                                cmd.Parameters.AddWithValue("@predikat", r.HasilFuzzy.Predikat)
                                cmd.Parameters.AddWithValue("@rekomendasi", r.HasilFuzzy.Rekomendasi)
                                cmd.ExecuteNonQuery()
                                jumlahDisimpan += 1
                            End Using
                        Next

                        trans.Commit()
                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            MessageBox.Show("Rekapitulasi evaluasi Fuzzy Sugeno berhasil dihitung dan disimpan untuk " & jumlahDisimpan.ToString() & " dosen.", "Informasi Rekapitulasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan rekapitulasi ke database: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RenderTabelRekap()
        ListViewRekap.Items.Clear()
        Dim keyword As String = TextBoxCariRekap.Text.Trim().ToLower()
        Dim nomor As Integer = 1

        For Each r As DataRekapDosen In cacheRekapDosen
            If Not String.IsNullOrEmpty(keyword) Then
                If Not (r.Nip.ToLower().Contains(keyword) OrElse r.NamaDosen.ToLower().Contains(keyword)) Then
                    Continue For
                End If
            End If

            Dim item As New ListViewItem(nomor.ToString())
            item.UseItemStyleForSubItems = False
            item.Tag = r
            item.SubItems.Add(r.Nip)
            item.SubItems.Add(r.NamaDosen)
            item.SubItems.Add(r.JumlahKelas.ToString())
            item.SubItems.Add(r.JumlahResponden.ToString())

            If r.HasilFuzzy IsNot Nothing Then
                item.SubItems.Add(r.HasilFuzzy.Pedagogik.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(r.HasilFuzzy.Profesional.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(r.HasilFuzzy.Kepribadian.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(r.HasilFuzzy.Sosial.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(r.HasilFuzzy.SkorAkhir.ToString("0.00", CultureInfo.InvariantCulture))

                Dim subPred As New ListViewItem.ListViewSubItem(item, r.HasilFuzzy.Predikat)
                subPred.ForeColor = WarnaPredikatRekap(r.HasilFuzzy.Predikat)
                item.SubItems.Add(subPred)
            Else
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")

                Dim subKosong As New ListViewItem.ListViewSubItem(item, "Belum Dinilai")
                subKosong.ForeColor = Color.DimGray
                item.SubItems.Add(subKosong)
            End If

            ListViewRekap.Items.Add(item)
            nomor += 1
        Next
    End Sub

    Private Function WarnaPredikatRekap(predikat As String) As Color
        Select Case predikat
            Case "Apresiasi"
                Return Color.DarkGreen
            Case "Pertahankan"
                Return Color.Teal
            Case "Evaluasi"
                Return Color.Crimson
            Case Else
                Return Color.DimGray
        End Select
    End Function

    Private Sub BukaPopupDetailDosen()
        If ListViewRekap.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih salah satu baris dosen pada tabel rekapitulasi terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim itemPeriode As PilihanPeriodeItem = TryCast(ComboBoxRekapPeriode.SelectedItem, PilihanPeriodeItem)
        Dim idPeriode As Integer = If(itemPeriode IsNot Nothing, itemPeriode.Id, 0)
        Dim data As DataRekapDosen = TryCast(ListViewRekap.SelectedItems(0).Tag, DataRekapDosen)

        If data Is Nothing Then Exit Sub

        Dim formDetailDosen As New Dosen(data.IdDosen, data.NamaDosen, data.Nip, idPeriode)
        formDetailDosen.ShowDialog(Me)
    End Sub

    Private Sub ButtonDetailRekap_Click(sender As Object, e As EventArgs) Handles ButtonDetailRekap.Click
        BukaPopupDetailDosen()
    End Sub

    Private Sub ListViewRekap_DoubleClick(sender As Object, e As EventArgs) Handles ListViewRekap.DoubleClick
        If ListViewRekap.SelectedItems.Count > 0 Then
            BukaPopupDetailDosen()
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

    Private Sub PanduanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PanduanToolStripMenuItem.Click
        MessageBox.Show("1. Kelola data mahasiswa, kelas, penugasan mata kuliah, dan dosen pada tab master." & vbCrLf &
                        "2. Buka atau tutup sesi periode serta kelola soal kuesioner pada tab Setup EDOM." & vbCrLf &
                        "3. Lihat hasil perhitungan Fuzzy Sugeno dan klik dua kali baris dosen pada tab Rekapitulasi EDOM untuk rincian per kelas.",
                        "Panduan Administrator", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub AboutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem1.Click
        MessageBox.Show("Sistem Evaluasi Dosen Oleh Mahasiswa (EDOM)" & vbCrLf &
                        "Metode: Logika Fuzzy Sugeno (81 Aturan - Python Engine)" & vbCrLf &
                        "Jurusan Teknik Informatika dan Komputer - PNJ",
                        "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
