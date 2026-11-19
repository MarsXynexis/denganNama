Imports MySql.Data.MySqlClient

Public Class Home

    Private Class PilihanPeriode
        Public Property Id As Integer
        Public Property Nama As String
        Public Property StatusAktif As Boolean
        Public Property TanggalMulai As DateTime
        Public Property TanggalSelesai As DateTime
        Public Property DalamJadwal As Boolean

        Public Sub New(idPeriode As Integer, namaPeriode As String, aktif As Boolean, tglMulai As DateTime, tglSelesai As DateTime, jadwalValid As Boolean)
            Id = idPeriode
            Nama = namaPeriode
            StatusAktif = aktif
            TanggalMulai = tglMulai
            TanggalSelesai = tglSelesai
            DalamJadwal = jadwalValid
        End Sub

        Public Overrides Function ToString() As String
            Dim keterangan As String = If(StatusAktif, " (Aktif)", " (Ditutup)")
            Return Nama & keterangan
        End Function
    End Class

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen

        If Not UserSession.IsLoggedIn() Then
            MessageBox.Show("Sesi pengguna tidak valid. Silakan masuk terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If

        ListViewDosen.FullRowSelect = True
        ListViewDosen.GridLines = True
        ListViewDosen.MultiSelect = False

        No.Width = 48
        NamaDosen.Width = 230
        Matkul.Width = 190
        Status.Width = 120

        MuatProfilMahasiswa()
        MuatPeriodeEdom()
    End Sub

    Private Sub MuatProfilMahasiswa()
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
                           "NIM: " & UserSession.Username
    End Sub

    Private Sub MuatPeriodeEdom()
        ComboBoxTahun.Items.Clear()

        Dim query As String = "SELECT id, nama_periode, status_aktif, tanggal_mulai, tanggal_selesai, " &
                              "CASE WHEN status_aktif = TRUE AND CURDATE() BETWEEN tanggal_mulai AND tanggal_selesai THEN 1 ELSE 0 END AS dalam_jadwal " &
                              "FROM periode_edom ORDER BY status_aktif DESC, tahun_ajaran DESC, semester DESC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim indeksDipilih As Integer = -1
                        Dim indeks As Integer = 0

                        While reader.Read()
                            Dim idPeriode As Integer = Convert.ToInt32(reader("id"))
                            Dim namaPeriode As String = reader("nama_periode").ToString()
                            Dim statusAktif As Boolean = Convert.ToBoolean(reader("status_aktif"))
                            Dim tglMulai As DateTime = Convert.ToDateTime(reader("tanggal_mulai"))
                            Dim tglSelesai As DateTime = Convert.ToDateTime(reader("tanggal_selesai"))
                            Dim dalamJadwal As Boolean = (Convert.ToInt32(reader("dalam_jadwal")) = 1)

                            ComboBoxTahun.Items.Add(New PilihanPeriode(idPeriode, namaPeriode, statusAktif, tglMulai, tglSelesai, dalamJadwal))

                            If statusAktif AndAlso indeksDipilih = -1 Then
                                indeksDipilih = indeks
                            End If

                            indeks += 1
                        End While

                        If ComboBoxTahun.Items.Count > 0 Then
                            ComboBoxTahun.SelectedIndex = If(indeksDipilih >= 0, indeksDipilih, 0)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat periode akademik: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ComboBoxTahun_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxTahun.SelectedIndexChanged
        MuatDaftarPengampu()
    End Sub

    Private Sub MuatDaftarPengampu()
        ListViewDosen.Items.Clear()

        If ComboBoxTahun.SelectedItem Is Nothing Then Exit Sub

        Dim periodeDipilih As PilihanPeriode = TryCast(ComboBoxTahun.SelectedItem, PilihanPeriode)

        If periodeDipilih Is Nothing Then Exit Sub

        If Not UserSession.IdKelas.HasValue Then
            MessageBox.Show("Akun Anda belum terdaftar di kelas manapun. Silakan hubungi admin.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim query As String = "SELECT p.id AS id_pengampu, u.nama AS nama_dosen, m.nama_matkul, " &
                              "CASE WHEN pk.id IS NOT NULL THEN 1 ELSE 0 END AS sudah_diisi " &
                              "FROM pengampu p " &
                              "JOIN users u ON p.id_dosen = u.id " &
                              "JOIN matkul m ON p.id_matkul = m.id " &
                              "LEFT JOIN pengisian_kuesioner pk ON p.id = pk.id_pengampu AND pk.id_mahasiswa = @idMhs " &
                              "WHERE p.id_kelas = @idKelas AND p.id_periode = @idPeriode AND p.aktif = TRUE " &
                              "ORDER BY m.nama_matkul ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idMhs", UserSession.Id)
                    cmd.Parameters.AddWithValue("@idKelas", UserSession.IdKelas.Value)
                    cmd.Parameters.AddWithValue("@idPeriode", periodeDipilih.Id)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim nomor As Integer = 1

                        While reader.Read()
                            Dim item As New ListViewItem(nomor.ToString())
                            item.Tag = Convert.ToInt32(reader("id_pengampu"))
                            item.SubItems.Add(reader("nama_dosen").ToString())
                            item.SubItems.Add(reader("nama_matkul").ToString())

                            Dim isSudahDiisi As Boolean = (Convert.ToInt32(reader("sudah_diisi")) = 1)
                            Dim teksStatus As String = If(isSudahDiisi, "Sudah Diisi", "Belum Diisi")
                            Dim subItemStatus As New ListViewItem.ListViewSubItem(item, teksStatus)

                            item.UseItemStyleForSubItems = False

                            If isSudahDiisi Then
                                subItemStatus.ForeColor = Color.DarkGreen
                            Else
                                subItemStatus.ForeColor = Color.Crimson
                            End If

                            item.SubItems.Add(subItemStatus)
                            ListViewDosen.Items.Add(item)
                            nomor += 1
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar dosen pengampu: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub MulaiEvaluasi()
        If ListViewDosen.SelectedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih salah satu dosen dan mata kuliah dari tabel terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim periodeDipilih As PilihanPeriode = TryCast(ComboBoxTahun.SelectedItem, PilihanPeriode)

        If periodeDipilih Is Nothing Then Exit Sub

        Dim item As ListViewItem = ListViewDosen.SelectedItems(0)
        Dim idPengampu As Integer = Convert.ToInt32(item.Tag)
        Dim namaDosen As String = item.SubItems(1).Text
        Dim namaMatkul As String = item.SubItems(2).Text
        Dim statusTeks As String = item.SubItems(3).Text

        If statusTeks = "Sudah Diisi" Then
            MessageBox.Show("Anda sudah mengisi kuesioner evaluasi untuk dosen " & namaDosen & " pada mata kuliah " & namaMatkul & "." & vbCrLf & vbCrLf & "Setiap kuesioner hanya dapat diisi satu kali pada setiap periode semester.", "Kuesioner Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Not periodeDipilih.StatusAktif Then
            MessageBox.Show("Sesi pengisian EDOM untuk periode " & periodeDipilih.Nama & " saat ini sedang ditutup oleh administrator.", "Sesi Ditutup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not periodeDipilih.DalamJadwal Then
            MessageBox.Show("Pengisian kuesioner untuk periode " & periodeDipilih.Nama & " hanya dibuka pada tanggal " & periodeDipilih.TanggalMulai.ToString("dd/MM/yyyy") & " sampai " & periodeDipilih.TanggalSelesai.ToString("dd/MM/yyyy") & ".", "Di Luar Jadwal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim formQuestion As New Question(idPengampu, namaDosen, namaMatkul)
        formQuestion.ShowDialog(Me)
        MuatDaftarPengampu()
    End Sub

    Private Sub ListViewDosen_DoubleClick(sender As Object, e As EventArgs) Handles ListViewDosen.DoubleClick
        MulaiEvaluasi()
    End Sub

    Private Sub ButtonMulai_Click(sender As Object, e As EventArgs) Handles ButtonMulai.Click
        MulaiEvaluasi()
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
        MessageBox.Show("1. Pilih periode semester aktif pada daftar pilihan." & vbCrLf &
                        "2. Pilih baris dosen pengampu berstatus Belum Diisi." & vbCrLf &
                        "3. Klik Mulai Kuesioner atau klik dua kali baris tersebut, lalu isi seluruh butir pertanyaan.",
                        "Panduan Mahasiswa", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub AboutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem1.Click
        MessageBox.Show("Sistem Evaluasi Dosen Oleh Mahasiswa (EDOM)" & vbCrLf &
                        "Metode: Logika Fuzzy Sugeno (81 Aturan)" & vbCrLf &
                        "Jurusan Teknik Informatika dan Komputer - PNJ",
                        "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
