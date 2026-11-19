Imports MySql.Data.MySqlClient

Public Class Question

    Private Class ItemPertanyaanUI
        Public Property IdPertanyaan As Integer
        Public Property Kategori As String
        Public Property RadioButtons As List(Of RadioButton)

        Public Function DapatkanNilai() As Integer
            For Each rb As RadioButton In RadioButtons
                If rb.Checked Then
                    Return Convert.ToInt32(rb.Tag)
                End If
            Next

            Return 0
        End Function

        Public Sub Reset()
            For Each rb As RadioButton In RadioButtons
                rb.Checked = False
            Next
        End Sub
    End Class

    Public Property IdPengampu As Integer = 0

    Public Property NamaDosen As String = ""

    Public Property NamaMatkul As String = ""

    Private panelPedagogik As FlowLayoutPanel

    Private panelProfesional As FlowLayoutPanel

    Private panelKepribadian As FlowLayoutPanel

    Private panelSosial As FlowLayoutPanel

    Private ReadOnly daftarPertanyaanUI As New List(Of ItemPertanyaanUI)

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(idPengampuParam As Integer, namaDosenParam As String, namaMatkulParam As String)
        InitializeComponent()

        IdPengampu = idPengampuParam
        NamaDosen = namaDosenParam
        NamaMatkul = namaMatkulParam
    End Sub

    Private Sub Question_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen

        If Not UserSession.IsLoggedIn() Then
            MessageBox.Show("Sesi pengguna tidak valid. Silakan masuk terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If

        If Not String.IsNullOrEmpty(NamaDosen) AndAlso Not String.IsNullOrEmpty(NamaMatkul) Then
            LabelHeader.Text = "Nama Dosen: " & NamaDosen & vbCrLf &
                               "Mata Kuliah: " & NamaMatkul & vbCrLf
        End If

        InisialisasiContainerTab()
        MuatPertanyaan()
    End Sub

    Private Sub InisialisasiContainerTab()
        TabPagePendagogik.Controls.Clear()
        panelPedagogik = BuatFlowContainer(TabPagePendagogik)

        TabPagePengetahuan.Controls.Clear()
        panelProfesional = BuatFlowContainer(TabPagePengetahuan)

        TabPageKepribadian.Controls.Clear()
        panelKepribadian = BuatFlowContainer(TabPageKepribadian)

        TabPageSosial.Controls.Clear()
        panelSosial = BuatFlowContainer(TabPageSosial)
    End Sub

    Private Function BuatFlowContainer(tab As TabPage) As FlowLayoutPanel
        Dim flp As New FlowLayoutPanel()
        flp.Dock = DockStyle.Fill
        flp.AutoScroll = True
        flp.FlowDirection = FlowDirection.TopDown
        flp.WrapContents = False
        flp.Padding = New Padding(10, 10, 10, 15)

        tab.Controls.Add(flp)
        Return flp
    End Function

    Private Sub MuatPertanyaan()
        daftarPertanyaanUI.Clear()

        Dim query As String = "SELECT id, kategori, pertanyaan FROM pertanyaan WHERE aktif = TRUE ORDER BY id ASC"

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim nomorPedagogik As Integer = 1
                        Dim nomorProfesional As Integer = 1
                        Dim nomorKepribadian As Integer = 1
                        Dim nomorSosial As Integer = 1

                        While reader.Read()
                            Dim idSoal As Integer = Convert.ToInt32(reader("id"))
                            Dim kategori As String = reader("kategori").ToString().ToLower()
                            Dim teksSoal As String = reader("pertanyaan").ToString()

                            Dim targetContainer As FlowLayoutPanel = Nothing
                            Dim nomorSoal As Integer = 1

                            Select Case kategori
                                Case "pedagogik"
                                    targetContainer = panelPedagogik
                                    nomorSoal = nomorPedagogik
                                    nomorPedagogik += 1

                                Case "profesional"
                                    targetContainer = panelProfesional
                                    nomorSoal = nomorProfesional
                                    nomorProfesional += 1

                                Case "kepribadian"
                                    targetContainer = panelKepribadian
                                    nomorSoal = nomorKepribadian
                                    nomorKepribadian += 1

                                Case "sosial"
                                    targetContainer = panelSosial
                                    nomorSoal = nomorSosial
                                    nomorSosial += 1
                            End Select

                            If targetContainer IsNot Nothing Then
                                TambahItemPertanyaan(targetContainer, idSoal, kategori, nomorSoal, teksSoal)
                            End If
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat pertanyaan kuesioner: " & ex.Message, "Kesalahan Basis Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TambahItemPertanyaan(container As FlowLayoutPanel, idSoal As Integer, kategori As String, nomor As Integer, teks As String)
        Dim cardPanel As New FlowLayoutPanel()
        cardPanel.FlowDirection = FlowDirection.TopDown
        cardPanel.WrapContents = False
        cardPanel.AutoSize = True
        cardPanel.Width = 710
        cardPanel.Margin = New Padding(0, 0, 0, 16)

        Dim lblTeks As New Label()
        lblTeks.Text = nomor.ToString() & ". " & teks
        lblTeks.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
        lblTeks.MaximumSize = New Size(700, 0)
        lblTeks.AutoSize = True
        lblTeks.Margin = New Padding(0, 0, 0, 8)

        cardPanel.Controls.Add(lblTeks)

        Dim panelRadio As New FlowLayoutPanel()
        panelRadio.FlowDirection = FlowDirection.LeftToRight
        panelRadio.WrapContents = False
        panelRadio.AutoSize = True
        panelRadio.Margin = New Padding(12, 0, 0, 0)

        Dim listRadio As New List(Of RadioButton)
        Dim opsiNilai As Tuple(Of String, Integer)() = {
            Tuple.Create("Sangat Kurang", 1),
            Tuple.Create("Kurang", 2),
            Tuple.Create("Cukup", 3),
            Tuple.Create("Baik", 4),
            Tuple.Create("Sangat Baik", 5)
        }

        For Each opsi In opsiNilai
            Dim rb As New RadioButton()
            rb.Text = opsi.Item1
            rb.Tag = opsi.Item2
            rb.AutoSize = True
            rb.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            rb.Margin = New Padding(0, 0, 20, 0)
            rb.UseVisualStyleBackColor = True

            panelRadio.Controls.Add(rb)
            listRadio.Add(rb)
        Next

        cardPanel.Controls.Add(panelRadio)
        container.Controls.Add(cardPanel)

        daftarPertanyaanUI.Add(New ItemPertanyaanUI() With {
            .IdPertanyaan = idSoal,
            .Kategori = kategori,
            .RadioButtons = listRadio
        })
    End Sub

    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles ButtonReset.Click
        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin mengatur ulang semua pilihan jawaban?",
            "Konfirmasi Reset",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then
            For Each item In daftarPertanyaanUI
                item.Reset()
            Next
        End If
    End Sub

    Private Sub ButtonSubmit_Click(sender As Object, e As EventArgs) Handles ButtonSubmit.Click
        If IdPengampu <= 0 Then
            MessageBox.Show("Data dosen pengampu tidak valid.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim belumDijawab As Integer = 0

        For Each item In daftarPertanyaanUI
            If item.DapatkanNilai() = 0 Then
                belumDijawab += 1
            End If
        Next

        If belumDijawab > 0 Then
            MessageBox.Show(
                "Masih terdapat " & belumDijawab.ToString() & " butir pertanyaan yang belum diisi." & vbCrLf &
                "Seluruh " & daftarPertanyaanUI.Count.ToString() & " butir instrumen kuesioner wajib diisi sebelum dikirimkan.",
                "Peringatan Kelengkapan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Exit Sub
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin mengirimkan seluruh evaluasi untuk dosen " & NamaDosen & "?" & vbCrLf &
            "Setelah dikirim, jawaban tidak dapat diubah kembali.",
            "Konfirmasi Pengiriman",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As MySqlConnection = db.GetConnection()
                If conn Is Nothing Then Exit Sub

                Using trans As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim queryJawaban As String = "INSERT INTO jawaban (id_pengampu, id_pertanyaan, nilai) VALUES (@idPengampu, @idPertanyaan, @nilai)"

                        For Each item In daftarPertanyaanUI
                            Using cmdJawaban As New MySqlCommand(queryJawaban, conn, trans)
                                cmdJawaban.Parameters.AddWithValue("@idPengampu", IdPengampu)
                                cmdJawaban.Parameters.AddWithValue("@idPertanyaan", item.IdPertanyaan)
                                cmdJawaban.Parameters.AddWithValue("@nilai", item.DapatkanNilai())
                                cmdJawaban.ExecuteNonQuery()
                            End Using
                        Next

                        Dim queryPengisian As String = "INSERT INTO pengisian_kuesioner (id_pengampu, id_mahasiswa, tanggal_isi) VALUES (@idPengampu, @idMhs, CURDATE())"

                        Using cmdPengisian As New MySqlCommand(queryPengisian, conn, trans)
                            cmdPengisian.Parameters.AddWithValue("@idPengampu", IdPengampu)
                            cmdPengisian.Parameters.AddWithValue("@idMhs", UserSession.Id)
                            cmdPengisian.ExecuteNonQuery()
                        End Using

                        trans.Commit()

                        MessageBox.Show("Evaluasi kuesioner berhasil dikirimkan. Terima kasih atas partisipasi Anda.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    Catch ex As Exception
                        trans.Rollback()
                        MessageBox.Show("Gagal menyimpan evaluasi: " & ex.Message, "Kesalahan Basis Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan koneksi: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AkunSayaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AkunSayaToolStripMenuItem.Click
        Dim formAkun As New AkunSaya()
        formAkun.ShowDialog(Me)
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        UserSession.Clear()
        Me.Close()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub PanduanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PanduanToolStripMenuItem.Click
        MessageBox.Show("Isi seluruh butir pertanyaan pada keempat tab kompetensi (Pedagogik, Pengetahuan, Kepribadian, dan Sosial), kemudian klik tombol Submit.",
                        "Panduan Pengisian Kuesioner", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub AboutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem1.Click
        MessageBox.Show("Sistem Evaluasi Dosen Oleh Mahasiswa (EDOM)" & vbCrLf &
                        "Seluruh jawaban mahasiswa disimpan secara anonim.",
                        "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
