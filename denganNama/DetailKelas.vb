Imports MySql.Data.MySqlClient

Public Class DetailKelas

    Public Property SelectedIdKelas As Integer = 0

    Public Property SelectedNamaKelas As String = "TI - 3A"

    Public Property SelectedProdi As String = "Sarjana Terapan Teknik Informatika"

    Public Property SelectedAngkatan As Integer = 2024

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

        MuatPilihanDropdown()
        MuatDataMahasiswa()
        MuatDataPengampu()
    End Sub

    Private Sub MuatPilihanDropdown()
        ComboBoxMatkul.Items.Clear()
        ComboBoxDosen.Items.Clear()
        ComboBoxPeriode.Items.Clear()
        ComboBoxFilterSemester.Items.Clear()

        ComboBoxMatkul.Items.AddRange(New Object() {"Kecerdasan Buatan (TIK201)", "Pemrograman Visual Lanjut (TIK202)", "Basis Data Lanjut (TIK203)", "Etika Profesi (TIK204)", "Jaringan Komputer (TIK205)"})
        ComboBoxDosen.Items.AddRange(New Object() {"Dr. Eng. Ir. Budi Santoso, M.Kom.", "Ir. Siti Rahmawati, M.T.", "Ferry Irwandi, S.Uki.", "Drs. Joko Widodo, M.T.", "Skeletonayla, S.Ke, L.E., T.On"})
        ComboBoxPeriode.Items.AddRange(New Object() {"2025/2026 Ganjil", "2025/2026 Genap", "2024/2025 Ganjil", "2024/2025 Genap"})

        ComboBoxFilterSemester.Items.Add("[Semua Semester]")
        ComboBoxFilterSemester.Items.AddRange(New Object() {"2025/2026 Ganjil", "2025/2026 Genap", "2024/2025 Ganjil", "2024/2025 Genap"})

        If ComboBoxMatkul.Items.Count > 0 Then ComboBoxMatkul.SelectedIndex = 0
        If ComboBoxDosen.Items.Count > 0 Then ComboBoxDosen.SelectedIndex = 0
        If ComboBoxPeriode.Items.Count > 0 Then ComboBoxPeriode.SelectedIndex = 0
        ComboBoxFilterSemester.SelectedIndex = 0
    End Sub

    Private Sub MuatDataMahasiswa()
        ListViewMhs.Items.Clear()

        Dim query As String = "SELECT id, username, nama, aktif FROM users WHERE role = 'mahasiswa' AND (id_kelas = @id_kelas OR @id_kelas = 0) ORDER BY username ASC"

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

        If ListViewMhs.Items.Count = 0 Then
            TambahItemMhsContoh("1", "2307411001", "Farhan Ibra Andhika", "Aktif", 1)
            TambahItemMhsContoh("2", "2307411002", "M. Abdul Raziq Siddiq", "Aktif", 2)
            TambahItemMhsContoh("3", "2307411003", "Nadhif Athallah", "Aktif", 3)
            TambahItemMhsContoh("4", "2307411004", "Skeletonayla", "Aktif", 4)
        End If

        LabelTotalMahasiswa.Text = "Total Mahasiswa: " & ListViewMhs.Items.Count.ToString() & " Terdaftar"
    End Sub

    Private Sub TambahItemMhsContoh(no As String, nim As String, nama As String, status As String, id As Integer)
        Dim item As New ListViewItem(no)
        item.Tag = id
        item.SubItems.Add(nim)
        item.SubItems.Add(nama)
        item.SubItems.Add(status)
        ListViewMhs.Items.Add(item)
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

        If ListViewPengampu.Items.Count = 0 Then
            TambahItemPengampuContoh("1", "TIK201", "Kecerdasan Buatan", "3", "Dr. Eng. Ir. Budi Santoso, M.Kom.", "2025/2026 Ganjil", 1)
            TambahItemPengampuContoh("2", "TIK202", "Pemrograman Visual Lanjut", "3", "Ir. Siti Rahmawati, M.T.", "2025/2026 Ganjil", 2)
            TambahItemPengampuContoh("3", "TIK203", "Basis Data Lanjut", "3", "Ferry Irwandi, S.Uki.", "2025/2026 Ganjil", 3)
            TambahItemPengampuContoh("4", "TIK204", "Etika Profesi", "2", "Drs. Joko Widodo, M.T.", "2025/2026 Genap", 4)
            TambahItemPengampuContoh("5", "TIK205", "Jaringan Komputer", "3", "Skeletonayla, S.Ke, L.E., T.On", "2024/2025 Ganjil", 5)
        End If

        TerapkanFilterSemester()
    End Sub

    Private Sub TambahItemPengampuContoh(no As String, kode As String, nama As String, sks As String, dosen As String, periode As String, id As Integer)
        Dim item As New ListViewItem(no)
        item.Tag = id
        item.SubItems.Add(kode)
        item.SubItems.Add(nama)
        item.SubItems.Add(sks)
        item.SubItems.Add(dosen)
        item.SubItems.Add(periode)
        ListViewPengampu.Items.Add(item)
    End Sub

    Private Sub ComboBoxFilterSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxFilterSemester.SelectedIndexChanged
        TerapkanFilterSemester()
    End Sub

    Private Sub ButtonResetFilter_Click(sender As Object, e As EventArgs) Handles ButtonResetFilter.Click
        ComboBoxFilterSemester.SelectedIndex = 0
    End Sub

    Private Sub TerapkanFilterSemester()
        Dim periodeDipilih As String = ComboBoxFilterSemester.SelectedItem.ToString()

        If periodeDipilih = "[Semua Semester]" Then
            MuatDataPengampuUlang()
            Exit Sub
        End If

        MuatDataPengampuUlang()

        For i As Integer = ListViewPengampu.Items.Count - 1 To 0 Step -1
            Dim periodeItem As String = ListViewPengampu.Items(i).SubItems(5).Text

            If Not periodeItem.Equals(periodeDipilih, StringComparison.OrdinalIgnoreCase) Then
                ListViewPengampu.Items.RemoveAt(i)
            End If
        Next
    End Sub

    Private Sub MuatDataPengampuUlang()
        ListViewPengampu.Items.Clear()

        TambahItemPengampuContoh("1", "TIK201", "Kecerdasan Buatan", "3", "Dr. Eng. Ir. Budi Santoso, M.Kom.", "2025/2026 Ganjil", 1)
        TambahItemPengampuContoh("2", "TIK202", "Pemrograman Visual Lanjut", "3", "Ir. Siti Rahmawati, M.T.", "2025/2026 Ganjil", 2)
        TambahItemPengampuContoh("3", "TIK203", "Basis Data Lanjut", "3", "Ferry Irwandi, S.Uki.", "2025/2026 Ganjil", 3)
        TambahItemPengampuContoh("4", "TIK204", "Etika Profesi", "2", "Drs. Joko Widodo, M.T.", "2025/2026 Genap", 4)
        TambahItemPengampuContoh("5", "TIK205", "Jaringan Komputer", "3", "Skeletonayla, S.Ke, L.E., T.On", "2024/2025 Ganjil", 5)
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
        MessageBox.Show("Membuka formulir tambah mahasiswa baru untuk kelas " & SelectedNamaKelas & ".", "Tambah Mahasiswa", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonEditMhs_Click(sender As Object, e As EventArgs) Handles ButtonEditMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin diedit terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim namaMhs As String = ListViewMhs.SelectedItems(0).SubItems(2).Text
        MessageBox.Show("Membuka formulir edit data mahasiswa: " & namaMhs, "Edit Mahasiswa", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonHapusMhs_Click(sender As Object, e As EventArgs) Handles ButtonHapusMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim namaMhs As String = ListViewMhs.SelectedItems(0).SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus mahasiswa " & namaMhs & " dari kelas " & SelectedNamaKelas & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            ListViewMhs.Items.Remove(ListViewMhs.SelectedItems(0))
            LabelTotalMahasiswa.Text = "Total Mahasiswa: " & ListViewMhs.Items.Count.ToString() & " Terdaftar"
            MessageBox.Show("Mahasiswa berhasil dihapus dari kelas.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ButtonSimpanPengampu_Click(sender As Object, e As EventArgs) Handles ButtonSimpanPengampu.Click
        If ComboBoxMatkul.SelectedIndex < 0 OrElse ComboBoxDosen.SelectedIndex < 0 Then
            MessageBox.Show("Silakan pilih mata kuliah dan dosen pengampu terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim matkulDipilih As String = ComboBoxMatkul.SelectedItem.ToString()
        Dim dosenDipilih As String = ComboBoxDosen.SelectedItem.ToString()
        Dim periodeDipilih As String = ComboBoxPeriode.SelectedItem.ToString()
        Dim nomorBaru As Integer = ListViewPengampu.Items.Count + 1

        TambahItemPengampuContoh(nomorBaru.ToString(), "TIK" & (200 + nomorBaru).ToString(), matkulDipilih, "3", dosenDipilih, periodeDipilih, nomorBaru)
        MessageBox.Show("Penugasan dosen pengampu untuk " & matkulDipilih & " berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonHapusPengampu_Click(sender As Object, e As EventArgs) Handles ButtonHapusPengampu.Click
        If ListViewPengampu.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris penugasan yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim matkul As String = ListViewPengampu.SelectedItems(0).SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus penugasan untuk " & matkul & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            ListViewPengampu.Items.Remove(ListViewPengampu.SelectedItems(0))
            MessageBox.Show("Penugasan pengampu berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class
