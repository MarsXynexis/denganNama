Imports MySql.Data.MySqlClient

Public Class Admin

    Private Sub Admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.IsNullOrEmpty(UserSession.Nama) Then
            LabelHeader.Text = "Nama: " & UserSession.Nama & vbCrLf & "Jurusan: Teknik Informatika dan Komputer" & vbCrLf & "NIP: " & UserSession.Username
        End If

        MuatDaftarKelas()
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

    Private Sub ButtoneditMhs_Click(sender As Object, e As EventArgs) Handles ButtoneditMhs.Click

    End Sub

End Class
