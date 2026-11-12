<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dosen
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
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

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        AkunSayaToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        LabelTitle = New Label()
        LabelSubtitle = New Label()
        LabelHeader = New Label()
        ButtonAkun = New Button()
        ButtonLogout = New Button()
        GroupBoxFilter = New GroupBox()
        LabelSemester = New Label()
        ComboBoxSemester = New ComboBox()
        LabelKelas = New Label()
        ComboBoxKelas = New ComboBox()
        ButtonTampilkan = New Button()
        GroupBoxKompetensi = New GroupBox()
        PanelPedagogik = New Panel()
        LabelJudulPedagogik = New Label()
        LabelNilaiPedagogik = New Label()
        PanelProfesional = New Panel()
        LabelJudulProfesional = New Label()
        LabelNilaiProfesional = New Label()
        PanelKepribadian = New Panel()
        LabelJudulKepribadian = New Label()
        LabelNilaiKepribadian = New Label()
        PanelSosial = New Panel()
        LabelJudulSosial = New Label()
        LabelNilaiSosial = New Label()
        GroupBoxAI = New GroupBox()
        LabelSkorAkhirJudul = New Label()
        LabelSkorAkhirNilai = New Label()
        LabelPredikatJudul = New Label()
        LabelPredikatNilai = New Label()
        LabelRekomendasiJudul = New Label()
        TextBoxRekomendasi = New TextBox()
        GroupBoxDetail = New GroupBox()
        ListViewDetail = New ListView()
        ColNo = New ColumnHeader()
        ColMatkul = New ColumnHeader()
        ColKelas = New ColumnHeader()
        ColSks = New ColumnHeader()
        ColPed = New ColumnHeader()
        ColProf = New ColumnHeader()
        ColKep = New ColumnHeader()
        ColSos = New ColumnHeader()
        ColAkhir = New ColumnHeader()
        ColPredikat = New ColumnHeader()
        MenuStrip1.SuspendLayout()
        GroupBoxFilter.SuspendLayout()
        GroupBoxKompetensi.SuspendLayout()
        PanelPedagogik.SuspendLayout()
        PanelProfesional.SuspendLayout()
        PanelKepribadian.SuspendLayout()
        PanelSosial.SuspendLayout()
        GroupBoxAI.SuspendLayout()
        GroupBoxDetail.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1062, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AkunSayaToolStripMenuItem, LogOutToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(46, 24)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' AkunSayaToolStripMenuItem
        ' 
        AkunSayaToolStripMenuItem.Name = "AkunSayaToolStripMenuItem"
        AkunSayaToolStripMenuItem.Size = New Size(160, 26)
        AkunSayaToolStripMenuItem.Text = "Akun Saya"
        ' 
        ' LogOutToolStripMenuItem
        ' 
        LogOutToolStripMenuItem.Name = "LogOutToolStripMenuItem"
        LogOutToolStripMenuItem.Size = New Size(160, 26)
        LogOutToolStripMenuItem.Text = "Log Out"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(160, 26)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(16, 38)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(593, 31)
        LabelTitle.TabIndex = 1
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelSubtitle.Location = New Point(18, 70)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(410, 20)
        LabelSubtitle.TabIndex = 2
        LabelSubtitle.Text = "Panel Evaluasi & Capaian Kinerja Pengajaran Dosen Pengampu"
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(660, 38)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(207, 60)
        LabelHeader.TabIndex = 3
        LabelHeader.Text = "Dosen: -" & vbCrLf & "NIP: -" & vbCrLf & "Status: Dosen Pengampu Aktif"
        ' 
        ' ButtonAkun
        ' 
        ButtonAkun.Location = New Point(945, 38)
        ButtonAkun.Name = "ButtonAkun"
        ButtonAkun.Size = New Size(101, 29)
        ButtonAkun.TabIndex = 4
        ButtonAkun.Text = "Akun Saya"
        ButtonAkun.UseVisualStyleBackColor = True
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.Location = New Point(945, 70)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(101, 29)
        ButtonLogout.TabIndex = 5
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True
        ' 
        ' GroupBoxFilter
        ' 
        GroupBoxFilter.Controls.Add(LabelSemester)
        GroupBoxFilter.Controls.Add(ComboBoxSemester)
        GroupBoxFilter.Controls.Add(LabelKelas)
        GroupBoxFilter.Controls.Add(ComboBoxKelas)
        GroupBoxFilter.Controls.Add(ButtonTampilkan)
        GroupBoxFilter.Location = New Point(18, 105)
        GroupBoxFilter.Name = "GroupBoxFilter"
        GroupBoxFilter.Size = New Size(1028, 65)
        GroupBoxFilter.TabIndex = 6
        GroupBoxFilter.TabStop = False
        GroupBoxFilter.Text = "Filter Evaluasi Kinerja"
        ' 
        ' LabelSemester
        ' 
        LabelSemester.AutoSize = True
        LabelSemester.Location = New Point(15, 28)
        LabelSemester.Name = "LabelSemester"
        LabelSemester.Size = New Size(127, 20)
        LabelSemester.TabIndex = 0
        LabelSemester.Text = "Periode Semester:"
        ' 
        ' ComboBoxSemester
        ' 
        ComboBoxSemester.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxSemester.FormattingEnabled = True
        ComboBoxSemester.Location = New Point(150, 24)
        ComboBoxSemester.Name = "ComboBoxSemester"
        ComboBoxSemester.Size = New Size(220, 28)
        ComboBoxSemester.TabIndex = 1
        ' 
        ' LabelKelas
        ' 
        LabelKelas.AutoSize = True
        LabelKelas.Location = New Point(395, 28)
        LabelKelas.Name = "LabelKelas"
        LabelKelas.Size = New Size(84, 20)
        LabelKelas.TabIndex = 2
        LabelKelas.Text = "Filter Kelas:"
        ' 
        ' ComboBoxKelas
        ' 
        ComboBoxKelas.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxKelas.FormattingEnabled = True
        ComboBoxKelas.Location = New Point(490, 24)
        ComboBoxKelas.Name = "ComboBoxKelas"
        ComboBoxKelas.Size = New Size(190, 28)
        ComboBoxKelas.TabIndex = 3
        ' 
        ' ButtonTampilkan
        ' 
        ButtonTampilkan.Location = New Point(700, 23)
        ButtonTampilkan.Name = "ButtonTampilkan"
        ButtonTampilkan.Size = New Size(110, 30)
        ButtonTampilkan.TabIndex = 4
        ButtonTampilkan.Text = "Tampilkan"
        ButtonTampilkan.UseVisualStyleBackColor = True
        ' 
        ' GroupBoxKompetensi
        ' 
        GroupBoxKompetensi.Controls.Add(PanelPedagogik)
        GroupBoxKompetensi.Controls.Add(PanelProfesional)
        GroupBoxKompetensi.Controls.Add(PanelKepribadian)
        GroupBoxKompetensi.Controls.Add(PanelSosial)
        GroupBoxKompetensi.Location = New Point(18, 178)
        GroupBoxKompetensi.Name = "GroupBoxKompetensi"
        GroupBoxKompetensi.Size = New Size(620, 155)
        GroupBoxKompetensi.TabIndex = 7
        GroupBoxKompetensi.TabStop = False
        GroupBoxKompetensi.Text = "Rata-rata 4 Pilar Kompetensi (Skala 1 - 5)"
        ' 
        ' PanelPedagogik
        ' 
        PanelPedagogik.BorderStyle = BorderStyle.FixedSingle
        PanelPedagogik.Controls.Add(LabelJudulPedagogik)
        PanelPedagogik.Controls.Add(LabelNilaiPedagogik)
        PanelPedagogik.Location = New Point(15, 28)
        PanelPedagogik.Name = "PanelPedagogik"
        PanelPedagogik.Size = New Size(135, 110)
        PanelPedagogik.TabIndex = 0
        ' 
        ' LabelJudulPedagogik
        ' 
        LabelJudulPedagogik.Dock = DockStyle.Top
        LabelJudulPedagogik.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        LabelJudulPedagogik.Location = New Point(0, 0)
        LabelJudulPedagogik.Name = "LabelJudulPedagogik"
        LabelJudulPedagogik.Size = New Size(133, 40)
        LabelJudulPedagogik.TabIndex = 0
        LabelJudulPedagogik.Text = "Kompetensi Pedagogik"
        LabelJudulPedagogik.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelNilaiPedagogik
        ' 
        LabelNilaiPedagogik.Dock = DockStyle.Fill
        LabelNilaiPedagogik.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        LabelNilaiPedagogik.Location = New Point(0, 0)
        LabelNilaiPedagogik.Name = "LabelNilaiPedagogik"
        LabelNilaiPedagogik.Size = New Size(133, 108)
        LabelNilaiPedagogik.TabIndex = 1
        LabelNilaiPedagogik.Text = "0.00"
        LabelNilaiPedagogik.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelProfesional
        ' 
        PanelProfesional.BorderStyle = BorderStyle.FixedSingle
        PanelProfesional.Controls.Add(LabelJudulProfesional)
        PanelProfesional.Controls.Add(LabelNilaiProfesional)
        PanelProfesional.Location = New Point(165, 28)
        PanelProfesional.Name = "PanelProfesional"
        PanelProfesional.Size = New Size(135, 110)
        PanelProfesional.TabIndex = 1
        ' 
        ' LabelJudulProfesional
        ' 
        LabelJudulProfesional.Dock = DockStyle.Top
        LabelJudulProfesional.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        LabelJudulProfesional.Location = New Point(0, 0)
        LabelJudulProfesional.Name = "LabelJudulProfesional"
        LabelJudulProfesional.Size = New Size(133, 40)
        LabelJudulProfesional.TabIndex = 0
        LabelJudulProfesional.Text = "Kompetensi Profesional"
        LabelJudulProfesional.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelNilaiProfesional
        ' 
        LabelNilaiProfesional.Dock = DockStyle.Fill
        LabelNilaiProfesional.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        LabelNilaiProfesional.Location = New Point(0, 0)
        LabelNilaiProfesional.Name = "LabelNilaiProfesional"
        LabelNilaiProfesional.Size = New Size(133, 108)
        LabelNilaiProfesional.TabIndex = 1
        LabelNilaiProfesional.Text = "0.00"
        LabelNilaiProfesional.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelKepribadian
        ' 
        PanelKepribadian.BorderStyle = BorderStyle.FixedSingle
        PanelKepribadian.Controls.Add(LabelJudulKepribadian)
        PanelKepribadian.Controls.Add(LabelNilaiKepribadian)
        PanelKepribadian.Location = New Point(315, 28)
        PanelKepribadian.Name = "PanelKepribadian"
        PanelKepribadian.Size = New Size(135, 110)
        PanelKepribadian.TabIndex = 2
        ' 
        ' LabelJudulKepribadian
        ' 
        LabelJudulKepribadian.Dock = DockStyle.Top
        LabelJudulKepribadian.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        LabelJudulKepribadian.Location = New Point(0, 0)
        LabelJudulKepribadian.Name = "LabelJudulKepribadian"
        LabelJudulKepribadian.Size = New Size(133, 40)
        LabelJudulKepribadian.TabIndex = 0
        LabelJudulKepribadian.Text = "Kompetensi Kepribadian"
        LabelJudulKepribadian.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelNilaiKepribadian
        ' 
        LabelNilaiKepribadian.Dock = DockStyle.Fill
        LabelNilaiKepribadian.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        LabelNilaiKepribadian.Location = New Point(0, 0)
        LabelNilaiKepribadian.Name = "LabelNilaiKepribadian"
        LabelNilaiKepribadian.Size = New Size(133, 108)
        LabelNilaiKepribadian.TabIndex = 1
        LabelNilaiKepribadian.Text = "0.00"
        LabelNilaiKepribadian.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelSosial
        ' 
        PanelSosial.BorderStyle = BorderStyle.FixedSingle
        PanelSosial.Controls.Add(LabelJudulSosial)
        PanelSosial.Controls.Add(LabelNilaiSosial)
        PanelSosial.Location = New Point(465, 28)
        PanelSosial.Name = "PanelSosial"
        PanelSosial.Size = New Size(135, 110)
        PanelSosial.TabIndex = 3
        ' 
        ' LabelJudulSosial
        ' 
        LabelJudulSosial.Dock = DockStyle.Top
        LabelJudulSosial.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        LabelJudulSosial.Location = New Point(0, 0)
        LabelJudulSosial.Name = "LabelJudulSosial"
        LabelJudulSosial.Size = New Size(133, 40)
        LabelJudulSosial.TabIndex = 0
        LabelJudulSosial.Text = "Kompetensi Sosial"
        LabelJudulSosial.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LabelNilaiSosial
        ' 
        LabelNilaiSosial.Dock = DockStyle.Fill
        LabelNilaiSosial.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold)
        LabelNilaiSosial.Location = New Point(0, 0)
        LabelNilaiSosial.Name = "LabelNilaiSosial"
        LabelNilaiSosial.Size = New Size(133, 108)
        LabelNilaiSosial.TabIndex = 1
        LabelNilaiSosial.Text = "0.00"
        LabelNilaiSosial.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' GroupBoxAI
        ' 
        GroupBoxAI.Controls.Add(LabelSkorAkhirJudul)
        GroupBoxAI.Controls.Add(LabelSkorAkhirNilai)
        GroupBoxAI.Controls.Add(LabelPredikatJudul)
        GroupBoxAI.Controls.Add(LabelPredikatNilai)
        GroupBoxAI.Controls.Add(LabelRekomendasiJudul)
        GroupBoxAI.Controls.Add(TextBoxRekomendasi)
        GroupBoxAI.Location = New Point(650, 178)
        GroupBoxAI.Name = "GroupBoxAI"
        GroupBoxAI.Size = New Size(396, 155)
        GroupBoxAI.TabIndex = 8
        GroupBoxAI.TabStop = False
        GroupBoxAI.Text = "Hasil Evaluasi"
        ' 
        ' LabelSkorAkhirJudul
        ' 
        LabelSkorAkhirJudul.AutoSize = True
        LabelSkorAkhirJudul.Location = New Point(15, 28)
        LabelSkorAkhirJudul.Name = "LabelSkorAkhirJudul"
        LabelSkorAkhirJudul.Size = New Size(79, 20)
        LabelSkorAkhirJudul.TabIndex = 0
        LabelSkorAkhirJudul.Text = "Skor Akhir:"
        ' 
        ' LabelSkorAkhirNilai
        ' 
        LabelSkorAkhirNilai.AutoSize = True
        LabelSkorAkhirNilai.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        LabelSkorAkhirNilai.Location = New Point(100, 24)
        LabelSkorAkhirNilai.Name = "LabelSkorAkhirNilai"
        LabelSkorAkhirNilai.Size = New Size(65, 28)
        LabelSkorAkhirNilai.TabIndex = 1
        LabelSkorAkhirNilai.Text = "00.00"
        ' 
        ' LabelPredikatJudul
        ' 
        LabelPredikatJudul.AutoSize = True
        LabelPredikatJudul.Location = New Point(180, 28)
        LabelPredikatJudul.Name = "LabelPredikatJudul"
        LabelPredikatJudul.Size = New Size(66, 20)
        LabelPredikatJudul.TabIndex = 2
        LabelPredikatJudul.Text = "Predikat:"
        ' 
        ' LabelPredikatNilai
        ' 
        LabelPredikatNilai.AutoSize = True
        LabelPredikatNilai.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        LabelPredikatNilai.Location = New Point(250, 26)
        LabelPredikatNilai.Name = "LabelPredikatNilai"
        LabelPredikatNilai.Size = New Size(17, 23)
        LabelPredikatNilai.TabIndex = 3
        LabelPredikatNilai.Text = "-"
        ' 
        ' LabelRekomendasiJudul
        ' 
        LabelRekomendasiJudul.AutoSize = True
        LabelRekomendasiJudul.Location = New Point(15, 60)
        LabelRekomendasiJudul.Name = "LabelRekomendasiJudul"
        LabelRekomendasiJudul.Size = New Size(101, 20)
        LabelRekomendasiJudul.TabIndex = 4
        LabelRekomendasiJudul.Text = "Rekomendasi:"
        ' 
        ' TextBoxRekomendasi
        ' 
        TextBoxRekomendasi.BackColor = SystemColors.Window
        TextBoxRekomendasi.Location = New Point(15, 85)
        TextBoxRekomendasi.Multiline = True
        TextBoxRekomendasi.Name = "TextBoxRekomendasi"
        TextBoxRekomendasi.ReadOnly = True
        TextBoxRekomendasi.ScrollBars = ScrollBars.Vertical
        TextBoxRekomendasi.Size = New Size(365, 55)
        TextBoxRekomendasi.TabIndex = 5
        ' 
        ' GroupBoxDetail
        ' 
        GroupBoxDetail.Controls.Add(ListViewDetail)
        GroupBoxDetail.Location = New Point(18, 345)
        GroupBoxDetail.Name = "GroupBoxDetail"
        GroupBoxDetail.Size = New Size(1028, 320)
        GroupBoxDetail.TabIndex = 9
        GroupBoxDetail.TabStop = False
        GroupBoxDetail.Text = "Rincian Evaluasi per Mata Kuliah & Kelas"
        ' 
        ' ListViewDetail
        ' 
        ListViewDetail.Columns.AddRange(New ColumnHeader() {ColNo, ColMatkul, ColKelas, ColSks, ColPed, ColProf, ColKep, ColSos, ColAkhir, ColPredikat})
        ListViewDetail.Dock = DockStyle.Fill
        ListViewDetail.FullRowSelect = True
        ListViewDetail.GridLines = True
        ListViewDetail.Location = New Point(3, 23)
        ListViewDetail.MultiSelect = False
        ListViewDetail.Name = "ListViewDetail"
        ListViewDetail.Size = New Size(1022, 294)
        ListViewDetail.TabIndex = 0
        ListViewDetail.UseCompatibleStateImageBehavior = False
        ListViewDetail.View = View.Details
        ' 
        ' ColNo
        ' 
        ColNo.Text = "No"
        ColNo.Width = 40
        ' 
        ' ColMatkul
        ' 
        ColMatkul.Text = "Mata Kuliah"
        ColMatkul.Width = 220
        ' 
        ' ColKelas
        ' 
        ColKelas.Text = "Kelas"
        ColKelas.Width = 80
        ' 
        ' ColSks
        ' 
        ColSks.Text = "SKS"
        ColSks.Width = 50
        ' 
        ' ColPed
        ' 
        ColPed.Text = "Pedagogik"
        ColPed.Width = 95
        ' 
        ' ColProf
        ' 
        ColProf.Text = "Profesional"
        ColProf.Width = 95
        ' 
        ' ColKep
        ' 
        ColKep.Text = "Kepribadian"
        ColKep.Width = 95
        ' 
        ' ColSos
        ' 
        ColSos.Text = "Sosial"
        ColSos.Width = 95
        ' 
        ' ColAkhir
        ' 
        ColAkhir.Text = "Skor Akhir"
        ColAkhir.Width = 95
        ' 
        ' ColPredikat
        ' 
        ColPredikat.Text = "Predikat"
        ColPredikat.Width = 120
        ' 
        ' Dosen
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1062, 680)
        Controls.Add(GroupBoxDetail)
        Controls.Add(GroupBoxAI)
        Controls.Add(GroupBoxKompetensi)
        Controls.Add(GroupBoxFilter)
        Controls.Add(ButtonLogout)
        Controls.Add(ButtonAkun)
        Controls.Add(LabelHeader)
        Controls.Add(LabelSubtitle)
        Controls.Add(LabelTitle)
        Controls.Add(MenuStrip1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MainMenuStrip = MenuStrip1
        MaximizeBox = False
        Name = "Dosen"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard Dosen - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        GroupBoxFilter.ResumeLayout(False)
        GroupBoxFilter.PerformLayout()
        GroupBoxKompetensi.ResumeLayout(False)
        PanelPedagogik.ResumeLayout(False)
        PanelProfesional.ResumeLayout(False)
        PanelKepribadian.ResumeLayout(False)
        PanelSosial.ResumeLayout(False)
        GroupBoxAI.ResumeLayout(False)
        GroupBoxAI.PerformLayout()
        GroupBoxDetail.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AkunSayaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LabelTitle As Label
    Friend WithEvents LabelSubtitle As Label
    Friend WithEvents LabelHeader As Label
    Friend WithEvents ButtonAkun As Button
    Friend WithEvents ButtonLogout As Button
    Friend WithEvents GroupBoxFilter As GroupBox
    Friend WithEvents LabelSemester As Label
    Friend WithEvents ComboBoxSemester As ComboBox
    Friend WithEvents LabelKelas As Label
    Friend WithEvents ComboBoxKelas As ComboBox
    Friend WithEvents ButtonTampilkan As Button
    Friend WithEvents GroupBoxKompetensi As GroupBox
    Friend WithEvents PanelPedagogik As Panel
    Friend WithEvents LabelJudulPedagogik As Label
    Friend WithEvents LabelNilaiPedagogik As Label
    Friend WithEvents PanelProfesional As Panel
    Friend WithEvents LabelJudulProfesional As Label
    Friend WithEvents LabelNilaiProfesional As Label
    Friend WithEvents PanelKepribadian As Panel
    Friend WithEvents LabelJudulKepribadian As Label
    Friend WithEvents LabelNilaiKepribadian As Label
    Friend WithEvents PanelSosial As Panel
    Friend WithEvents LabelJudulSosial As Label
    Friend WithEvents LabelNilaiSosial As Label
    Friend WithEvents GroupBoxAI As GroupBox
    Friend WithEvents LabelSkorAkhirJudul As Label
    Friend WithEvents LabelSkorAkhirNilai As Label
    Friend WithEvents LabelPredikatJudul As Label
    Friend WithEvents LabelPredikatNilai As Label
    Friend WithEvents LabelRekomendasiJudul As Label
    Friend WithEvents TextBoxRekomendasi As TextBox
    Friend WithEvents GroupBoxDetail As GroupBox
    Friend WithEvents ListViewDetail As ListView
    Friend WithEvents ColNo As ColumnHeader
    Friend WithEvents ColMatkul As ColumnHeader
    Friend WithEvents ColKelas As ColumnHeader
    Friend WithEvents ColSks As ColumnHeader
    Friend WithEvents ColPed As ColumnHeader
    Friend WithEvents ColProf As ColumnHeader
    Friend WithEvents ColKep As ColumnHeader
    Friend WithEvents ColSos As ColumnHeader
    Friend WithEvents ColAkhir As ColumnHeader
    Friend WithEvents ColPredikat As ColumnHeader
End Class
