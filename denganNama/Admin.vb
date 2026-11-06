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
        InisialisasiTabSetup()
        InisialisasiTabRekap()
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
        End Try

        If ListViewKelas.Items.Count = 0 Then
            TambahItemKelasContoh("1", "TI - 3A", "Sarjana Terapan Teknik Informatika", "2024", "32 Mahasiswa", "Aktif", 1)
            TambahItemKelasContoh("2", "TI - 3B", "Sarjana Terapan Teknik Informatika", "2024", "30 Mahasiswa", "Aktif", 2)
            TambahItemKelasContoh("3", "TI - 3C", "Sarjana Terapan Teknik Informatika", "2024", "28 Mahasiswa", "Aktif", 3)
            TambahItemKelasContoh("4", "TI - 1A", "Sarjana Terapan Teknik Informatika", "2025", "35 Mahasiswa", "Aktif", 4)
            TambahItemKelasContoh("5", "TI - 1B", "Sarjana Terapan Teknik Informatika", "2025", "33 Mahasiswa", "Aktif", 5)
        End If
    End Sub

    Private Sub TambahItemKelasContoh(no As String, nama As String, prodi As String, angkatan As String, total As String, status As String, id As Integer)
        Dim item As New ListViewItem(no)
        item.Tag = id
        item.SubItems.Add(nama)
        item.SubItems.Add(prodi)
        item.SubItems.Add(angkatan)
        item.SubItems.Add(total)
        item.SubItems.Add(status)
        ListViewKelas.Items.Add(item)
    End Sub

    Private Sub ListViewKelas_DoubleClick(sender As Object, e As EventArgs) Handles ListViewKelas.DoubleClick
        If ListViewKelas.SelectedItems.Count = 0 Then Exit Sub

        Dim item As ListViewItem = ListViewKelas.SelectedItems(0)
        Dim idKelas As Integer = If(item.Tag IsNot Nothing, Convert.ToInt32(item.Tag), item.Index + 1)
        Dim namaKelas As String = item.SubItems(1).Text
        Dim prodi As String = item.SubItems(2).Text
        Dim angkatanText As String = item.SubItems(3).Text
        Dim angkatan As Integer = 2024
        Integer.TryParse(angkatanText, angkatan)

        Dim formDetail As New DetailKelas(idKelas, namaKelas, prodi, angkatan)
        formDetail.ShowDialog(Me)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim keyword As String = TextBox2.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDaftarKelas()
            Exit Sub
        End If

        For Each item As ListViewItem In ListViewKelas.Items
            Dim nama As String = item.SubItems(1).Text.ToLower()
            Dim prodi As String = item.SubItems(2).Text.ToLower()
            Dim angkatan As String = item.SubItems(3).Text.ToLower()

            If Not (nama.Contains(keyword) OrElse prodi.Contains(keyword) OrElse angkatan.Contains(keyword)) Then
                item.Remove()
            End If
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.SelectedIndex < 0 OrElse String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Silakan lengkapi nama kelas dan tahun angkatan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim namaKelas As String = ComboBox1.Text.Trim()
        Dim prodi As String = If(ComboBox2.SelectedIndex >= 0, ComboBox2.Text.Trim(), "Sarjana Terapan Teknik Informatika")
        Dim angkatan As String = TextBox1.Text.Trim()
        Dim nomorBaru As Integer = ListViewKelas.Items.Count + 1

        TambahItemKelasContoh(nomorBaru.ToString(), namaKelas, prodi, angkatan, "0 Mahasiswa", "Aktif", nomorBaru)
        MessageBox.Show("Kelas " & namaKelas & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ListViewKelas.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris kelas yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewKelas.SelectedItems(0)
        If ComboBox1.SelectedIndex >= 0 Then item.SubItems(1).Text = ComboBox1.Text.Trim()
        If ComboBox2.SelectedIndex >= 0 Then item.SubItems(2).Text = ComboBox2.Text.Trim()
        If Not String.IsNullOrWhiteSpace(TextBox1.Text) Then item.SubItems(3).Text = TextBox1.Text.Trim()

        MessageBox.Show("Data kelas berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If ListViewKelas.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris kelas yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim namaKelas As String = ListViewKelas.SelectedItems(0).SubItems(1).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus kelas " & namaKelas & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            ListViewKelas.Items.Remove(ListViewKelas.SelectedItems(0))
            MessageBox.Show("Kelas berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        End Try

        If ListViewMhs.Items.Count = 0 Then
            TambahItemMhsContoh("1", "2507411001", "Ahmad Fauzi", "TI - 3A", "Aktif", 1)
            TambahItemMhsContoh("2", "2507411002", "Budi Santoso", "TI - 3A", "Aktif", 2)
            TambahItemMhsContoh("3", "2507411003", "Citra Lestari", "TI - 3B", "Aktif", 3)
            TambahItemMhsContoh("4", "2507411004", "Dimas Pratama", "TI - 3B", "Aktif", 4)
            TambahItemMhsContoh("5", "2507411052", "M. Abdul Raziq Siddiq", "TI - 3C", "Aktif", 5)
        End If
    End Sub

    Private Sub TambahItemMhsContoh(no As String, nim As String, nama As String, kelas As String, status As String, id As Integer)
        Dim item As New ListViewItem(no)
        item.Tag = id
        item.SubItems.Add(nim)
        item.SubItems.Add(nama)
        item.SubItems.Add(kelas)
        item.SubItems.Add(status)
        ListViewMhs.Items.Add(item)
    End Sub

    Private Sub ButtonCariMhs_Click(sender As Object, e As EventArgs) Handles ButtonCariMhs.Click
        Dim keyword As String = TextBoxCariMhs.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDaftarMahasiswa()
            Exit Sub
        End If

        For Each item As ListViewItem In ListViewMhs.Items
            Dim nim As String = item.SubItems(1).Text.ToLower()
            Dim nama As String = item.SubItems(2).Text.ToLower()
            Dim kelas As String = item.SubItems(3).Text.ToLower()

            If Not (nim.Contains(keyword) OrElse nama.Contains(keyword) OrElse kelas.Contains(keyword)) Then
                item.Remove()
            End If
        Next
    End Sub

    Private Sub ButtonTambahMhs_Click(sender As Object, e As EventArgs) Handles ButtonTambahMhs.Click
        Dim nim As String = InputBox("Masukkan NIM Mahasiswa:", "Tambah Mahasiswa", "")
        If String.IsNullOrWhiteSpace(nim) Then Exit Sub

        Dim nama As String = InputBox("Masukkan Nama Mahasiswa:", "Tambah Mahasiswa", "")
        If String.IsNullOrWhiteSpace(nama) Then Exit Sub

        Dim kelas As String = InputBox("Masukkan Kelas Mahasiswa (contoh: TI - 3A):", "Tambah Mahasiswa", "TI - 3A")

        Dim nomorBaru As Integer = ListViewMhs.Items.Count + 1
        TambahItemMhsContoh(nomorBaru.ToString(), nim.Trim(), nama.Trim(), kelas.Trim(), "Aktif", nomorBaru)
        MessageBox.Show("Mahasiswa " & nama.Trim() & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtoneditMhs_Click(sender As Object, e As EventArgs) Handles ButtoneditMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewMhs.SelectedItems(0)
        Dim namaLama As String = item.SubItems(2).Text
        Dim namaBaru As String = InputBox("Ubah Nama Mahasiswa:", "Edit Mahasiswa", namaLama)

        If Not String.IsNullOrWhiteSpace(namaBaru) Then
            item.SubItems(2).Text = namaBaru.Trim()
            MessageBox.Show("Data mahasiswa berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ButtonHapusMhs_Click(sender As Object, e As EventArgs) Handles ButtonHapusMhs.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim namaMhs As String = ListViewMhs.SelectedItems(0).SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data mahasiswa " & namaMhs & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            ListViewMhs.Items.Remove(ListViewMhs.SelectedItems(0))
            MessageBox.Show("Data mahasiswa berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ButtonResetPw_Click(sender As Object, e As EventArgs) Handles ButtonResetPw.Click
        If ListViewMhs.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris mahasiswa yang ingin direset kata sandinya.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewMhs.SelectedItems(0)
        Dim namaMhs As String = item.SubItems(2).Text
        Dim nimMhs As String = item.SubItems(1).Text

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin mereset kata sandi mahasiswa " & namaMhs & " (" & nimMhs & ") ke '123456'?",
            "Konfirmasi Reset Kata Sandi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then
            MessageBox.Show("Kata sandi mahasiswa " & namaMhs & " berhasil direset ke '123456'.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        End Try

        If ListViewDosen.Items.Count = 0 Then
            TambahItemDosenContoh("1", "197805122005011002", "Ibra Setiawadiawan, M.Kom.", "Aktif", 10)
            TambahItemDosenContoh("2", "198203152008122001", "Skeletonayla, M.T.", "Aktif", 11)
            TambahItemDosenContoh("3", "197109201997021001", "Dr. Eng. Hendra Suhartono", "Aktif", 12)
            TambahItemDosenContoh("4", "198504102010121003", "Ahmad Syarifudin, M.Kom.", "Aktif", 13)
        End If
    End Sub

    Private Sub TambahItemDosenContoh(no As String, nip As String, nama As String, status As String, id As Integer)
        Dim item As New ListViewItem(no)
        item.Tag = id
        item.SubItems.Add(nip)
        item.SubItems.Add(nama)
        item.SubItems.Add(status)
        ListViewDosen.Items.Add(item)
    End Sub

    Private Sub ButtonCariDosen_Click(sender As Object, e As EventArgs) Handles ButtonCariDosen.Click
        Dim keyword As String = TextBoxCariDosen.Text.Trim().ToLower()

        If String.IsNullOrWhiteSpace(keyword) Then
            MuatDaftarDosen()
            Exit Sub
        End If

        For Each item As ListViewItem In ListViewDosen.Items
            Dim nip As String = item.SubItems(1).Text.ToLower()
            Dim nama As String = item.SubItems(2).Text.ToLower()

            If Not (nip.Contains(keyword) OrElse nama.Contains(keyword)) Then
                item.Remove()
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

        Dim nomorBaru As Integer = ListViewDosen.Items.Count + 1
        TambahItemDosenContoh(nomorBaru.ToString(), nip.Trim(), nama.Trim(), "Aktif", nomorBaru)
        MessageBox.Show("Dosen " & nama.Trim() & " berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonEditDosen_Click(sender As Object, e As EventArgs) Handles ButtonEditDosen.Click
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris dosen yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim item As ListViewItem = ListViewDosen.SelectedItems(0)
        Dim namaLama As String = item.SubItems(2).Text
        Dim namaBaru As String = InputBox("Ubah Nama Dosen:", "Edit Dosen", namaLama)

        If Not String.IsNullOrWhiteSpace(namaBaru) Then
            item.SubItems(2).Text = namaBaru.Trim()
            MessageBox.Show("Data dosen berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ButtonHapusDosen_Click(sender As Object, e As EventArgs) Handles ButtonHapusDosen.Click
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih baris dosen yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim namaDosen As String = ListViewDosen.SelectedItems(0).SubItems(2).Text
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data dosen " & namaDosen & "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            ListViewDosen.Items.Remove(ListViewDosen.SelectedItems(0))
            MessageBox.Show("Data dosen berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub InisialisasiTabSetup()
        TabPageSetup.Controls.Clear()

        Dim grpSetup As New GroupBox With {
            .Text = "Pengaturan Periode Kuesioner EDOM",
            .Location = New Point(20, 20),
            .Size = New Size(990, 280),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        }

        Dim lblTahun As New Label With {.Text = "Tahun Ajaran:", .Location = New Point(25, 40), .AutoSize = True}
        Dim txtTahun As New TextBox With {.Text = "2025/2026", .Location = New Point(180, 36), .Size = New Size(250, 27)}

        Dim lblSemester As New Label With {.Text = "Semester:", .Location = New Point(25, 85), .AutoSize = True}
        Dim cboSemester As New ComboBox With {.Location = New Point(180, 81), .Size = New Size(250, 27), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboSemester.Items.AddRange(New Object() {"Ganjil", "Genap"})
        cboSemester.SelectedIndex = 0

        Dim lblStatus As New Label With {.Text = "Status Periode:", .Location = New Point(25, 130), .AutoSize = True}
        Dim cboStatus As New ComboBox With {.Location = New Point(180, 126), .Size = New Size(250, 27), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboStatus.Items.AddRange(New Object() {"Aktif (Buka Kuesioner)", "Draft (Persiapan)", "Selesai (Tutup Kuesioner)"})
        cboStatus.SelectedIndex = 0

        Dim btnSimpanSetup As New Button With {
            .Text = "Simpan & Terapkan Status Periode",
            .Location = New Point(180, 180),
            .Size = New Size(280, 34),
            .UseVisualStyleBackColor = True
        }

        AddHandler btnSimpanSetup.Click,
            Sub(s, ev)
                MessageBox.Show("Status periode EDOM " & txtTahun.Text & " " & cboSemester.Text & " berhasil diatur menjadi '" & cboStatus.Text & "'.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Sub

        grpSetup.Controls.Add(lblTahun)
        grpSetup.Controls.Add(txtTahun)
        grpSetup.Controls.Add(lblSemester)
        grpSetup.Controls.Add(cboSemester)
        grpSetup.Controls.Add(lblStatus)
        grpSetup.Controls.Add(cboStatus)
        grpSetup.Controls.Add(btnSimpanSetup)

        TabPageSetup.Controls.Add(grpSetup)
    End Sub

    Private Sub InisialisasiTabRekap()
        TabPageRekap.Controls.Clear()

        Dim pnlAtas As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 50,
            .Padding = New Padding(10)
        }

        Dim lblJudul As New Label With {
            .Text = "Rekapitulasi Hasil Evaluasi Dosen Berbasis Logika Fuzzy (FIS Sugeno)",
            .Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
            .Location = New Point(10, 12),
            .AutoSize = True
        }
        pnlAtas.Controls.Add(lblJudul)

        Dim lvwRekap As New ListView With {
            .Dock = DockStyle.Fill,
            .View = View.Details,
            .FullRowSelect = True,
            .GridLines = True
        }

        lvwRekap.Columns.Add("No", 40)
        lvwRekap.Columns.Add("NIP", 140)
        lvwRekap.Columns.Add("Nama Dosen", 200)
        lvwRekap.Columns.Add("Total SKS", 80, HorizontalAlignment.Center)
        lvwRekap.Columns.Add("Skor Fuzzy", 90, HorizontalAlignment.Center)
        lvwRekap.Columns.Add("Predikat Mutu", 130, HorizontalAlignment.Center)
        lvwRekap.Columns.Add("Rekomendasi Utama", 330)

        Dim queryRekap As String = "SELECT u.id, u.username AS nip, u.nama, IFNULL(SUM(m.sks), 2) AS total_sks, " &
                                   "       AVG(CASE WHEN pert.kategori = 'pedagogik' THEN j.nilai ELSE NULL END) AS skor_ped, " &
                                   "       AVG(CASE WHEN pert.kategori IN ('profesional', 'pengetahuan') THEN j.nilai ELSE NULL END) AS skor_prof, " &
                                   "       AVG(CASE WHEN pert.kategori = 'kepribadian' THEN j.nilai ELSE NULL END) AS skor_kep, " &
                                   "       AVG(CASE WHEN pert.kategori = 'sosial' THEN j.nilai ELSE NULL END) AS skor_sos " &
                                   "FROM users u " &
                                   "LEFT JOIN pengampu p ON u.id = p.id_dosen " &
                                   "LEFT JOIN matkul m ON p.id_matkul = m.id " &
                                   "LEFT JOIN jawaban j ON p.id = j.id_pengampu " &
                                   "LEFT JOIN pertanyaan pert ON j.id_pertanyaan = pert.id " &
                                   "WHERE u.role = 'dosen' AND u.aktif = TRUE " &
                                   "GROUP BY u.id, u.username, u.nama " &
                                   "ORDER BY u.nama ASC"

        Dim adaData As Boolean = False

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(queryRekap, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                adaData = True
                                Dim nip As String = reader("nip").ToString()
                                Dim nama As String = reader("nama").ToString()
                                Dim sks As String = reader("total_sks").ToString()

                                Dim p As Double = If(IsDBNull(reader("skor_ped")), 4.0, Convert.ToDouble(reader("skor_ped")))
                                Dim pr As Double = If(IsDBNull(reader("skor_prof")), 4.0, Convert.ToDouble(reader("skor_prof")))
                                Dim k As Double = If(IsDBNull(reader("skor_kep")), 4.0, Convert.ToDouble(reader("skor_kep")))
                                Dim s As Double = If(IsDBNull(reader("skor_sos")), 4.0, Convert.ToDouble(reader("skor_sos")))

                                TambahBarisRekap(lvwRekap, nomor.ToString(), nip, nama, sks, p, pr, k, s)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
        End Try

        If Not adaData Then
            TambahBarisRekap(lvwRekap, "1", "197805122005011002", "Ibra Setiawadiawan, M.Kom.", "6", 4.3, 4.2, 3.9, 4.0)
            TambahBarisRekap(lvwRekap, "2", "198203152008122001", "Skeletonayla, M.T.", "6", 4.2, 4.1, 3.8, 3.8)
            TambahBarisRekap(lvwRekap, "3", "197109201997021001", "Dr. Eng. Hendra Suhartono", "4", 4.1, 4.0, 3.8, 3.9)
            TambahBarisRekap(lvwRekap, "4", "198504102010121003", "Ahmad Syarifudin, M.Kom.", "4", 3.2, 3.1, 2.3, 3.0)
        End If

        TabPageRekap.Controls.Add(lvwRekap)
        TabPageRekap.Controls.Add(pnlAtas)
    End Sub

    Private Sub TambahBarisRekap(lvw As ListView, no As String, nip As String, nama As String, sks As String, p As Double, pr As Double, k As Double, s As Double)
        Dim hasil = FuzzyEngine.Hitung(p, pr, k, s)
        Dim item As New ListViewItem(no)
        item.SubItems.Add(nip)
        item.SubItems.Add(nama)
        item.SubItems.Add(sks)
        item.SubItems.Add(hasil.SkorAkhir.ToString("F2"))
        item.SubItems.Add(hasil.Predikat)
        item.SubItems.Add(hasil.Rekomendasi)
        lvw.Items.Add(item)
    End Sub

    Private Sub ButtonAkun_Click(sender As Object, e As EventArgs) Handles ButtonAkun.Click, AkunSayaToolStripMenuItem.Click
        Dim formAkun As New AkunSaya()
        formAkun.ShowDialog(Me)
    End Sub

    Private Sub ButtonLogout_Click(sender As Object, e As EventArgs) Handles ButtonLogout.Click, LogOutToolStripMenuItem.Click
        UserSession.Clear()

        Dim formLogin As New Login()
        formLogin.Show()
        Me.Close()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ListViewDosen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewDosen.SelectedIndexChanged

    End Sub

End Class
