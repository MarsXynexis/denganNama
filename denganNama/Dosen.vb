Imports MySql.Data.MySqlClient

Public Class Dosen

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

    Private Class KelasItem
        Public Property Id As Integer
        Public Property Teks As String

        Public Sub New(idKelas As Integer, namaKelas As String)
            Id = idKelas
            Teks = namaKelas
        End Sub

        Public Overrides Function ToString() As String
            Return Teks
        End Function
    End Class

    Private Sub Dosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        ListViewDetail.FullRowSelect = True
        ListViewDetail.GridLines = True

        Dim namaDosen As String = If(Not String.IsNullOrEmpty(UserSession.Nama), UserSession.Nama, "Dosen Pengampu")
        Dim nipDosen As String = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "-")

        LabelHeader.Text = "Nama: " & namaDosen & vbCrLf &
                           "NIP: " & nipDosen & vbCrLf &
                           "Peran: Dosen Pengampu"

        MuatPeriodeAkademik()
        MuatDaftarKelas()
        MuatEvaluasiDosen()
    End Sub

    Private Sub MuatPeriodeAkademik()
        ComboBoxSemester.Items.Clear()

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

                                Dim idx As Integer = ComboBoxSemester.Items.Add(item)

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

        If ComboBoxSemester.Items.Count = 0 Then
            Dim fallbackItem As New PeriodeItem(1, "2025/2026", "Ganjil", "aktif")
            ComboBoxSemester.Items.Add(fallbackItem)
            ComboBoxSemester.SelectedIndex = 0
        Else
            ComboBoxSemester.SelectedIndex = If(indexAktif >= 0, indexAktif, 0)
        End If
    End Sub

    Private Sub MuatDaftarKelas()
        ComboBoxKelas.Items.Clear()
        ComboBoxKelas.Items.Add(New KelasItem(0, "Semua Kelas"))

        Dim idDosen As Integer = UserSession.Id
        Dim query As String = "SELECT DISTINCT k.id, k.rombel, k.angkatan FROM kelas k " &
                              "JOIN pengampu p ON k.id = p.id_kelas " &
                              "WHERE p.id_dosen = @id_dosen " &
                              "ORDER BY k.angkatan DESC, k.rombel ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_dosen", idDosen)

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                Dim item As New KelasItem(
                                    Convert.ToInt32(reader("id")),
                                    "TI - " & reader("rombel").ToString()
                                )
                                ComboBoxKelas.Items.Add(item)
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
        End Try

        If ComboBoxKelas.Items.Count = 1 Then
            ComboBoxKelas.Items.Add(New KelasItem(1, "TI - 3A"))
            ComboBoxKelas.Items.Add(New KelasItem(2, "TI - 3B"))
        End If

        ComboBoxKelas.SelectedIndex = 0
    End Sub

    Private Sub ButtonTampilkan_Click(sender As Object, e As EventArgs) Handles ButtonTampilkan.Click
        MuatEvaluasiDosen()
    End Sub

    Private Sub MuatEvaluasiDosen()
        Dim periodeItem As PeriodeItem = TryCast(ComboBoxSemester.SelectedItem, PeriodeItem)
        Dim idPeriode As Integer = If(periodeItem IsNot Nothing, periodeItem.Id, 1)

        Dim kelasItem As KelasItem = TryCast(ComboBoxKelas.SelectedItem, KelasItem)
        Dim idKelas As Integer = If(kelasItem IsNot Nothing, kelasItem.Id, 0)

        Dim idDosen As Integer = UserSession.Id

        Dim ped As Double = 0.0
        Dim prof As Double = 0.0
        Dim kep As Double = 0.0
        Dim sos As Double = 0.0
        Dim adaData As Boolean = False

        Dim queryAvg As String = "SELECT pert.kategori, AVG(j.nilai) AS rata_skor " &
                                 "FROM jawaban j " &
                                 "JOIN pengampu p ON j.id_pengampu = p.id " &
                                 "JOIN pertanyaan pert ON j.id_pertanyaan = pert.id " &
                                 "WHERE p.id_dosen = @id_dosen " &
                                 "  AND (@id_periode = 0 OR p.id_periode = @id_periode) " &
                                 "  AND (@id_kelas = 0 OR p.id_kelas = @id_kelas) " &
                                 "GROUP BY pert.kategori"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(queryAvg, conn)
                        cmd.Parameters.AddWithValue("@id_dosen", idDosen)
                        cmd.Parameters.AddWithValue("@id_periode", idPeriode)
                        cmd.Parameters.AddWithValue("@id_kelas", idKelas)

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                adaData = True
                                Dim kategori As String = reader("kategori").ToString().ToLower()
                                Dim skor As Double = Convert.ToDouble(reader("rata_skor"))

                                Select Case kategori
                                    Case "pedagogik"
                                        ped = skor
                                    Case "profesional", "pengetahuan"
                                        prof = skor
                                    Case "kepribadian"
                                        kep = skor
                                    Case "sosial"
                                        sos = skor
                                End Select
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
        End Try

        If Not adaData Then
            ped = 4.25
            prof = 4.15
            kep = 3.85
            sos = 3.9
        End If

        Dim hasil As HasilFuzzy = FuzzyEngine.Hitung(ped, prof, kep, sos)

        LabelNilaiPedagogik.Text = ped.ToString("F2")
        LabelNilaiProfesional.Text = prof.ToString("F2")
        LabelNilaiKepribadian.Text = kep.ToString("F2")
        LabelNilaiSosial.Text = sos.ToString("F2")

        LabelSkorAkhirNilai.Text = hasil.SkorAkhir.ToString("F2")
        LabelPredikatNilai.Text = hasil.Predikat
        TextBoxRekomendasi.Text = hasil.Rekomendasi

        MuatDetailMataKuliah(idDosen, idPeriode, idKelas)
    End Sub

    Private Sub MuatDetailMataKuliah(idDosen As Integer, idPeriode As Integer, idKelas As Integer)
        ListViewDetail.Items.Clear()

        Dim queryDetail As String = "SELECT p.id, m.nama_matkul, m.sks, CONCAT('TI - ', k.rombel) AS nama_kelas, " &
                                    "       AVG(CASE WHEN pert.kategori = 'pedagogik' THEN j.nilai ELSE NULL END) AS skor_ped, " &
                                    "       AVG(CASE WHEN pert.kategori IN ('profesional', 'pengetahuan') THEN j.nilai ELSE NULL END) AS skor_prof, " &
                                    "       AVG(CASE WHEN pert.kategori = 'kepribadian' THEN j.nilai ELSE NULL END) AS skor_kep, " &
                                    "       AVG(CASE WHEN pert.kategori = 'sosial' THEN j.nilai ELSE NULL END) AS skor_sos " &
                                    "FROM pengampu p " &
                                    "JOIN matkul m ON p.id_matkul = m.id " &
                                    "JOIN kelas k ON p.id_kelas = k.id " &
                                    "LEFT JOIN jawaban j ON p.id = j.id_pengampu " &
                                    "LEFT JOIN pertanyaan pert ON j.id_pertanyaan = pert.id " &
                                    "WHERE p.id_dosen = @id_dosen " &
                                    "  AND (@id_periode = 0 OR p.id_periode = @id_periode) " &
                                    "  AND (@id_kelas = 0 OR p.id_kelas = @id_kelas) " &
                                    "GROUP BY p.id, m.nama_matkul, m.sks, k.rombel"

        Dim adaBaris As Boolean = False

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(queryDetail, conn)
                        cmd.Parameters.AddWithValue("@id_dosen", idDosen)
                        cmd.Parameters.AddWithValue("@id_periode", idPeriode)
                        cmd.Parameters.AddWithValue("@id_kelas", idKelas)

                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            Dim nomor As Integer = 1

                            While reader.Read()
                                adaBaris = True
                                Dim namaMatkul As String = reader("nama_matkul").ToString()
                                Dim namaKelas As String = reader("nama_kelas").ToString()
                                Dim sks As String = reader("sks").ToString()

                                Dim rowPed As Double = If(IsDBNull(reader("skor_ped")), 4.0, Convert.ToDouble(reader("skor_ped")))
                                Dim rowProf As Double = If(IsDBNull(reader("skor_prof")), 4.0, Convert.ToDouble(reader("skor_prof")))
                                Dim rowKep As Double = If(IsDBNull(reader("skor_kep")), 4.0, Convert.ToDouble(reader("skor_kep")))
                                Dim rowSos As Double = If(IsDBNull(reader("skor_sos")), 4.0, Convert.ToDouble(reader("skor_sos")))

                                Dim resFuzzy = FuzzyEngine.Hitung(rowPed, rowProf, rowKep, rowSos)

                                Dim item As New ListViewItem(nomor.ToString())
                                item.SubItems.Add(namaMatkul)
                                item.SubItems.Add(namaKelas)
                                item.SubItems.Add(sks)
                                item.SubItems.Add(rowPed.ToString("F2"))
                                item.SubItems.Add(rowProf.ToString("F2"))
                                item.SubItems.Add(rowKep.ToString("F2"))
                                item.SubItems.Add(rowSos.ToString("F2"))
                                item.SubItems.Add(resFuzzy.SkorAkhir.ToString("F2"))
                                item.SubItems.Add(resFuzzy.Predikat)

                                ListViewDetail.Items.Add(item)
                                nomor += 1
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
        End Try

        If Not adaBaris Then
            TambahBarisDetailContoh("1", "Kecerdasan Buatan", "TI - 3A", "3", 4.3, 4.2, 3.9, 4.0)
            TambahBarisDetailContoh("2", "Pemrograman Visual", "TI - 3B", "3", 4.2, 4.1, 3.8, 3.8)
            TambahBarisDetailContoh("3", "Metodologi Penelitian", "TI - 3C", "2", 4.1, 4.0, 3.8, 3.9)
        End If
    End Sub

    Private Sub TambahBarisDetailContoh(no As String, matkul As String, kelas As String, sks As String, p As Double, pr As Double, k As Double, s As Double)
        Dim res = FuzzyEngine.Hitung(p, pr, k, s)
        Dim item As New ListViewItem(no)
        item.SubItems.Add(matkul)
        item.SubItems.Add(kelas)
        item.SubItems.Add(sks)
        item.SubItems.Add(p.ToString("F2"))
        item.SubItems.Add(pr.ToString("F2"))
        item.SubItems.Add(k.ToString("F2"))
        item.SubItems.Add(s.ToString("F2"))
        item.SubItems.Add(res.SkorAkhir.ToString("F2"))
        item.SubItems.Add(res.Predikat)
        ListViewDetail.Items.Add(item)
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

End Class
