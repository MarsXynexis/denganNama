<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DetailKelas
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        GroupBoxInfo = New GroupBox()
        LabelNamaKelas = New Label()
        LabelProdi = New Label()
        LabelAngkatan = New Label()
        LabelTotalMahasiswa = New Label()
        ButtonTutup = New Button()
        TabControlDetail = New TabControl()
        TabPageMahasiswa = New TabPage()
        TextBoxCariMhs = New TextBox()
        ButtonCariMhs = New Button()
        ButtonRefreshMhs = New Button()
        ButtonTambahMhs = New Button()
        ButtonEditMhs = New Button()
        ButtonHapusMhs = New Button()
        ListViewMhs = New ListView()
        colMhsNo = New ColumnHeader()
        colMhsNim = New ColumnHeader()
        colMhsNama = New ColumnHeader()
        colMhsStatus = New ColumnHeader()
        TabPageMatkul = New TabPage()
        GroupBoxPenugasan = New GroupBox()
        LabelMatkul = New Label()
        ComboBoxMatkul = New ComboBox()
        ButtonTambahMatkul = New Button()
        LabelDosen = New Label()
        ComboBoxDosen = New ComboBox()
        LabelPeriode = New Label()
        ComboBoxPeriode = New ComboBox()
        ButtonSimpanPengampu = New Button()
        ButtonHapusPengampu = New Button()
        LabelFilterSemester = New Label()
        ComboBoxFilterSemester = New ComboBox()
        ButtonResetFilter = New Button()
        ListViewPengampu = New ListView()
        colPengampuNo = New ColumnHeader()
        colPengampuKodeMK = New ColumnHeader()
        colPengampuNamaMK = New ColumnHeader()
        colPengampuSks = New ColumnHeader()
        colPengampuDosen = New ColumnHeader()
        colPengampuPeriode = New ColumnHeader()
        GroupBoxInfo.SuspendLayout()
        TabControlDetail.SuspendLayout()
        TabPageMahasiswa.SuspendLayout()
        TabPageMatkul.SuspendLayout()
        GroupBoxPenugasan.SuspendLayout()
        SuspendLayout()

        GroupBoxInfo.Controls.Add(LabelNamaKelas)
        GroupBoxInfo.Controls.Add(LabelProdi)
        GroupBoxInfo.Controls.Add(LabelAngkatan)
        GroupBoxInfo.Controls.Add(LabelTotalMahasiswa)
        GroupBoxInfo.Controls.Add(ButtonTutup)
        GroupBoxInfo.Location = New Point(18, 15)
        GroupBoxInfo.Margin = New Padding(4)
        GroupBoxInfo.Name = "GroupBoxInfo"
        GroupBoxInfo.Padding = New Padding(4)
        GroupBoxInfo.Size = New Size(1064, 90)
        GroupBoxInfo.TabIndex = 0
        GroupBoxInfo.TabStop = False
        GroupBoxInfo.Text = "Informasi Kelas"

        LabelNamaKelas.AutoSize = True
        LabelNamaKelas.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point)
        LabelNamaKelas.Location = New Point(20, 28)
        LabelNamaKelas.Margin = New Padding(4, 0, 4, 0)
        LabelNamaKelas.Name = "LabelNamaKelas"
        LabelNamaKelas.Size = New Size(130, 25)
        LabelNamaKelas.TabIndex = 0
        LabelNamaKelas.Text = "Kelas: -"

        LabelProdi.AutoSize = True
        LabelProdi.Location = New Point(20, 56)
        LabelProdi.Margin = New Padding(4, 0, 4, 0)
        LabelProdi.Name = "LabelProdi"
        LabelProdi.Size = New Size(116, 20)
        LabelProdi.TabIndex = 1
        LabelProdi.Text = "Program Studi: -"

        LabelAngkatan.AutoSize = True
        LabelAngkatan.Location = New Point(450, 28)
        LabelAngkatan.Margin = New Padding(4, 0, 4, 0)
        LabelAngkatan.Name = "LabelAngkatan"
        LabelAngkatan.Size = New Size(86, 20)
        LabelAngkatan.TabIndex = 2
        LabelAngkatan.Text = "Angkatan: -"

        LabelTotalMahasiswa.AutoSize = True
        LabelTotalMahasiswa.Location = New Point(450, 56)
        LabelTotalMahasiswa.Margin = New Padding(4, 0, 4, 0)
        LabelTotalMahasiswa.Name = "LabelTotalMahasiswa"
        LabelTotalMahasiswa.Size = New Size(196, 20)
        LabelTotalMahasiswa.TabIndex = 3
        LabelTotalMahasiswa.Text = "Total Mahasiswa: 0 Terdaftar"

        ButtonTutup.Location = New Point(930, 28)
        ButtonTutup.Margin = New Padding(4)
        ButtonTutup.Name = "ButtonTutup"
        ButtonTutup.Size = New Size(115, 36)
        ButtonTutup.TabIndex = 4
        ButtonTutup.Text = "Kembali"
        ButtonTutup.UseVisualStyleBackColor = True

        TabControlDetail.Controls.Add(TabPageMahasiswa)
        TabControlDetail.Controls.Add(TabPageMatkul)
        TabControlDetail.Location = New Point(18, 115)
        TabControlDetail.Margin = New Padding(4)
        TabControlDetail.Name = "TabControlDetail"
        TabControlDetail.SelectedIndex = 0
        TabControlDetail.Size = New Size(1064, 580)
        TabControlDetail.TabIndex = 1

        TabPageMahasiswa.Controls.Add(TextBoxCariMhs)
        TabPageMahasiswa.Controls.Add(ButtonCariMhs)
        TabPageMahasiswa.Controls.Add(ButtonRefreshMhs)
        TabPageMahasiswa.Controls.Add(ButtonTambahMhs)
        TabPageMahasiswa.Controls.Add(ButtonEditMhs)
        TabPageMahasiswa.Controls.Add(ButtonHapusMhs)
        TabPageMahasiswa.Controls.Add(ListViewMhs)
        TabPageMahasiswa.Location = New Point(4, 29)
        TabPageMahasiswa.Margin = New Padding(4)
        TabPageMahasiswa.Name = "TabPageMahasiswa"
        TabPageMahasiswa.Padding = New Padding(4)
        TabPageMahasiswa.Size = New Size(1056, 547)
        TabPageMahasiswa.TabIndex = 0
        TabPageMahasiswa.Text = "Daftar Mahasiswa"
        TabPageMahasiswa.UseVisualStyleBackColor = True

        TextBoxCariMhs.Location = New Point(15, 18)
        TextBoxCariMhs.Margin = New Padding(4)
        TextBoxCariMhs.Name = "TextBoxCariMhs"
        TextBoxCariMhs.PlaceholderText = "Cari NIM / Nama Mahasiswa"
        TextBoxCariMhs.Size = New Size(320, 27)
        TextBoxCariMhs.TabIndex = 0

        ButtonCariMhs.Location = New Point(345, 16)
        ButtonCariMhs.Margin = New Padding(4)
        ButtonCariMhs.Name = "ButtonCariMhs"
        ButtonCariMhs.Size = New Size(85, 32)
        ButtonCariMhs.TabIndex = 1
        ButtonCariMhs.Text = "Cari"
        ButtonCariMhs.UseVisualStyleBackColor = True

        ButtonRefreshMhs.Location = New Point(438, 16)
        ButtonRefreshMhs.Margin = New Padding(4)
        ButtonRefreshMhs.Name = "ButtonRefreshMhs"
        ButtonRefreshMhs.Size = New Size(95, 32)
        ButtonRefreshMhs.TabIndex = 2
        ButtonRefreshMhs.Text = "Segarkan"
        ButtonRefreshMhs.UseVisualStyleBackColor = True

        ButtonTambahMhs.Location = New Point(630, 16)
        ButtonTambahMhs.Margin = New Padding(4)
        ButtonTambahMhs.Name = "ButtonTambahMhs"
        ButtonTambahMhs.Size = New Size(130, 32)
        ButtonTambahMhs.TabIndex = 3
        ButtonTambahMhs.Text = "Tambah Mhs"
        ButtonTambahMhs.UseVisualStyleBackColor = True

        ButtonEditMhs.Location = New Point(768, 16)
        ButtonEditMhs.Margin = New Padding(4)
        ButtonEditMhs.Name = "ButtonEditMhs"
        ButtonEditMhs.Size = New Size(120, 32)
        ButtonEditMhs.TabIndex = 4
        ButtonEditMhs.Text = "Edit Mhs"
        ButtonEditMhs.UseVisualStyleBackColor = True

        ButtonHapusMhs.Location = New Point(896, 16)
        ButtonHapusMhs.Margin = New Padding(4)
        ButtonHapusMhs.Name = "ButtonHapusMhs"
        ButtonHapusMhs.Size = New Size(120, 32)
        ButtonHapusMhs.TabIndex = 5
        ButtonHapusMhs.Text = "Hapus Mhs"
        ButtonHapusMhs.UseVisualStyleBackColor = True

        ListViewMhs.Columns.AddRange(New ColumnHeader() {colMhsNo, colMhsNim, colMhsNama, colMhsStatus})
        ListViewMhs.FullRowSelect = True
        ListViewMhs.GridLines = True
        ListViewMhs.Location = New Point(15, 60)
        ListViewMhs.Margin = New Padding(4)
        ListViewMhs.Name = "ListViewMhs"
        ListViewMhs.Size = New Size(1025, 465)
        ListViewMhs.TabIndex = 6
        ListViewMhs.UseCompatibleStateImageBehavior = False
        ListViewMhs.View = View.Details

        colMhsNo.Text = "No"
        colMhsNo.Width = 50

        colMhsNim.Text = "NIM"
        colMhsNim.Width = 160

        colMhsNama.Text = "Nama Mahasiswa"
        colMhsNama.Width = 500

        colMhsStatus.Text = "Status Akun"
        colMhsStatus.Width = 160

        TabPageMatkul.Controls.Add(GroupBoxPenugasan)
        TabPageMatkul.Controls.Add(LabelFilterSemester)
        TabPageMatkul.Controls.Add(ComboBoxFilterSemester)
        TabPageMatkul.Controls.Add(ButtonResetFilter)
        TabPageMatkul.Controls.Add(ListViewPengampu)
        TabPageMatkul.Location = New Point(4, 29)
        TabPageMatkul.Margin = New Padding(4)
        TabPageMatkul.Name = "TabPageMatkul"
        TabPageMatkul.Padding = New Padding(4)
        TabPageMatkul.Size = New Size(1056, 547)
        TabPageMatkul.TabIndex = 1
        TabPageMatkul.Text = "Mata Kuliah dan Dosen Pengampu"
        TabPageMatkul.UseVisualStyleBackColor = True

        GroupBoxPenugasan.Controls.Add(LabelMatkul)
        GroupBoxPenugasan.Controls.Add(ComboBoxMatkul)
        GroupBoxPenugasan.Controls.Add(ButtonTambahMatkul)
        GroupBoxPenugasan.Controls.Add(LabelDosen)
        GroupBoxPenugasan.Controls.Add(ComboBoxDosen)
        GroupBoxPenugasan.Controls.Add(LabelPeriode)
        GroupBoxPenugasan.Controls.Add(ComboBoxPeriode)
        GroupBoxPenugasan.Controls.Add(ButtonSimpanPengampu)
        GroupBoxPenugasan.Controls.Add(ButtonHapusPengampu)
        GroupBoxPenugasan.Location = New Point(15, 12)
        GroupBoxPenugasan.Margin = New Padding(4)
        GroupBoxPenugasan.Name = "GroupBoxPenugasan"
        GroupBoxPenugasan.Padding = New Padding(4)
        GroupBoxPenugasan.Size = New Size(1025, 130)
        GroupBoxPenugasan.TabIndex = 0
        GroupBoxPenugasan.TabStop = False
        GroupBoxPenugasan.Text = "Input Penugasan Mata Kuliah dan Dosen Pengampu"

        LabelMatkul.AutoSize = True
        LabelMatkul.Location = New Point(20, 32)
        LabelMatkul.Margin = New Padding(4, 0, 4, 0)
        LabelMatkul.Name = "LabelMatkul"
        LabelMatkul.Size = New Size(90, 20)
        LabelMatkul.TabIndex = 0
        LabelMatkul.Text = "Mata Kuliah:"

        ComboBoxMatkul.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxMatkul.FormattingEnabled = True
        ComboBoxMatkul.Location = New Point(150, 28)
        ComboBoxMatkul.Margin = New Padding(4)
        ComboBoxMatkul.Name = "ComboBoxMatkul"
        ComboBoxMatkul.Size = New Size(225, 28)
        ComboBoxMatkul.TabIndex = 1

        ButtonTambahMatkul.Location = New Point(381, 27)
        ButtonTambahMatkul.Margin = New Padding(4)
        ButtonTambahMatkul.Name = "ButtonTambahMatkul"
        ButtonTambahMatkul.Size = New Size(95, 30)
        ButtonTambahMatkul.TabIndex = 8
        ButtonTambahMatkul.Text = "+ Matkul"
        ButtonTambahMatkul.UseVisualStyleBackColor = True

        LabelDosen.AutoSize = True
        LabelDosen.Location = New Point(500, 32)
        LabelDosen.Margin = New Padding(4, 0, 4, 0)
        LabelDosen.Name = "LabelDosen"
        LabelDosen.Size = New Size(125, 20)
        LabelDosen.TabIndex = 2
        LabelDosen.Text = "Dosen Pengampu:"

        ComboBoxDosen.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxDosen.FormattingEnabled = True
        ComboBoxDosen.Location = New Point(650, 28)
        ComboBoxDosen.Margin = New Padding(4)
        ComboBoxDosen.Name = "ComboBoxDosen"
        ComboBoxDosen.Size = New Size(345, 28)
        ComboBoxDosen.TabIndex = 3

        LabelPeriode.AutoSize = True
        LabelPeriode.Location = New Point(20, 78)
        LabelPeriode.Margin = New Padding(4, 0, 4, 0)
        LabelPeriode.Name = "LabelPeriode"
        LabelPeriode.Size = New Size(125, 20)
        LabelPeriode.TabIndex = 4
        LabelPeriode.Text = "Periode Semester:"

        ComboBoxPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxPeriode.FormattingEnabled = True
        ComboBoxPeriode.Location = New Point(150, 74)
        ComboBoxPeriode.Margin = New Padding(4)
        ComboBoxPeriode.Name = "ComboBoxPeriode"
        ComboBoxPeriode.Size = New Size(320, 28)
        ComboBoxPeriode.TabIndex = 5

        ButtonSimpanPengampu.Location = New Point(650, 72)
        ButtonSimpanPengampu.Margin = New Padding(4)
        ButtonSimpanPengampu.Name = "ButtonSimpanPengampu"
        ButtonSimpanPengampu.Size = New Size(165, 34)
        ButtonSimpanPengampu.TabIndex = 6
        ButtonSimpanPengampu.Text = "Simpan Penugasan"
        ButtonSimpanPengampu.UseVisualStyleBackColor = True

        ButtonHapusPengampu.Location = New Point(830, 72)
        ButtonHapusPengampu.Margin = New Padding(4)
        ButtonHapusPengampu.Name = "ButtonHapusPengampu"
        ButtonHapusPengampu.Size = New Size(165, 34)
        ButtonHapusPengampu.TabIndex = 7
        ButtonHapusPengampu.Text = "Hapus Penugasan"
        ButtonHapusPengampu.UseVisualStyleBackColor = True

        LabelFilterSemester.AutoSize = True
        LabelFilterSemester.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point)
        LabelFilterSemester.Location = New Point(15, 158)
        LabelFilterSemester.Margin = New Padding(4, 0, 4, 0)
        LabelFilterSemester.Name = "LabelFilterSemester"
        LabelFilterSemester.Size = New Size(122, 20)
        LabelFilterSemester.TabIndex = 1
        LabelFilterSemester.Text = "Filter Semester:"

        ComboBoxFilterSemester.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxFilterSemester.FormattingEnabled = True
        ComboBoxFilterSemester.Location = New Point(150, 154)
        ComboBoxFilterSemester.Margin = New Padding(4)
        ComboBoxFilterSemester.Name = "ComboBoxFilterSemester"
        ComboBoxFilterSemester.Size = New Size(320, 28)
        ComboBoxFilterSemester.TabIndex = 2

        ButtonResetFilter.Location = New Point(480, 152)
        ButtonResetFilter.Margin = New Padding(4)
        ButtonResetFilter.Name = "ButtonResetFilter"
        ButtonResetFilter.Size = New Size(140, 32)
        ButtonResetFilter.TabIndex = 3
        ButtonResetFilter.Text = "Tampilkan Semua"
        ButtonResetFilter.UseVisualStyleBackColor = True

        ListViewPengampu.Columns.AddRange(New ColumnHeader() {colPengampuNo, colPengampuKodeMK, colPengampuNamaMK, colPengampuSks, colPengampuDosen, colPengampuPeriode})
        ListViewPengampu.FullRowSelect = True
        ListViewPengampu.GridLines = True
        ListViewPengampu.Location = New Point(15, 195)
        ListViewPengampu.Margin = New Padding(4)
        ListViewPengampu.Name = "ListViewPengampu"
        ListViewPengampu.Size = New Size(1025, 335)
        ListViewPengampu.TabIndex = 4
        ListViewPengampu.UseCompatibleStateImageBehavior = False
        ListViewPengampu.View = View.Details

        colPengampuNo.Text = "No"
        colPengampuNo.Width = 50

        colPengampuKodeMK.Text = "Kode MK"
        colPengampuKodeMK.Width = 100

        colPengampuNamaMK.Text = "Nama Mata Kuliah"
        colPengampuNamaMK.Width = 320

        colPengampuSks.Text = "SKS"
        colPengampuSks.Width = 60

        colPengampuDosen.Text = "Dosen Pengampu"
        colPengampuDosen.Width = 310

        colPengampuPeriode.Text = "Periode Semester"
        colPengampuPeriode.Width = 180

        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1100, 715)
        Controls.Add(TabControlDetail)
        Controls.Add(GroupBoxInfo)
        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(4)
        MaximizeBox = False
        Name = "DetailKelas"
        StartPosition = FormStartPosition.CenterParent
        Text = "Detail Kelas & Penugasan Pengampu"
        GroupBoxInfo.ResumeLayout(False)
        GroupBoxInfo.PerformLayout()
        TabControlDetail.ResumeLayout(False)
        TabPageMahasiswa.ResumeLayout(False)
        TabPageMahasiswa.PerformLayout()
        TabPageMatkul.ResumeLayout(False)
        TabPageMatkul.PerformLayout()
        GroupBoxPenugasan.ResumeLayout(False)
        GroupBoxPenugasan.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBoxInfo As GroupBox
    Friend WithEvents LabelNamaKelas As Label
    Friend WithEvents LabelProdi As Label
    Friend WithEvents LabelAngkatan As Label
    Friend WithEvents LabelTotalMahasiswa As Label
    Friend WithEvents ButtonTutup As Button
    Friend WithEvents TabControlDetail As TabControl
    Friend WithEvents TabPageMahasiswa As TabPage
    Friend WithEvents TabPageMatkul As TabPage
    Friend WithEvents TextBoxCariMhs As TextBox
    Friend WithEvents ButtonCariMhs As Button
    Friend WithEvents ButtonRefreshMhs As Button
    Friend WithEvents ButtonTambahMhs As Button
    Friend WithEvents ButtonEditMhs As Button
    Friend WithEvents ButtonHapusMhs As Button
    Friend WithEvents ListViewMhs As ListView
    Friend WithEvents colMhsNo As ColumnHeader
    Friend WithEvents colMhsNim As ColumnHeader
    Friend WithEvents colMhsNama As ColumnHeader
    Friend WithEvents colMhsStatus As ColumnHeader
    Friend WithEvents GroupBoxPenugasan As GroupBox
    Friend WithEvents LabelMatkul As Label
    Friend WithEvents ComboBoxMatkul As ComboBox
    Friend WithEvents ButtonTambahMatkul As Button
    Friend WithEvents LabelDosen As Label
    Friend WithEvents ComboBoxDosen As ComboBox
    Friend WithEvents LabelPeriode As Label
    Friend WithEvents ComboBoxPeriode As ComboBox
    Friend WithEvents ButtonSimpanPengampu As Button
    Friend WithEvents ButtonHapusPengampu As Button
    Friend WithEvents LabelFilterSemester As Label
    Friend WithEvents ComboBoxFilterSemester As ComboBox
    Friend WithEvents ButtonResetFilter As Button
    Friend WithEvents ListViewPengampu As ListView
    Friend WithEvents colPengampuNo As ColumnHeader
    Friend WithEvents colPengampuKodeMK As ColumnHeader
    Friend WithEvents colPengampuNamaMK As ColumnHeader
    Friend WithEvents colPengampuSks As ColumnHeader
    Friend WithEvents colPengampuDosen As ColumnHeader
    Friend WithEvents colPengampuPeriode As ColumnHeader
End Class
