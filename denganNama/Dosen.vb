Imports System.Globalization
Imports MySql.Data.MySqlClient

Public Class Dosen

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

    Private Class DataPengampuKelas
        Public Property IdPengampu As Integer
        Public Property NamaMatkul As String = ""
        Public Property NamaKelas As String = ""
        Public Property Sks As Integer
        Public Property JumlahResponden As Integer
        Public Property InputFuzzy As InputKategoriFuzzy
    End Class

    Private targetIdDosen As Integer = 0

    Private targetNamaDosen As String = ""

    Private targetNipDosen As String = ""

    Private idPeriodeAwal As Integer = 0

    Private isModePopupAdmin As Boolean = False

    Private sedangMemuatFilter As Boolean = False

    Private hasilKeseluruhanAktif As HasilEvaluasiFuzzy = Nothing

    Private judulKeseluruhanAktif As String = "Hasil Evaluasi"

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(idDosenParam As Integer, namaDosenParam As String, nipDosenParam As String, idPeriodeParam As Integer)
        InitializeComponent()

        targetIdDosen = idDosenParam
        targetNamaDosen = namaDosenParam
        targetNipDosen = nipDosenParam
        idPeriodeAwal = idPeriodeParam
        isModePopupAdmin = True
    End Sub

    Private Sub Dosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not UserSession.IsLoggedIn() Then
            MessageBox.Show("Sesi pengguna tidak valid. Silakan masuk terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If

        If isModePopupAdmin Then
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Text = "Detail Evaluasi Kinerja Dosen - " & targetNamaDosen
            MenuStrip1.Visible = False
            ButtonAkun.Visible = False
            ButtonLogout.Text = "Tutup"
        Else
            Me.StartPosition = FormStartPosition.CenterScreen
            targetIdDosen = UserSession.Id
            targetNamaDosen = If(Not String.IsNullOrEmpty(UserSession.Nama), UserSession.Nama, "Dosen Pengampu")
            targetNipDosen = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "-")
        End If

        LabelHeader.Text = "Nama: " & targetNamaDosen & vbCrLf &
                           "Jurusan: Teknik Informatika dan Komputer" & vbCrLf &
                           "NIP: " & targetNipDosen

        MuatDaftarPeriode()
    End Sub

    Private Sub MuatDaftarPeriode()
        sedangMemuatFilter = True
        ComboBoxSemester.Items.Clear()

        Dim query As String = "SELECT id, nama_periode, status_aktif FROM periode_edom ORDER BY status_aktif DESC, tahun_ajaran DESC, semester DESC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim indeksPilih As Integer = -1
                            Dim indeks As Integer = 0

                            While reader.Read()
                                Dim idPeriode As Integer = Convert.ToInt32(reader("id"))
                                Dim namaPeriode As String = reader("nama_periode").ToString()
                                Dim aktif As Boolean = Convert.ToBoolean(reader("status_aktif"))

                                ComboBoxSemester.Items.Add(New PilihanItem(idPeriode, namaPeriode))

                                If idPeriodeAwal > 0 AndAlso idPeriode = idPeriodeAwal Then
                                    indeksPilih = indeks
                                ElseIf idPeriodeAwal <= 0 AndAlso aktif AndAlso indeksPilih = -1 Then
                                    indeksPilih = indeks
                                End If

                                indeks += 1
                            End While

                            If ComboBoxSemester.Items.Count > 0 Then
                                ComboBoxSemester.SelectedIndex = If(indeksPilih >= 0, indeksPilih, 0)
                            End If
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar periode semester: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            sedangMemuatFilter = False
        End Try

        MuatDaftarKelasDosen()
        MuatEvaluasiDosen()
    End Sub

    Private Sub MuatDaftarKelasDosen()
        sedangMemuatFilter = True
        ComboBoxKelas.Items.Clear()
        ComboBoxKelas.Items.Add(New PilihanItem(0, "[Semua Kelas]"))

        Dim itemPeriode As PilihanItem = TryCast(ComboBoxSemester.SelectedItem, PilihanItem)

        If itemPeriode IsNot Nothing Then
            Dim query As String = "SELECT DISTINCT k.id, CONCAT('TI - ', k.rombel) AS nama_kelas, k.rombel " &
                                  "FROM pengampu p " &
                                  "JOIN kelas k ON p.id_kelas = k.id " &
                                  "WHERE p.id_dosen = @idDosen AND p.id_periode = @idPeriode AND p.aktif = TRUE " &
                                  "ORDER BY k.rombel ASC"

            Try
                Using conn As MySqlConnection = db.GetConnection()
                    If conn IsNot Nothing Then
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@idDosen", targetIdDosen)
                            cmd.Parameters.AddWithValue("@idPeriode", itemPeriode.Id)

                            Using reader As MySqlDataReader = cmd.ExecuteReader()
                                While reader.Read()
                                    ComboBoxKelas.Items.Add(New PilihanItem(Convert.ToInt32(reader("id")), reader("nama_kelas").ToString()))
                                End While
                            End Using
                        End Using
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Gagal memuat daftar kelas pengampu: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If

        ComboBoxKelas.SelectedIndex = 0
        sedangMemuatFilter = False
    End Sub

    Private Sub ComboBoxSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxSemester.SelectedIndexChanged
        If sedangMemuatFilter Then Exit Sub

        MuatDaftarKelasDosen()
        MuatEvaluasiDosen()
    End Sub

    Private Sub ComboBoxKelas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxKelas.SelectedIndexChanged
        If sedangMemuatFilter Then Exit Sub

        MuatEvaluasiDosen()
    End Sub

    Private Sub ButtonTampilkan_Click(sender As Object, e As EventArgs) Handles ButtonTampilkan.Click
        MuatEvaluasiDosen()
    End Sub

    Private Sub MuatEvaluasiDosen()
        ListViewDetail.Items.Clear()
        hasilKeseluruhanAktif = Nothing

        Dim itemPeriode As PilihanItem = TryCast(ComboBoxSemester.SelectedItem, PilihanItem)
        Dim itemKelas As PilihanItem = TryCast(ComboBoxKelas.SelectedItem, PilihanItem)

        If itemPeriode Is Nothing Then
            ResetTampilanKartu("Belum ada periode semester yang dipilih.")
            Exit Sub
        End If

        Dim idKelasFilter As Integer = If(itemKelas IsNot Nothing, itemKelas.Id, 0)
        Dim daftarBaris As New List(Of DataPengampuKelas)()

        Dim query As String = "SELECT p.id AS id_pengampu, m.nama_matkul, m.sks, CONCAT('TI - ', k.rombel) AS nama_kelas, " &
                              "(SELECT COUNT(*) FROM pengisian_kuesioner pk WHERE pk.id_pengampu = p.id) AS jml_responden, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'pedagogik' THEN j.nilai ELSE 0 END), 0) AS tot_ped, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'pedagogik' THEN 1 ELSE 0 END), 0) AS jml_ped, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'profesional' THEN j.nilai ELSE 0 END), 0) AS tot_prof, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'profesional' THEN 1 ELSE 0 END), 0) AS jml_prof, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'kepribadian' THEN j.nilai ELSE 0 END), 0) AS tot_kep, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'kepribadian' THEN 1 ELSE 0 END), 0) AS jml_kep, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'sosial' THEN j.nilai ELSE 0 END), 0) AS tot_sos, " &
                              "COALESCE(SUM(CASE WHEN LOWER(pt.kategori) = 'sosial' THEN 1 ELSE 0 END), 0) AS jml_sos " &
                              "FROM pengampu p " &
                              "JOIN matkul m ON p.id_matkul = m.id " &
                              "JOIN kelas k ON p.id_kelas = k.id " &
                              "LEFT JOIN jawaban j ON j.id_pengampu = p.id " &
                              "LEFT JOIN pertanyaan pt ON j.id_pertanyaan = pt.id " &
                              "WHERE p.id_dosen = @idDosen AND p.id_periode = @idPeriode AND p.aktif = TRUE "

        If idKelasFilter > 0 Then
            query &= "AND p.id_kelas = @idKelas "
        End If

        query &= "GROUP BY p.id, m.nama_matkul, m.sks, k.rombel ORDER BY k.rombel ASC, m.nama_matkul ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idDosen", targetIdDosen)
                    cmd.Parameters.AddWithValue("@idPeriode", itemPeriode.Id)

                    If idKelasFilter > 0 Then
                        cmd.Parameters.AddWithValue("@idKelas", idKelasFilter)
                    End If

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim baris As New DataPengampuKelas()
                            baris.IdPengampu = Convert.ToInt32(reader("id_pengampu"))
                            baris.NamaMatkul = reader("nama_matkul").ToString()
                            baris.NamaKelas = reader("nama_kelas").ToString()
                            baris.Sks = Convert.ToInt32(reader("sks"))
                            baris.JumlahResponden = Convert.ToInt32(reader("jml_responden"))

                            Dim inp As New InputKategoriFuzzy()
                            inp.TotPed = Convert.ToDouble(reader("tot_ped"))
                            inp.JmlPed = Convert.ToInt32(reader("jml_ped"))
                            inp.TotProf = Convert.ToDouble(reader("tot_prof"))
                            inp.JmlProf = Convert.ToInt32(reader("jml_prof"))
                            inp.TotKep = Convert.ToDouble(reader("tot_kep"))
                            inp.JmlKep = Convert.ToInt32(reader("jml_kep"))
                            inp.TotSos = Convert.ToDouble(reader("tot_sos"))
                            inp.JmlSos = Convert.ToInt32(reader("jml_sos"))
                            baris.InputFuzzy = inp

                            daftarBaris.Add(baris)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data evaluasi dosen: " & ex.Message, "Kesalahan Basis Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        If daftarBaris.Count = 0 Then
            ResetTampilanKartu("Tidak ada jadwal penugasan pengampu pada periode ini.")
            Exit Sub
        End If

        Dim aggInput As New InputKategoriFuzzy()
        Dim totalRespondenSemua As Integer = 0
        Dim batchInput As New List(Of InputKategoriFuzzy)()
        Dim mapIndeksBaris As New Dictionary(Of Integer, Integer)()

        For i As Integer = 0 To daftarBaris.Count - 1
            Dim b As DataPengampuKelas = daftarBaris(i)
            Dim adaJawaban As Boolean = (b.InputFuzzy.JmlPed > 0 OrElse b.InputFuzzy.JmlProf > 0 OrElse b.InputFuzzy.JmlKep > 0 OrElse b.InputFuzzy.JmlSos > 0)

            If adaJawaban Then
                mapIndeksBaris(i) = batchInput.Count
                batchInput.Add(b.InputFuzzy)

                aggInput.TotPed += b.InputFuzzy.TotPed
                aggInput.JmlPed += b.InputFuzzy.JmlPed
                aggInput.TotProf += b.InputFuzzy.TotProf
                aggInput.JmlProf += b.InputFuzzy.JmlProf
                aggInput.TotKep += b.InputFuzzy.TotKep
                aggInput.JmlKep += b.InputFuzzy.JmlKep
                aggInput.TotSos += b.InputFuzzy.TotSos
                aggInput.JmlSos += b.InputFuzzy.JmlSos
                totalRespondenSemua += Math.Max(b.JumlahResponden, 1)
            End If
        Next

        Dim indeksAgg As Integer = -1

        If totalRespondenSemua > 0 Then
            indeksAgg = batchInput.Count
            batchInput.Add(aggInput)
        End If

        Dim hasilBatch As New List(Of HasilEvaluasiFuzzy)()

        If batchInput.Count > 0 Then
            Try
                hasilBatch = FuzzyHelper.HitungBatchFuzzy(batchInput)
            Catch ex As Exception
                MessageBox.Show("Gagal menghitung logika Fuzzy Sugeno via Python: " & ex.Message, "Kesalahan Fuzzy Engine", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End If

        For i As Integer = 0 To daftarBaris.Count - 1
            Dim b As DataPengampuKelas = daftarBaris(i)
            Dim item As New ListViewItem((i + 1).ToString())
            item.UseItemStyleForSubItems = False
            item.SubItems.Add(b.NamaMatkul)
            item.SubItems.Add(b.NamaKelas)
            item.SubItems.Add(b.Sks.ToString())

            If mapIndeksBaris.ContainsKey(i) AndAlso mapIndeksBaris(i) < hasilBatch.Count Then
                Dim h As HasilEvaluasiFuzzy = hasilBatch(mapIndeksBaris(i))
                item.Tag = h
                item.SubItems.Add(h.Pedagogik.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(h.Profesional.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(h.Kepribadian.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(h.Sosial.ToString("0.00", CultureInfo.InvariantCulture))
                item.SubItems.Add(h.SkorAkhir.ToString("0.00", CultureInfo.InvariantCulture))

                Dim subPredikat As New ListViewItem.ListViewSubItem(item, h.Predikat)
                subPredikat.ForeColor = WarnaPredikat(h.Predikat)
                item.SubItems.Add(subPredikat)
                item.SubItems.Add(h.Rekomendasi)
            Else
                item.Tag = Nothing
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")
                item.SubItems.Add("0.00")

                Dim subKosong As New ListViewItem.ListViewSubItem(item, "Belum Dinilai")
                subKosong.ForeColor = Color.DimGray
                item.SubItems.Add(subKosong)
                item.SubItems.Add("Belum ada pengisian kuesioner pada kelas ini")
            End If

            ListViewDetail.Items.Add(item)
        Next

        judulKeseluruhanAktif = If(idKelasFilter > 0 AndAlso itemKelas IsNot Nothing, "Hasil Evaluasi (" & itemKelas.Teks & ")", "Hasil Evaluasi Keseluruhan")

        If indeksAgg >= 0 AndAlso indeksAgg < hasilBatch.Count Then
            hasilKeseluruhanAktif = hasilBatch(indeksAgg)
            TampilkanKeKartuAtas(hasilKeseluruhanAktif, judulKeseluruhanAktif)
        Else
            ResetTampilanKartu("Belum ada mahasiswa yang mengisi kuesioner evaluasi pada periode ini.")
        End If
    End Sub

    Private Sub ListViewDetail_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewDetail.SelectedIndexChanged
        If ListViewDetail.SelectedItems.Count = 0 Then
            If hasilKeseluruhanAktif IsNot Nothing Then
                TampilkanKeKartuAtas(hasilKeseluruhanAktif, judulKeseluruhanAktif)
            End If

            Exit Sub
        End If

        Dim barisTerpilih As ListViewItem = ListViewDetail.SelectedItems(0)
        Dim namaMatkul As String = barisTerpilih.SubItems(1).Text
        Dim namaKelas As String = barisTerpilih.SubItems(2).Text
        Dim hasilKelas As HasilEvaluasiFuzzy = TryCast(barisTerpilih.Tag, HasilEvaluasiFuzzy)

        If hasilKelas IsNot Nothing Then
            TampilkanKeKartuAtas(hasilKelas, "Hasil Evaluasi (" & namaKelas & " - " & namaMatkul & ")")
        Else
            GroupBoxAI.Text = "Hasil Evaluasi (" & namaKelas & ")"
            LabelNilaiPedagogik.Text = "0.00"
            LabelNilaiProfesional.Text = "0.00"
            LabelNilaiKepribadian.Text = "0.00"
            LabelNilaiSosial.Text = "0.00"
            LabelSkorAkhirNilai.Text = "0.00"
            LabelPredikatNilai.Text = "Belum Dinilai"
            LabelPredikatNilai.ForeColor = Color.DimGray
            TextBoxRekomendasi.Text = "Belum ada pengisian kuesioner mahasiswa untuk mata kuliah " & namaMatkul & " di kelas " & namaKelas & "."
        End If
    End Sub

    Private Sub TampilkanKeKartuAtas(hasil As HasilEvaluasiFuzzy, judulBox As String)
        GroupBoxAI.Text = judulBox
        LabelNilaiPedagogik.Text = hasil.Pedagogik.ToString("0.00", CultureInfo.InvariantCulture)
        LabelNilaiProfesional.Text = hasil.Profesional.ToString("0.00", CultureInfo.InvariantCulture)
        LabelNilaiKepribadian.Text = hasil.Kepribadian.ToString("0.00", CultureInfo.InvariantCulture)
        LabelNilaiSosial.Text = hasil.Sosial.ToString("0.00", CultureInfo.InvariantCulture)
        LabelSkorAkhirNilai.Text = hasil.SkorAkhir.ToString("0.00", CultureInfo.InvariantCulture)
        LabelPredikatNilai.Text = hasil.Predikat
        LabelPredikatNilai.ForeColor = WarnaPredikat(hasil.Predikat)
        TextBoxRekomendasi.Text = hasil.Rekomendasi
    End Sub

    Private Sub ResetTampilanKartu(pesan As String)
        GroupBoxAI.Text = "Hasil Evaluasi"
        LabelNilaiPedagogik.Text = "0.00"
        LabelNilaiProfesional.Text = "0.00"
        LabelNilaiKepribadian.Text = "0.00"
        LabelNilaiSosial.Text = "0.00"
        LabelSkorAkhirNilai.Text = "0.00"
        LabelPredikatNilai.Text = "-"
        LabelPredikatNilai.ForeColor = SystemColors.ControlText
        TextBoxRekomendasi.Text = pesan
    End Sub

    Private Function WarnaPredikat(predikat As String) As Color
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

    Private Sub ButtonLogout_Click(sender As Object, e As EventArgs) Handles ButtonLogout.Click, LogOutToolStripMenuItem.Click
        If isModePopupAdmin Then
            Me.Close()
            Exit Sub
        End If

        UserSession.Clear()
        Me.Close()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ButtonAkun_Click(sender As Object, e As EventArgs) Handles ButtonAkun.Click, AkunSayaToolStripMenuItem.Click
        Dim formAkun As New AkunSaya()
        formAkun.ShowDialog(Me)
    End Sub

End Class
