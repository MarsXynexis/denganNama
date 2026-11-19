Imports MySql.Data.MySqlClient

Public Class DetailKelas

    Private Class PilihanItem
        Public Property Id As Integer
        Public Property Teks As String

        Public Sub New(idItem As Integer, teksItem As String)
            Id = idItem
            Teks = teksItem
        End Sub

        Public Overrides Function ToString() As String
            Return Teks
        End Function
    End Class

    Public Property SelectedIdKelas As Integer = 0

    Public Property SelectedNamaKelas As String = ""

    Public Property SelectedProdi As String = ""

    Public Property SelectedAngkatan As Integer = 2025

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(idKelas As Integer, namaKelas As String, prodi As String, angkatan As Integer)
        InitializeComponent()
        SelectedIdKelas = idKelas
        SelectedNamaKelas = namaKelas
        SelectedProdi = prodi
        SelectedAngkatan = angkatan
    End Sub

    Private Sub DetailKelas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Detail Kelas - " & SelectedNamaKelas
        LabelNamaKelas.Text = "Kelas: " & SelectedNamaKelas
        LabelProdi.Text = "Program Studi: " & SelectedProdi
        LabelAngkatan.Text = "Angkatan: " & SelectedAngkatan.ToString()

        ListViewMhs.FullRowSelect = True
        ListViewMhs.GridLines = True
        ListViewPengampu.FullRowSelect = True
        ListViewPengampu.GridLines = True

        MuatPilihanDropdown()
        MuatDataMahasiswa()
        MuatDataPengampu()
    End Sub

    Private Sub MuatPilihanDropdown()
        ComboBoxMatkul.Items.Clear()
        ComboBoxDosen.Items.Clear()
        ComboBoxPeriode.Items.Clear()
        ComboBoxFilterSemester.Items.Clear()

        ComboBoxFilterSemester.Items.Add("[Semua Semester]")

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Dim queryMatkul As String = "SELECT id, kode_matkul, nama_matkul, sks FROM matkul WHERE aktif = TRUE ORDER BY nama_matkul ASC"
                    Using cmdMatkul As New MySqlCommand(queryMatkul, conn)
                        Using reader As MySqlDataReader = cmdMatkul.ExecuteReader()
                            While reader.Read()
                                Dim display As String = reader("nama_matkul").ToString() & " (" & reader("kode_matkul").ToString() & " - " & reader("sks").ToString() & " SKS)"
                                ComboBoxMatkul.Items.Add(New PilihanItem(Convert.ToInt32(reader("id")), display))
                            End While
                        End Using
                    End Using

                    Dim queryDosen As String = "SELECT id, nama, username FROM users WHERE role = 'dosen' AND aktif = TRUE ORDER BY nama ASC"
                    Using cmdDosen As New MySqlCommand(queryDosen, conn)
                        Using reader As MySqlDataReader = cmdDosen.ExecuteReader()
                            While reader.Read()
                                ComboBoxDosen.Items.Add(New PilihanItem(Convert.ToInt32(reader("id")), reader("nama").ToString()))
                            End While
                        End Using
                    End Using

                    Dim queryPeriode As String = "SELECT id, nama_periode FROM periode_edom ORDER BY id DESC"
                    Using cmdPeriode As New MySqlCommand(queryPeriode, conn)
                        Using reader As MySqlDataReader = cmdPeriode.ExecuteReader()
                            While reader.Read()
                                Dim namaPeriode As String = reader("nama_periode").ToString()
                                ComboBoxPeriode.Items.Add(New PilihanItem(Convert.ToInt32(reader("id")), namaPeriode))
                                ComboBoxFilterSemester.Items.Add(namaPeriode)
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar pilihan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        If ComboBoxMatkul.Items.Count > 0 Then ComboBoxMatkul.SelectedIndex = 0
        If ComboBoxDosen.Items.Count > 0 Then ComboBoxDosen.SelectedIndex = 0
        If ComboBoxPeriode.Items.Count > 0 Then ComboBoxPeriode.SelectedIndex = 0
        ComboBoxFilterSemester.SelectedIndex = 0
    End Sub

    Private Sub MuatDataMahasiswa()
        ListViewMhs.Items.Clear()

        Dim query As String = "SELECT id, username, nama, aktif FROM users WHERE role = 'mahasiswa' AND id_kelas = @id_kelas AND aktif = TRUE ORDER BY username ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_kelas", SelectedIdKelas)

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim statusAkun As String = If(Convert.ToBoolean(reader("aktif")), "Aktif", "Non-Aktif")
                                Dim nim As String = reader("username").ToString()
                                Dim nama As String = reader("nama").ToString()

                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = Convert.ToInt32(reader("id"))
                                item.SubItems.Add(nim)
                                item.SubItems.Add(nama)
                                item.SubItems.Add(statusAkun)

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

        LabelTotalMahasiswa.Text = "Total Mahasiswa: " & ListViewMhs.Items.Count.ToString() & " Terdaftar"
    End Sub

    Private Sub MuatDataPengampu()
        ListViewPengampu.Items.Clear()

        Dim query As String = "SELECT p.id, m.kode_matkul, m.nama_matkul, m.sks, u.nama AS nama_dosen, pe.nama_periode " &
                              "FROM pengampu p " &
                              "JOIN matkul m ON p.id_matkul = m.id " &
                              "JOIN users u ON p.id_dosen = u.id " &
                              "JOIN periode_edom pe ON p.id_periode = pe.id " &
                              "WHERE p.id_kelas = @id_kelas AND p.aktif = TRUE " &
                              "ORDER BY m.nama_matkul ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_kelas", SelectedIdKelas)

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = Convert.ToInt32(reader("id"))
                                item.SubItems.Add(reader("kode_matkul").ToString())
                                item.SubItems.Add(reader("nama_matkul").ToString())
                                item.SubItems.Add(reader("sks").ToString())
                                item.SubItems.Add(reader("nama_dosen").ToString())
                                item.SubItems.Add(reader("nama_periode").ToString())

                                ListViewPengampu.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data penugasan pengampu: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        TerapkanFilterSemester()
    End Sub

    Private Sub ComboBoxFilterSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxFilterSemester.SelectedIndexChanged
        TerapkanFilterSemester()
    End Sub

    Private Sub ButtonResetFilter_Click(sender As Object, e As EventArgs) Handles ButtonResetFilter.Click
        ComboBoxFilterSemester.SelectedIndex = 0
    End Sub

    Private Sub TerapkanFilterSemester()
        If ComboBoxFilterSemester.SelectedItem Is Nothing Then Exit Sub

        Dim periodeDipilih As String = ComboBoxFilterSemester.SelectedItem.ToString()

        If periodeDipilih = "[Semua Semester]" Then Exit Sub

        For i As Integer = ListViewPengampu.Items.Count - 1 To 0 Step -1
            Dim periodeItem As String = ListViewPengampu.Items(i).SubItems(5).Text

            If Not periodeItem.Equals(periodeDipilih, StringComparison.OrdinalIgnoreCase) Then
                ListViewPengampu.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub ButtonTutup_Click(sender As Object, e As EventArgs) Handles ButtonTutup.Click
        Me.Close()
    End Sub

    Private Sub ButtonRefreshMhs_Click(sender As Object, e As EventArgs) Handles ButtonRefreshMhs.Click
        TextBoxCariMhs.Clear()
        MuatDataMahasiswa()
    End Sub

    Private Sub ButtonCariMhs_Click(sender As Object, e As EventArgs) Handles ButtonCariMhs.Click
        Dim keyword As String = TextBoxCariMhs.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDataMahasiswa()
            Exit Sub
        End If

        For i As Integer = ListViewMhs.Items.Count - 1 To 0 Step -1
            Dim item As ListViewItem = ListViewMhs.Items(i)
            Dim nim As String = item.SubItems(1).Text.ToLower()
            Dim nama As String = item.SubItems(2).Text.ToLower()

            If Not (nim.Contains(keyword) OrElse nama.Contains(keyword)) Then
                ListViewMhs.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub ButtonTambahMhs_Click(sender As Object, e As EventArgs) Handles ButtonTambahMhs.Click
        Dim nim As String = InputBox("Masukkan NIM Mahasiswa:", "Tambah Mahasiswa ke Kelas", "")
        If String.IsNullOrWhiteSpace(nim) Then Exit Sub

        Dim nama As String = InputBox("Masukkan Nama Mahasiswa:", "Tambah Mahasiswa ke Kelas", "")
        If String.IsNullOrWhiteSpace(nama) Then Exit Sub

        Dim queryCek As String = "SELECT id FROM users WHERE username = @nim LIMIT 1"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Dim idUser As Object = Nothing

                    Using cmdCek As New MySqlCommand(queryCek, conn)
                        cmdCek.Parameters.AddWithValue("@nim", nim.Trim())
                        idUser = cmdCek.ExecuteScalar()
                    End Using

                    If idUser IsNot Nothing Then
                        Dim queryUpdate As String = "UPDATE users SET id_kelas = @id_kelas, aktif = TRUE WHERE id = @id"
                        Using cmdUpd As New MySqlCommand(queryUpdate, conn)
                            cmdUpd.Parameters.AddWithValue("@id_kelas", SelectedIdKelas)
                            cmdUpd.Parameters.AddWithValue("@id", Convert.ToInt32(idUser))
                            cmdUpd.ExecuteNonQuery()
                        End Using
                    Else
                        Dim queryInsert As String = "INSERT INTO users (username, password, nama, role, id_kelas, aktif) VALUES (@nim, SHA2('mhs', 256), @nama, 'mahasiswa', @id_kelas, TRUE)"
                        Using cmdIns As New MySqlCommand(queryInsert, conn)
                            cmdIns.Parameters.AddWithValue("@nim", nim.Trim())
                            cmdIns.Parameters.AddWithValue("@nama", nama.Trim())
                            cmdIns.Parameters.AddWithValue("@id_kelas", SelectedIdKelas)
                            cmdIns.ExecuteNonQuery()
                        End Using
                    End If
                End If
            End Using

            MuatDataMahasiswa()
            MessageBox.Show("Mahasiswa " & nama.Trim() & " berhasil dimasukkan ke kelas " & SelectedNamaKelas & ".", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan mahasiswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonEditMhs_Click(sender As Object, e As EventArgs) Handles ButtonEditMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin diedit terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idMhs As Integer = Convert.ToInt32(ListViewMhs.SelectedItems(0).Tag)
        Dim namaLama As String = ListViewMhs.SelectedItems(0).SubItems(2).Text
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

            MuatDataMahasiswa()
            MessageBox.Show("Nama mahasiswa berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui data mahasiswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonHapusMhs_Click(sender As Object, e As EventArgs) Handles ButtonHapusMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idMhs As Integer = Convert.ToInt32(ListViewMhs.SelectedItems(0).Tag)
        Dim namaMhs As String = ListViewMhs.SelectedItems(0).SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin mengeluarkan mahasiswa " & namaMhs & " dari kelas " & SelectedNamaKelas & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim query As String = "UPDATE users SET id_kelas = NULL WHERE id = @id"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id", idMhs)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MuatDataMahasiswa()
                MessageBox.Show("Mahasiswa berhasil dikeluarkan dari kelas.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus mahasiswa dari kelas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonSimpanPengampu_Click(sender As Object, e As EventArgs) Handles ButtonSimpanPengampu.Click
        Dim itemMatkul As PilihanItem = TryCast(ComboBoxMatkul.SelectedItem, PilihanItem)
        Dim itemDosen As PilihanItem = TryCast(ComboBoxDosen.SelectedItem, PilihanItem)
        Dim itemPeriode As PilihanItem = TryCast(ComboBoxPeriode.SelectedItem, PilihanItem)

        If itemMatkul Is Nothing OrElse itemDosen Is Nothing OrElse itemPeriode Is Nothing Then
            MessageBox.Show("Silakan lengkapi pilihan mata kuliah, dosen, dan periode terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim query As String = "INSERT INTO pengampu (id_kelas, id_matkul, id_dosen, id_periode, aktif) VALUES (@id_kelas, @id_matkul, @id_dosen, @id_periode, TRUE) ON DUPLICATE KEY UPDATE aktif = TRUE"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_kelas", SelectedIdKelas)
                        cmd.Parameters.AddWithValue("@id_matkul", itemMatkul.Id)
                        cmd.Parameters.AddWithValue("@id_dosen", itemDosen.Id)
                        cmd.Parameters.AddWithValue("@id_periode", itemPeriode.Id)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MuatDataPengampu()
            MessageBox.Show("Penugasan pengampu berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan penugasan pengampu: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonHapusPengampu_Click(sender As Object, e As EventArgs) Handles ButtonHapusPengampu.Click
        If ListViewPengampu.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris penugasan yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idPengampu As Integer = Convert.ToInt32(ListViewPengampu.SelectedItems(0).Tag)
        Dim namaMatkul As String = ListViewPengampu.SelectedItems(0).SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus penugasan untuk " & namaMatkul & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim query As String = "UPDATE pengampu SET aktif = FALSE WHERE id = @id"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@id", idPengampu)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

                MuatDataPengampu()
                MessageBox.Show("Penugasan pengampu berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus penugasan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonTambahMatkul_Click(sender As Object, e As EventArgs) Handles ButtonTambahMatkul.Click
        Dim kodeMk As String = InputBox("Masukkan Kode Mata Kuliah (contoh: TIK401):", "Tambah Mata Kuliah Baru", "")
        If String.IsNullOrWhiteSpace(kodeMk) Then Exit Sub

        Dim namaMk As String = InputBox("Masukkan Nama Mata Kuliah:", "Tambah Mata Kuliah Baru", "")
        If String.IsNullOrWhiteSpace(namaMk) Then Exit Sub

        Dim sksInput As String = InputBox("Masukkan Bobot SKS (1 - 6):", "Tambah Mata Kuliah Baru", "3")
        If String.IsNullOrWhiteSpace(sksInput) Then Exit Sub

        Dim jumlahSks As Integer = 3
        If Not Integer.TryParse(sksInput.Trim(), jumlahSks) OrElse jumlahSks < 1 OrElse jumlahSks > 6 Then
            MessageBox.Show("Bobot SKS harus berupa angka antara 1 sampai 6.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim query As String = "INSERT INTO matkul (kode_matkul, nama_matkul, sks, aktif) VALUES (@kode, @nama, @sks, TRUE) ON DUPLICATE KEY UPDATE nama_matkul = VALUES(nama_matkul), sks = VALUES(sks), aktif = TRUE"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@kode", kodeMk.Trim().ToUpper())
                    cmd.Parameters.AddWithValue("@nama", namaMk.Trim())
                    cmd.Parameters.AddWithValue("@sks", jumlahSks)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MuatPilihanDropdown()

            For i As Integer = 0 To ComboBoxMatkul.Items.Count - 1
                If ComboBoxMatkul.Items(i).ToString().Contains(kodeMk.Trim().ToUpper()) Then
                    ComboBoxMatkul.SelectedIndex = i
                    Exit For
                End If
            Next

            MessageBox.Show("Mata kuliah " & namaMk.Trim() & " berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan mata kuliah: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class