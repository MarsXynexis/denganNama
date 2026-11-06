Imports MySql.Data.MySqlClient

Public Class Question

    Private Class ItemPertanyaan
        Public Property Id As Integer
        Public Property Kategori As String
        Public Property Nomor As Integer
        Public Property Teks As String
        Public Property Skor As Integer = 0
        Public Property RadioOptions As New List(Of RadioButton)()

        Public Sub New(idPertanyaan As Integer, kategoriPertanyaan As String, nomorUrut As Integer, teksPertanyaan As String)
            Id = idPertanyaan
            Kategori = kategoriPertanyaan
            Nomor = nomorUrut
            Teks = teksPertanyaan
        End Sub
    End Class

    Private idPengampu As Integer = 0

    Private namaDosen As String = "Ibra Setiawadiawan, M.Kom."

    Private namaMatkul As String = "Kecerdasan Buatan"

    Private daftarPertanyaan As New List(Of ItemPertanyaan)()

    Private panelPengetahuan As FlowLayoutPanel

    Private panelKepribadian As FlowLayoutPanel

    Private panelSosial As FlowLayoutPanel

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(id As Integer, dosen As String, matkul As String)
        InitializeComponent()
        idPengampu = id
        namaDosen = dosen
        namaMatkul = matkul
    End Sub

    Private Sub Question_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen

        Dim namaMhs As String = If(Not String.IsNullOrEmpty(UserSession.Nama), UserSession.Nama, "Mahasiswa")
        Dim nimMhs As String = If(Not String.IsNullOrEmpty(UserSession.Username), UserSession.Username, "-")

        LabelHeader.Text = "Nama Dosen: " & namaDosen & vbCrLf &
                           "Mata Kuliah: " & namaMatkul & vbCrLf &
                           "Mahasiswa: " & namaMhs & " (" & nimMhs & ")"

        InisialisasiPanelTabs()
        MuatDaftarPertanyaan()
    End Sub

    Private Sub InisialisasiPanelTabs()
        PanelPendagogik.Controls.Clear()
        PanelPendagogik.AutoScroll = True
        PanelPendagogik.WrapContents = False
        PanelPendagogik.FlowDirection = FlowDirection.TopDown

        TabPagePengetahuan.Text = "Profesional"

        panelPengetahuan = New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .WrapContents = False,
            .FlowDirection = FlowDirection.TopDown
        }
        TabPagePengetahuan.Controls.Clear()
        TabPagePengetahuan.Controls.Add(panelPengetahuan)

        panelKepribadian = New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .WrapContents = False,
            .FlowDirection = FlowDirection.TopDown
        }
        TabPageKepribadian.Controls.Clear()
        TabPageKepribadian.Controls.Add(panelKepribadian)

        panelSosial = New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .WrapContents = False,
            .FlowDirection = FlowDirection.TopDown
        }
        TabPageSosial.Controls.Clear()
        TabPageSosial.Controls.Add(panelSosial)
    End Sub

    Private Sub MuatDaftarPertanyaan()
        daftarPertanyaan.Clear()

        Dim query As String = "SELECT id, kategori, nomor_urut, teks_pertanyaan FROM pertanyaan WHERE aktif = TRUE ORDER BY kategori ASC, nomor_urut ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn IsNot Nothing Then
                    Using cmd As New MySqlCommand(query, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                Dim item As New ItemPertanyaan(
                                    Convert.ToInt32(reader("id")),
                                    reader("kategori").ToString().ToLower(),
                                    Convert.ToInt32(reader("nomor_urut")),
                                    reader("teks_pertanyaan").ToString()
                                )
                                daftarPertanyaan.Add(item)
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
        End Try

        If daftarPertanyaan.Count = 0 Then
            MuatPertanyaanStandarPNJ()
        End If

        For Each item In daftarPertanyaan
            Dim panelItem As Panel = BuatPanelPertanyaan(item)

            Select Case item.Kategori
                Case "pedagogik"
                    PanelPendagogik.Controls.Add(panelItem)
                Case "profesional", "pengetahuan"
                    panelPengetahuan.Controls.Add(panelItem)
                Case "kepribadian"
                    panelKepribadian.Controls.Add(panelItem)
                Case "sosial"
                    panelSosial.Controls.Add(panelItem)
            End Select
        Next
    End Sub

    Private Sub MuatPertanyaanStandarPNJ()
        Dim pertanyaanPedagogik As String() = {
            "Kesiapan memberikan kuliah dan/atau praktek/praktikum",
            "Keteraturan dan ketertiban penyelenggaraan perkuliahan",
            "Kemampuan menghidupkan suasana kelas",
            "Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas",
            "Pemanfaatan media dan teknologi pembelajaran",
            "Keanekaragaman cara pengukuran/penilaian hasil belajar",
            "Pemberian umpan balik terhadap tugas/penilaian",
            "Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah",
            "Kesesuaian nilai yang diberikan dengan hasil belajar"
        }

        Dim pertanyaanProfesional As String() = {
            "Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi",
            "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain",
            "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan",
            "Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)",
            "Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan",
            "Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen",
            "Kemampuan menggunakan beragam teknologi komunikasi",
            "Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Rencana Pembelajaran Semester (RPS)"
        }

        Dim pertanyaanKepribadian As String() = {
            "Kearifan dalam mengambil keputusan",
            "Satu kata dan tindakan",
            "Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi",
            "Adil dalam memperlakukan mahasiswa",
            "Menjadi contoh dalam bersikap dan berperilaku",
            "Kewibawaan sebagai pribadi dosen"
        }

        Dim pertanyaanSosial As String() = {
            "Kemampuan menyampaikan pendapat",
            "Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa",
            "Mengenal dengan baik mahasiswa yang mengikuti kuliahnya",
            "Toleransi terhadap keberagaman mahasiswa"
        }

        Dim idCounter As Integer = 1

        For i As Integer = 0 To pertanyaanPedagogik.Length - 1
            daftarPertanyaan.Add(New ItemPertanyaan(idCounter, "pedagogik", i + 1, pertanyaanPedagogik(i)))
            idCounter += 1
        Next

        For i As Integer = 0 To pertanyaanProfesional.Length - 1
            daftarPertanyaan.Add(New ItemPertanyaan(idCounter, "profesional", i + 1, pertanyaanProfesional(i)))
            idCounter += 1
        Next

        For i As Integer = 0 To pertanyaanKepribadian.Length - 1
            daftarPertanyaan.Add(New ItemPertanyaan(idCounter, "kepribadian", i + 1, pertanyaanKepribadian(i)))
            idCounter += 1
        Next

        For i As Integer = 0 To pertanyaanSosial.Length - 1
            daftarPertanyaan.Add(New ItemPertanyaan(idCounter, "sosial", i + 1, pertanyaanSosial(i)))
            idCounter += 1
        Next
    End Sub

    Private Function BuatPanelPertanyaan(item As ItemPertanyaan) As Panel
        Dim pnl As New Panel With {
            .Size = New Size(720, 110),
            .Margin = New Padding(5)
        }

        Dim lbl As New Label With {
            .Location = New Point(10, 8),
            .Size = New Size(700, 42),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .Text = item.Nomor.ToString() & ". " & item.Teks
        }
        pnl.Controls.Add(lbl)

        Dim pnlRadio As New FlowLayoutPanel With {
            .Location = New Point(10, 55),
            .Size = New Size(700, 45),
            .FlowDirection = FlowDirection.LeftToRight
        }

        Dim opsiTeks As String() = {
            "1 - Sangat Kurang",
            "2 - Kurang",
            "3 - Cukup",
            "4 - Baik",
            "5 - Sangat Baik"
        }

        For skor As Integer = 1 To 5
            Dim rb As New RadioButton With {
                .Text = opsiTeks(skor - 1),
                .Tag = skor,
                .AutoSize = True,
                .Margin = New Padding(0, 0, 16, 0),
                .UseVisualStyleBackColor = True
            }

            Dim skorVal As Integer = skor
            AddHandler rb.CheckedChanged,
                Sub(s, ev)
                    Dim senderRb As RadioButton = TryCast(s, RadioButton)
                    If senderRb IsNot Nothing AndAlso senderRb.Checked Then
                        item.Skor = skorVal
                    End If
                End Sub

            item.RadioOptions.Add(rb)
            pnlRadio.Controls.Add(rb)
        Next

        pnl.Controls.Add(pnlRadio)
        Return pnl
    End Function

    Private Sub ButtonSubmit_Click(sender As Object, e As EventArgs) Handles ButtonSubmit.Click
        For Each item In daftarPertanyaan
            If item.Skor = 0 Then
                Select Case item.Kategori
                    Case "pedagogik"
                        TabControl.SelectedTab = TabPagePendagogik
                    Case "profesional", "pengetahuan"
                        TabControl.SelectedTab = TabPagePengetahuan
                    Case "kepribadian"
                        TabControl.SelectedTab = TabPageKepribadian
                    Case "sosial"
                        TabControl.SelectedTab = TabPageSosial
                End Select

                MessageBox.Show("Seluruh 27 butir kuesioner wajib diisi sebelum disimpan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Next

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin mengirim jawaban evaluasi untuk dosen " & namaDosen & "? Jawaban yang sudah dikirim tidak dapat diubah.",
            "Konfirmasi Pengiriman",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Exit Sub

        SimpanKuesioner()
    End Sub

    Private Sub SimpanKuesioner()
        Dim idMahasiswa As Integer = UserSession.Id

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Dim queryCek As String = "SELECT id FROM pengisian_kuesioner WHERE id_mahasiswa = @mhs AND id_pengampu = @pengampu LIMIT 1"
                Using cmdCek As New MySqlCommand(queryCek, conn)
                    cmdCek.Parameters.AddWithValue("@mhs", idMahasiswa)
                    cmdCek.Parameters.AddWithValue("@pengampu", idPengampu)

                    Dim hasilCek = cmdCek.ExecuteScalar()
                    If hasilCek IsNot Nothing Then
                        MessageBox.Show("Anda sudah pernah mengirim evaluasi untuk dosen pengampu ini.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                        Exit Sub
                    End If
                End Using

                Using trans As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim queryInsertPengisian As String = "INSERT INTO pengisian_kuesioner (id_mahasiswa, id_pengampu, status, submitted_at) VALUES (@mhs, @pengampu, 'submitted', NOW())"
                        Dim idPengisian As Long = 0

                        Using cmdPengisian As New MySqlCommand(queryInsertPengisian, conn, trans)
                            cmdPengisian.Parameters.AddWithValue("@mhs", idMahasiswa)
                            cmdPengisian.Parameters.AddWithValue("@pengampu", idPengampu)
                            cmdPengisian.ExecuteNonQuery()
                            idPengisian = cmdPengisian.LastInsertedId
                        End Using

                        Dim queryInsertJawaban As String = "INSERT INTO jawaban (id_pengisian, id_pertanyaan, skor, created_at) VALUES (@pengisian, @pertanyaan, @skor, NOW())"

                        For Each item In daftarPertanyaan
                            Using cmdJawaban As New MySqlCommand(queryInsertJawaban, conn, trans)
                                cmdJawaban.Parameters.AddWithValue("@pengisian", idPengisian)
                                cmdJawaban.Parameters.AddWithValue("@pertanyaan", item.Id)
                                cmdJawaban.Parameters.AddWithValue("@skor", item.Skor)
                                cmdJawaban.ExecuteNonQuery()
                            End Using
                        Next

                        trans.Commit()
                        MessageBox.Show("Kuesioner evaluasi dosen berhasil disimpan. Terima kasih atas partisipasi Anda.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    Catch exTrans As Exception
                        trans.Rollback()
                        MessageBox.Show("Gagal menyimpan jawaban: " & exTrans.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles ButtonReset.Click
        For Each item In daftarPertanyaan
            item.Skor = 0
            For Each rb In item.RadioOptions
                rb.Checked = False
            Next
        Next

        TabControl.SelectedIndex = 0
        MessageBox.Show("Seluruh pilihan jawaban telah direset.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub AkunSayaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AkunSayaToolStripMenuItem.Click
        Dim formAkun As New AkunSaya()
        formAkun.ShowDialog(Me)
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        UserSession.Clear()

        Dim formLogin As New Login()
        formLogin.Show()
        Me.Close()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub PanduanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PanduanToolStripMenuItem.Click, AboutToolStripMenuItem1.Click
        MessageBox.Show("Beri nilai pada masing-masing butir pernyataan dengan skala:" & vbCrLf &
                        "1 = Sangat Kurang" & vbCrLf &
                        "2 = Kurang" & vbCrLf &
                        "3 = Cukup" & vbCrLf &
                        "4 = Baik" & vbCrLf &
                        "5 = Sangat Baik" & vbCrLf & vbCrLf &
                        "Pastikan seluruh 27 pertanyaan pada 4 tab kompetensi terisi sebelum mengirim.",
                        "Panduan Pengisian Kuesioner", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
