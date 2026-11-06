Imports MySql.Data.MySqlClient

Public Class Home

    Private Class PeriodeItem
        Public Property Id As Integer
        Public Property Teks As String
        Public Property Status As String

        Public Sub New(idPeriode As Integer, tahun As String, semester As String, statusPeriode As String)
            Id = idPeriode
            Dim semesterDisplay As String = If(semester.ToLower() = "ganjil", "Ganjil", "Genap")
            Teks = tahun & " " & semesterDisplay & If(statusPeriode.ToLower() = "aktif", " (Aktif)", "")
            Status = statusPeriode
        End Sub

        Public Overrides Function ToString() As String
            Return Teks
        End Function
    End Class

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        ListViewDosen.FullRowSelect = True
        ListViewDosen.GridLines = True

        MuatHeaderMahasiswa()
        MuatPeriodeAkademik()
    End Sub

    Private Sub MuatHeaderMahasiswa()
        Dim nama As String = If(Not String.IsNullOrEmpty(UserSession.Nama), UserSession.Nama, "Mahasiswa")
        Dim nim As String = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "-")
        Dim rombel As String = "Teknik Informatika"

        If UserSession.IdKelas.HasValue Then
            Dim queryKelas As String = "SELECT rombel, prodi, angkatan FROM kelas WHERE id = @id LIMIT 1"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(queryKelas, conn)
                            cmd.Parameters.AddWithValue("@id", UserSession.IdKelas.Value)

                            Using reader As MySqlDataReader = cmd.ExecuteReader()
                                If reader.Read() Then
                                    rombel = "TI - " & reader("rombel").ToString() & " (" & reader("angkatan").ToString() & ")"
                                End If
                            End Using
                        End Using
                    End If
                End Using
            Catch ex As Exception
            End Try
        End If

        LabelHeader.Text = "Nama: " & nama & vbCrLf & "Kelas: " & rombel & vbCrLf & "NIM: " & nim
    End Sub

    Private Sub MuatPeriodeAkademik()
        ComboBoxTahun.Items.Clear()

        Dim query As String = "SELECT id, tahun_ajaran, semester, status_aktif AS status FROM periode_edom ORDER BY id DESC"
        Dim indexAktif As Integer = -1

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                Dim statusStr As String = reader("status").ToString()
                                Dim statusLabel As String = If(statusStr = "1" OrElse statusStr.ToLower() = "aktif" OrElse statusStr.ToLower() = "true", "aktif", "draft")

                                Dim item As New PeriodeItem(
                                    Convert.ToInt32(reader("id")),
                                    reader("tahun_ajaran").ToString(),
                                    reader("semester").ToString(),
                                    statusLabel
                                )

                                Dim idx As Integer = ComboBoxTahun.Items.Add(item)

                                If item.Status.ToLower() = "aktif" AndAlso indexAktif = -1 Then
                                    indexAktif = idx
                                End If
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
        End Try

        If ComboBoxTahun.Items.Count = 0 Then
            Dim fallbackItem As New PeriodeItem(1, "2025/2026", "Ganjil", "aktif")
            ComboBoxTahun.Items.Add(fallbackItem)
            ComboBoxTahun.SelectedIndex = 0
        Else
            ComboBoxTahun.SelectedIndex = If(indexAktif >= 0, indexAktif, 0)
        End If
    End Sub

    Private Sub ComboBoxTahun_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxTahun.SelectedIndexChanged
        MuatDaftarDosen()
    End Sub

    Private Sub MuatDaftarDosen()
        ListViewDosen.Items.Clear()

        Dim periodeTerpilih As PeriodeItem = TryCast(ComboBoxTahun.SelectedItem, PeriodeItem)
        Dim idPeriode As Integer = If(periodeTerpilih IsNot Nothing, periodeTerpilih.Id, 1)
        Dim idKelas As Integer = If(UserSession.IdKelas.HasValue, UserSession.IdKelas.Value, 1)
        Dim idMahasiswa As Integer = UserSession.Id

        Dim query As String = "SELECT p.id AS id_pengampu, d.nama AS nama_dosen, m.nama_matkul, " &
                              "       (SELECT pk.id FROM pengisian_kuesioner pk WHERE pk.id_pengampu = p.id AND pk.id_mahasiswa = @id_mahasiswa LIMIT 1) AS id_pengisian " &
                              "FROM pengampu p " &
                              "JOIN users d ON p.id_dosen = d.id " &
                              "JOIN matkul m ON p.id_matkul = m.id " &
                              "WHERE p.id_kelas = @id_kelas AND p.id_periode = @id_periode " &
                              "ORDER BY m.nama_matkul ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_mahasiswa", idMahasiswa)
                        cmd.Parameters.AddWithValue("@id_kelas", idKelas)
                        cmd.Parameters.AddWithValue("@id_periode", idPeriode)

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                Dim item As New ListViewItem(nomor.ToString())
                                item.Tag = Convert.ToInt32(reader("id_pengampu"))
                                item.SubItems.Add(reader("nama_dosen").ToString())
                                item.SubItems.Add(reader("nama_matkul").ToString())

                                Dim statusPengisian As String = If(Not IsDBNull(reader("id_pengisian")), "Sudah Diisi", "Belum Diisi")
                                item.SubItems.Add(statusPengisian)

                                ListViewDosen.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data dosen pengampu: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        If ListViewDosen.Items.Count = 0 Then
            TambahItemDosenContoh("1", "Ibra Setiawadiawan, M.Kom.", "Kecerdasan Buatan", "Belum Diisi", 1)
            TambahItemDosenContoh("2", "Skeletonayla, M.T.", "Pemrograman Visual", "Sudah Diisi", 2)
            TambahItemDosenContoh("3", "Dr. Eng. Hendra Suhartono", "Metodologi Penelitian", "Belum Diisi", 3)
        End If
    End Sub

    Private Sub TambahItemDosenContoh(no As String, nama As String, matkul As String, status As String, idPengampu As Integer)
        Dim item As New ListViewItem(no)
        item.Tag = idPengampu
        item.SubItems.Add(nama)
        item.SubItems.Add(matkul)
        item.SubItems.Add(status)
        ListViewDosen.Items.Add(item)
    End Sub

    Private Sub ButtonMulai_Click(sender As Object, e As EventArgs) Handles ButtonMulai.Click
        MulaiEvaluasi()
    End Sub

    Private Sub ListViewDosen_DoubleClick(sender As Object, e As EventArgs) Handles ListViewDosen.DoubleClick
        MulaiEvaluasi()
    End Sub

    Private Sub MulaiEvaluasi()
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih salah satu dosen pengampu dari daftar terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim itemTerpilih As ListViewItem = ListViewDosen.SelectedItems(0)
        Dim statusEvaluasi As String = itemTerpilih.SubItems(3).Text

        If statusEvaluasi = "Sudah Diisi" Then
            MessageBox.Show("Anda sudah mengisi kuesioner evaluasi untuk mata kuliah ini.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim idPengampu As Integer = Convert.ToInt32(itemTerpilih.Tag)
        Dim namaDosen As String = itemTerpilih.SubItems(1).Text
        Dim namaMatkul As String = itemTerpilih.SubItems(2).Text

        Dim formQuestion As New Question(idPengampu, namaDosen, namaMatkul)
        formQuestion.ShowDialog(Me)

        MuatDaftarDosen()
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

    Private Sub PanduanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PanduanToolStripMenuItem.Click, AboutToolStripMenuItem1.Click
        MessageBox.Show("Sistem Evaluasi Dosen Oleh Mahasiswa (EDOM) digunakan untuk menilai kinerja pengajaran dosen secara objektif dan rahasia." & vbCrLf & vbCrLf &
                        "Petunjuk Pengisian:" & vbCrLf &
                        "1. Pilih dosen dan mata kuliah yang berstatus 'Belum Diisi'." & vbCrLf &
                        "2. Klik tombol 'Mulai Kuisioner' atau klik ganda pada baris dosen." & vbCrLf &
                        "3. Isi seluruh 27 butir pertanyaan pada 4 aspek kompetensi." & vbCrLf &
                        "4. Klik tombol Simpan/Kirim untuk menyelesaikan evaluasi.",
                        "Panduan EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
