<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin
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
        AboutToolStripMenuItem = New ToolStripMenuItem()
        PanduanToolStripMenuItem = New ToolStripMenuItem()
        AboutToolStripMenuItem1 = New ToolStripMenuItem()
        ButtonAkun = New Button()
        ButtonLogout = New Button()
        LabelHeader = New Label()
        LabelTitle = New Label()
        LabelSubtitle = New Label()
        TabPageRekap = New TabPage()
        GroupBoxRekapFilter = New GroupBox()
        LabelRekapPeriode = New Label()
        ComboBoxRekapPeriode = New ComboBox()
        TextBoxCariRekap = New TextBox()
        ButtonCariRekap = New Button()
        ButtonHitungRekap = New Button()
        ButtonDetailRekap = New Button()
        ListViewRekap = New ListView()
        colRekapNo = New ColumnHeader()
        colRekapNip = New ColumnHeader()
        colRekapNama = New ColumnHeader()
        colRekapKelas = New ColumnHeader()
        colRekapRespon = New ColumnHeader()
        colRekapPed = New ColumnHeader()
        colRekapProf = New ColumnHeader()
        colRekapKep = New ColumnHeader()
        colRekapSos = New ColumnHeader()
        colRekapAkhir = New ColumnHeader()
        colRekapPredikat = New ColumnHeader()
        TabPageSetup = New TabPage()
        GroupBoxPeriode = New GroupBox()
        LabelSetupTahun = New Label()
        TextBoxTahunPeriode = New TextBox()
        LabelSetupSemester = New Label()
        ComboBoxSemesterPeriode = New ComboBox()
        LabelSetupMulai = New Label()
        DateTimePickerMulai = New DateTimePicker()
        LabelSetupSelesai = New Label()
        DateTimePickerSelesai = New DateTimePicker()
        ButtonTambahPeriode = New Button()
        ButtonUpdatePeriode = New Button()
        ButtonResetPeriode = New Button()
        ButtonAktifkanPeriode = New Button()
        ButtonHapusPeriode = New Button()
        ListViewPeriode = New ListView()
        colPeriodeNo = New ColumnHeader()
        colPeriodeNama = New ColumnHeader()
        colPeriodeMulai = New ColumnHeader()
        colPeriodeSelesai = New ColumnHeader()
        colPeriodeStatus = New ColumnHeader()
        GroupBoxSoal = New GroupBox()
        LabelKategoriSoal = New Label()
        ComboBoxKategoriSoal = New ComboBox()
        LabelFilterSoal = New Label()
        ComboBoxFilterSoal = New ComboBox()
        ButtonTambahSoal = New Button()
        ButtonUpdateSoal = New Button()
        ButtonHapusSoal = New Button()
        ButtonResetSoal = New Button()
        LabelTeksSoal = New Label()
        TextBoxTeksSoal = New TextBox()
        ListViewSoal = New ListView()
        colSoalNo = New ColumnHeader()
        colSoalKategori = New ColumnHeader()
        colSoalTeks = New ColumnHeader()
        TabPageDosen = New TabPage()
        TextBoxCariDosen = New TextBox()
        ButtonCariDosen = New Button()
        Button1 = New Button()
        ButtonHapusDosen = New Button()
        ButtonTambahDosen = New Button()
        ButtonEditDosen = New Button()
        PanelDosen = New Panel()
        ListViewDosen = New ListView()
        ColumnHeader6 = New ColumnHeader()
        ColumnHeader7 = New ColumnHeader()
        ColumnHeader9 = New ColumnHeader()
        ColumnHeader10 = New ColumnHeader()
        TabPageKelas = New TabPage()
        ListViewKelas = New ListView()
        colKelasNo = New ColumnHeader()
        colKelasNama = New ColumnHeader()
        colKelasProdi = New ColumnHeader()
        colKelasAngkatan = New ColumnHeader()
        colKelasTotalMhs = New ColumnHeader()
        colKelasStatus = New ColumnHeader()
        Button6 = New Button()
        TextBox2 = New TextBox()
        GroupBox1 = New GroupBox()
        Button5 = New Button()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        TextBox1 = New TextBox()
        ComboBox3 = New ComboBox()
        ComboBox2 = New ComboBox()
        ComboBox1 = New ComboBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        TabPageMhs = New TabPage()
        TextBoxCariMhs = New TextBox()
        ButtonCariMhs = New Button()
        ButtonResetPw = New Button()
        ButtonHapusMhs = New Button()
        ButtonTambahMhs = New Button()
        ButtoneditMhs = New Button()
        PanelMhs = New Panel()
        ListViewMhs = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        TabControl = New TabControl()
        MySqlCommand1 = New MySql.Data.MySqlClient.MySqlCommand()
        MenuStrip1.SuspendLayout()
        TabPageRekap.SuspendLayout()
        GroupBoxRekapFilter.SuspendLayout()
        TabPageSetup.SuspendLayout()
        GroupBoxPeriode.SuspendLayout()
        GroupBoxSoal.SuspendLayout()
        TabPageDosen.SuspendLayout()
        PanelDosen.SuspendLayout()
        TabPageKelas.SuspendLayout()
        GroupBox1.SuspendLayout()
        TabPageMhs.SuspendLayout()
        PanelMhs.SuspendLayout()
        TabControl.SuspendLayout()
        SuspendLayout()

        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, AboutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(5, 2, 0, 2)
        MenuStrip1.Size = New Size(929, 24)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"

        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AkunSayaToolStripMenuItem, LogOutToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(37, 20)
        FileToolStripMenuItem.Text = "File"

        AkunSayaToolStripMenuItem.Name = "AkunSayaToolStripMenuItem"
        AkunSayaToolStripMenuItem.Size = New Size(129, 22)
        AkunSayaToolStripMenuItem.Text = "Akun Saya"

        LogOutToolStripMenuItem.Name = "LogOutToolStripMenuItem"
        LogOutToolStripMenuItem.Size = New Size(129, 22)
        LogOutToolStripMenuItem.Text = "Log Out"

        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(129, 22)
        ExitToolStripMenuItem.Text = "Exit"

        AboutToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {PanduanToolStripMenuItem, AboutToolStripMenuItem1})
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(52, 20)
        AboutToolStripMenuItem.Text = "About"

        PanduanToolStripMenuItem.Name = "PanduanToolStripMenuItem"
        PanduanToolStripMenuItem.Size = New Size(121, 22)
        PanduanToolStripMenuItem.Text = "Panduan"

        AboutToolStripMenuItem1.Name = "AboutToolStripMenuItem1"
        AboutToolStripMenuItem1.Size = New Size(121, 22)
        AboutToolStripMenuItem1.Text = "About"

        ButtonAkun.Location = New Point(827, 28)
        ButtonAkun.Margin = New Padding(3, 2, 3, 2)
        ButtonAkun.Name = "ButtonAkun"
        ButtonAkun.Size = New Size(88, 22)
        ButtonAkun.TabIndex = 11
        ButtonAkun.Text = "Akun Saya"
        ButtonAkun.UseVisualStyleBackColor = True

        ButtonLogout.Location = New Point(827, 52)
        ButtonLogout.Margin = New Padding(3, 2, 3, 2)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(88, 22)
        ButtonLogout.TabIndex = 10
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True

        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(573, 28)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(230, 45)
        LabelHeader.TabIndex = 9
        LabelHeader.Text = "Nama: -" & vbCrLf & "Jurusan: Teknik Informatika dan Komputer" & vbCrLf & "NIP: -"

        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point)
        LabelTitle.Location = New Point(10, 28)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(494, 25)
        LabelTitle.TabIndex = 12
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"

        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LabelSubtitle.Location = New Point(14, 52)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(338, 15)
        LabelSubtitle.TabIndex = 13
        LabelSubtitle.Text = "Panel Utama Manajemen dan Penilaian Kinerja Pengajaran Dosen"
        LabelSubtitle.UseMnemonic = False

        TabPageRekap.Controls.Add(GroupBoxRekapFilter)
        TabPageRekap.Controls.Add(ListViewRekap)
        TabPageRekap.Location = New Point(4, 24)
        TabPageRekap.Margin = New Padding(3, 2, 3, 2)
        TabPageRekap.Name = "TabPageRekap"
        TabPageRekap.Padding = New Padding(3, 2, 3, 2)
        TabPageRekap.Size = New Size(900, 439)
        TabPageRekap.TabIndex = 5
        TabPageRekap.Text = "Rekapitulasi EDOM"
        TabPageRekap.UseVisualStyleBackColor = True

        GroupBoxRekapFilter.Controls.Add(LabelRekapPeriode)
        GroupBoxRekapFilter.Controls.Add(ComboBoxRekapPeriode)
        GroupBoxRekapFilter.Controls.Add(TextBoxCariRekap)
        GroupBoxRekapFilter.Controls.Add(ButtonCariRekap)
        GroupBoxRekapFilter.Controls.Add(ButtonHitungRekap)
        GroupBoxRekapFilter.Controls.Add(ButtonDetailRekap)
        GroupBoxRekapFilter.Location = New Point(12, 8)
        GroupBoxRekapFilter.Name = "GroupBoxRekapFilter"
        GroupBoxRekapFilter.Size = New Size(876, 58)
        GroupBoxRekapFilter.TabIndex = 0
        GroupBoxRekapFilter.TabStop = False
        GroupBoxRekapFilter.Text = "Filter dan Pemrosesan Rekapitulasi EDOM"

        LabelRekapPeriode.AutoSize = True
        LabelRekapPeriode.Location = New Point(14, 24)
        LabelRekapPeriode.Name = "LabelRekapPeriode"
        LabelRekapPeriode.Size = New Size(50, 15)
        LabelRekapPeriode.TabIndex = 0
        LabelRekapPeriode.Text = "Periode:"

        ComboBoxRekapPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxRekapPeriode.FormattingEnabled = True
        ComboBoxRekapPeriode.Location = New Point(72, 21)
        ComboBoxRekapPeriode.Name = "ComboBoxRekapPeriode"
        ComboBoxRekapPeriode.Size = New Size(195, 23)
        ComboBoxRekapPeriode.TabIndex = 1

        TextBoxCariRekap.Location = New Point(278, 21)
        TextBoxCariRekap.Name = "TextBoxCariRekap"
        TextBoxCariRekap.PlaceholderText = "Cari NIP / Nama Dosen"
        TextBoxCariRekap.Size = New Size(210, 23)
        TextBoxCariRekap.TabIndex = 2

        ButtonCariRekap.Location = New Point(495, 20)
        ButtonCariRekap.Name = "ButtonCariRekap"
        ButtonCariRekap.Size = New Size(65, 24)
        ButtonCariRekap.TabIndex = 3
        ButtonCariRekap.Text = "Cari"
        ButtonCariRekap.UseVisualStyleBackColor = True

        ButtonHitungRekap.Location = New Point(568, 20)
        ButtonHitungRekap.Name = "ButtonHitungRekap"
        ButtonHitungRekap.Size = New Size(172, 24)
        ButtonHitungRekap.TabIndex = 4
        ButtonHitungRekap.Text = "Hitung dan Simpan Rekap"
        ButtonHitungRekap.UseVisualStyleBackColor = True

        ButtonDetailRekap.Location = New Point(746, 20)
        ButtonDetailRekap.Name = "ButtonDetailRekap"
        ButtonDetailRekap.Size = New Size(118, 24)
        ButtonDetailRekap.TabIndex = 5
        ButtonDetailRekap.Text = "Lihat Detail Dosen"
        ButtonDetailRekap.UseVisualStyleBackColor = True

        ListViewRekap.Columns.AddRange(New ColumnHeader() {colRekapNo, colRekapNip, colRekapNama, colRekapKelas, colRekapRespon, colRekapPed, colRekapProf, colRekapKep, colRekapSos, colRekapAkhir, colRekapPredikat})
        ListViewRekap.FullRowSelect = True
        ListViewRekap.GridLines = True
        ListViewRekap.Location = New Point(12, 74)
        ListViewRekap.MultiSelect = False
        ListViewRekap.Name = "ListViewRekap"
        ListViewRekap.Size = New Size(876, 354)
        ListViewRekap.TabIndex = 1
        ListViewRekap.UseCompatibleStateImageBehavior = False
        ListViewRekap.View = View.Details

        colRekapNo.Text = "No"
        colRekapNo.Width = 38

        colRekapNip.Text = "NIP"
        colRekapNip.Width = 135

        colRekapNama.Text = "Nama Dosen"
        colRekapNama.Width = 190

        colRekapKelas.Text = "Kelas"
        colRekapKelas.Width = 52

        colRekapRespon.Text = "Respon"
        colRekapRespon.Width = 58

        colRekapPed.Text = "Ped"
        colRekapPed.Width = 56

        colRekapProf.Text = "Prof"
        colRekapProf.Width = 56

        colRekapKep.Text = "Kep"
        colRekapKep.Width = 56

        colRekapSos.Text = "Sos"
        colRekapSos.Width = 56

        colRekapAkhir.Text = "Skor Akhir"
        colRekapAkhir.Width = 72

        colRekapPredikat.Text = "Predikat"
        colRekapPredikat.Width = 92

        TabPageSetup.Controls.Add(GroupBoxPeriode)
        TabPageSetup.Controls.Add(GroupBoxSoal)
        TabPageSetup.Location = New Point(4, 24)
        TabPageSetup.Margin = New Padding(3, 2, 3, 2)
        TabPageSetup.Name = "TabPageSetup"
        TabPageSetup.Padding = New Padding(3, 2, 3, 2)
        TabPageSetup.Size = New Size(900, 439)
        TabPageSetup.TabIndex = 4
        TabPageSetup.Text = "Setup EDOM"
        TabPageSetup.UseVisualStyleBackColor = True

        GroupBoxPeriode.Controls.Add(LabelSetupTahun)
        GroupBoxPeriode.Controls.Add(TextBoxTahunPeriode)
        GroupBoxPeriode.Controls.Add(LabelSetupSemester)
        GroupBoxPeriode.Controls.Add(ComboBoxSemesterPeriode)
        GroupBoxPeriode.Controls.Add(LabelSetupMulai)
        GroupBoxPeriode.Controls.Add(DateTimePickerMulai)
        GroupBoxPeriode.Controls.Add(LabelSetupSelesai)
        GroupBoxPeriode.Controls.Add(DateTimePickerSelesai)
        GroupBoxPeriode.Controls.Add(ButtonTambahPeriode)
        GroupBoxPeriode.Controls.Add(ButtonUpdatePeriode)
        GroupBoxPeriode.Controls.Add(ButtonResetPeriode)
        GroupBoxPeriode.Controls.Add(ButtonAktifkanPeriode)
        GroupBoxPeriode.Controls.Add(ButtonHapusPeriode)
        GroupBoxPeriode.Controls.Add(ListViewPeriode)
        GroupBoxPeriode.Location = New Point(12, 8)
        GroupBoxPeriode.Name = "GroupBoxPeriode"
        GroupBoxPeriode.Size = New Size(876, 182)
        GroupBoxPeriode.TabIndex = 0
        GroupBoxPeriode.TabStop = False
        GroupBoxPeriode.Text = "Pengaturan Sesi Periode EDOM"

        LabelSetupTahun.AutoSize = True
        LabelSetupTahun.Location = New Point(14, 25)
        LabelSetupTahun.Name = "LabelSetupTahun"
        LabelSetupTahun.Size = New Size(80, 15)
        LabelSetupTahun.TabIndex = 0
        LabelSetupTahun.Text = "Tahun Ajaran:"

        TextBoxTahunPeriode.Location = New Point(102, 22)
        TextBoxTahunPeriode.Name = "TextBoxTahunPeriode"
        TextBoxTahunPeriode.PlaceholderText = "Contoh: 2025"
        TextBoxTahunPeriode.Size = New Size(75, 23)
        TextBoxTahunPeriode.TabIndex = 1

        LabelSetupSemester.AutoSize = True
        LabelSetupSemester.Location = New Point(188, 25)
        LabelSetupSemester.Name = "LabelSetupSemester"
        LabelSetupSemester.Size = New Size(58, 15)
        LabelSetupSemester.TabIndex = 2
        LabelSetupSemester.Text = "Semester:"

        ComboBoxSemesterPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxSemesterPeriode.FormattingEnabled = True
        ComboBoxSemesterPeriode.Items.AddRange(New Object() {"Ganjil", "Genap"})
        ComboBoxSemesterPeriode.Location = New Point(254, 22)
        ComboBoxSemesterPeriode.Name = "ComboBoxSemesterPeriode"
        ComboBoxSemesterPeriode.Size = New Size(102, 23)
        ComboBoxSemesterPeriode.TabIndex = 3

        LabelSetupMulai.AutoSize = True
        LabelSetupMulai.Location = New Point(14, 57)
        LabelSetupMulai.Name = "LabelSetupMulai"
        LabelSetupMulai.Size = New Size(61, 15)
        LabelSetupMulai.TabIndex = 4
        LabelSetupMulai.Text = "Tgl Mulai:"

        DateTimePickerMulai.Format = DateTimePickerFormat.Short
        DateTimePickerMulai.Location = New Point(102, 54)
        DateTimePickerMulai.Name = "DateTimePickerMulai"
        DateTimePickerMulai.Size = New Size(108, 23)
        DateTimePickerMulai.TabIndex = 5

        LabelSetupSelesai.AutoSize = True
        LabelSetupSelesai.Location = New Point(216, 57)
        LabelSetupSelesai.Name = "LabelSetupSelesai"
        LabelSetupSelesai.Size = New Size(26, 15)
        LabelSetupSelesai.TabIndex = 6
        LabelSetupSelesai.Text = "s.d."

        DateTimePickerSelesai.Format = DateTimePickerFormat.Short
        DateTimePickerSelesai.Location = New Point(248, 54)
        DateTimePickerSelesai.Name = "DateTimePickerSelesai"
        DateTimePickerSelesai.Size = New Size(108, 23)
        DateTimePickerSelesai.TabIndex = 7

        ButtonTambahPeriode.Location = New Point(14, 92)
        ButtonTambahPeriode.Name = "ButtonTambahPeriode"
        ButtonTambahPeriode.Size = New Size(110, 24)
        ButtonTambahPeriode.TabIndex = 8
        ButtonTambahPeriode.Text = "Tambah Sesi"
        ButtonTambahPeriode.UseVisualStyleBackColor = True

        ButtonUpdatePeriode.Location = New Point(130, 92)
        ButtonUpdatePeriode.Name = "ButtonUpdatePeriode"
        ButtonUpdatePeriode.Size = New Size(110, 24)
        ButtonUpdatePeriode.TabIndex = 9
        ButtonUpdatePeriode.Text = "Update Sesi"
        ButtonUpdatePeriode.UseVisualStyleBackColor = True

        ButtonResetPeriode.Location = New Point(246, 92)
        ButtonResetPeriode.Name = "ButtonResetPeriode"
        ButtonResetPeriode.Size = New Size(110, 24)
        ButtonResetPeriode.TabIndex = 10
        ButtonResetPeriode.Text = "Reset"
        ButtonResetPeriode.UseVisualStyleBackColor = True

        ButtonAktifkanPeriode.Location = New Point(14, 124)
        ButtonAktifkanPeriode.Name = "ButtonAktifkanPeriode"
        ButtonAktifkanPeriode.Size = New Size(176, 24)
        ButtonAktifkanPeriode.TabIndex = 11
        ButtonAktifkanPeriode.Text = "Buka / Tutup Sesi"
        ButtonAktifkanPeriode.UseVisualStyleBackColor = True

        ButtonHapusPeriode.Location = New Point(196, 124)
        ButtonHapusPeriode.Name = "ButtonHapusPeriode"
        ButtonHapusPeriode.Size = New Size(160, 24)
        ButtonHapusPeriode.TabIndex = 12
        ButtonHapusPeriode.Text = "Hapus Sesi"
        ButtonHapusPeriode.UseVisualStyleBackColor = True

        ListViewPeriode.Columns.AddRange(New ColumnHeader() {colPeriodeNo, colPeriodeNama, colPeriodeMulai, colPeriodeSelesai, colPeriodeStatus})
        ListViewPeriode.FullRowSelect = True
        ListViewPeriode.GridLines = True
        ListViewPeriode.Location = New Point(370, 20)
        ListViewPeriode.MultiSelect = False
        ListViewPeriode.Name = "ListViewPeriode"
        ListViewPeriode.Size = New Size(494, 150)
        ListViewPeriode.TabIndex = 13
        ListViewPeriode.UseCompatibleStateImageBehavior = False
        ListViewPeriode.View = View.Details

        colPeriodeNo.Text = "No"
        colPeriodeNo.Width = 36

        colPeriodeNama.Text = "Periode Semester"
        colPeriodeNama.Width = 135

        colPeriodeMulai.Text = "Mulai"
        colPeriodeMulai.Width = 92

        colPeriodeSelesai.Text = "Selesai"
        colPeriodeSelesai.Width = 92

        colPeriodeStatus.Text = "Status Sesi"
        colPeriodeStatus.Width = 115

        GroupBoxSoal.Controls.Add(LabelKategoriSoal)
        GroupBoxSoal.Controls.Add(ComboBoxKategoriSoal)
        GroupBoxSoal.Controls.Add(LabelFilterSoal)
        GroupBoxSoal.Controls.Add(ComboBoxFilterSoal)
        GroupBoxSoal.Controls.Add(ButtonTambahSoal)
        GroupBoxSoal.Controls.Add(ButtonUpdateSoal)
        GroupBoxSoal.Controls.Add(ButtonHapusSoal)
        GroupBoxSoal.Controls.Add(ButtonResetSoal)
        GroupBoxSoal.Controls.Add(LabelTeksSoal)
        GroupBoxSoal.Controls.Add(TextBoxTeksSoal)
        GroupBoxSoal.Controls.Add(ListViewSoal)
        GroupBoxSoal.Location = New Point(12, 196)
        GroupBoxSoal.Name = "GroupBoxSoal"
        GroupBoxSoal.Size = New Size(876, 234)
        GroupBoxSoal.TabIndex = 1
        GroupBoxSoal.TabStop = False
        GroupBoxSoal.Text = "Manajemen Instrumen Pertanyaan EDOM"

        LabelKategoriSoal.AutoSize = True
        LabelKategoriSoal.Location = New Point(14, 25)
        LabelKategoriSoal.Name = "LabelKategoriSoal"
        LabelKategoriSoal.Size = New Size(54, 15)
        LabelKategoriSoal.TabIndex = 0
        LabelKategoriSoal.Text = "Kategori:"

        ComboBoxKategoriSoal.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxKategoriSoal.FormattingEnabled = True
        ComboBoxKategoriSoal.Items.AddRange(New Object() {"Pedagogik", "Profesional", "Kepribadian", "Sosial"})
        ComboBoxKategoriSoal.Location = New Point(74, 22)
        ComboBoxKategoriSoal.Name = "ComboBoxKategoriSoal"
        ComboBoxKategoriSoal.Size = New Size(130, 23)
        ComboBoxKategoriSoal.TabIndex = 1

        LabelFilterSoal.AutoSize = True
        LabelFilterSoal.Location = New Point(218, 25)
        LabelFilterSoal.Name = "LabelFilterSoal"
        LabelFilterSoal.Size = New Size(36, 15)
        LabelFilterSoal.TabIndex = 2
        LabelFilterSoal.Text = "Filter:"

        ComboBoxFilterSoal.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxFilterSoal.FormattingEnabled = True
        ComboBoxFilterSoal.Items.AddRange(New Object() {"[Semua Kategori]", "Pedagogik", "Profesional", "Kepribadian", "Sosial"})
        ComboBoxFilterSoal.Location = New Point(260, 22)
        ComboBoxFilterSoal.Name = "ComboBoxFilterSoal"
        ComboBoxFilterSoal.Size = New Size(150, 23)
        ComboBoxFilterSoal.TabIndex = 3

        ButtonTambahSoal.Location = New Point(445, 21)
        ButtonTambahSoal.Name = "ButtonTambahSoal"
        ButtonTambahSoal.Size = New Size(108, 24)
        ButtonTambahSoal.TabIndex = 4
        ButtonTambahSoal.Text = "Tambah Soal"
        ButtonTambahSoal.UseVisualStyleBackColor = True

        ButtonUpdateSoal.Location = New Point(559, 21)
        ButtonUpdateSoal.Name = "ButtonUpdateSoal"
        ButtonUpdateSoal.Size = New Size(108, 24)
        ButtonUpdateSoal.TabIndex = 5
        ButtonUpdateSoal.Text = "Update Soal"
        ButtonUpdateSoal.UseVisualStyleBackColor = True

        ButtonHapusSoal.Location = New Point(673, 21)
        ButtonHapusSoal.Name = "ButtonHapusSoal"
        ButtonHapusSoal.Size = New Size(102, 24)
        ButtonHapusSoal.TabIndex = 6
        ButtonHapusSoal.Text = "Hapus Soal"
        ButtonHapusSoal.UseVisualStyleBackColor = True

        ButtonResetSoal.Location = New Point(781, 21)
        ButtonResetSoal.Name = "ButtonResetSoal"
        ButtonResetSoal.Size = New Size(83, 24)
        ButtonResetSoal.TabIndex = 7
        ButtonResetSoal.Text = "Reset"
        ButtonResetSoal.UseVisualStyleBackColor = True

        LabelTeksSoal.AutoSize = True
        LabelTeksSoal.Location = New Point(14, 56)
        LabelTeksSoal.Name = "LabelTeksSoal"
        LabelTeksSoal.Size = New Size(69, 15)
        LabelTeksSoal.TabIndex = 8
        LabelTeksSoal.Text = "Pertanyaan:"

        TextBoxTeksSoal.Location = New Point(92, 53)
        TextBoxTeksSoal.Name = "TextBoxTeksSoal"
        TextBoxTeksSoal.PlaceholderText = "Masukkan butir pertanyaan kuesioner EDOM..."
        TextBoxTeksSoal.Size = New Size(772, 23)
        TextBoxTeksSoal.TabIndex = 9

        ListViewSoal.Columns.AddRange(New ColumnHeader() {colSoalNo, colSoalKategori, colSoalTeks})
        ListViewSoal.FullRowSelect = True
        ListViewSoal.GridLines = True
        ListViewSoal.Location = New Point(14, 83)
        ListViewSoal.MultiSelect = False
        ListViewSoal.Name = "ListViewSoal"
        ListViewSoal.Size = New Size(850, 140)
        ListViewSoal.TabIndex = 10
        ListViewSoal.UseCompatibleStateImageBehavior = False
        ListViewSoal.View = View.Details

        colSoalNo.Text = "No"
        colSoalNo.Width = 42

        colSoalKategori.Text = "Kategori"
        colSoalKategori.Width = 115

        colSoalTeks.Text = "Pertanyaan Kuesioner"
        colSoalTeks.Width = 665

        TabPageDosen.Controls.Add(TextBoxCariDosen)
        TabPageDosen.Controls.Add(ButtonCariDosen)
        TabPageDosen.Controls.Add(Button1)
        TabPageDosen.Controls.Add(ButtonHapusDosen)
        TabPageDosen.Controls.Add(ButtonTambahDosen)
        TabPageDosen.Controls.Add(ButtonEditDosen)
        TabPageDosen.Controls.Add(PanelDosen)
        TabPageDosen.Location = New Point(4, 24)
        TabPageDosen.Margin = New Padding(3, 2, 3, 2)
        TabPageDosen.Name = "TabPageDosen"
        TabPageDosen.Padding = New Padding(3, 2, 3, 2)
        TabPageDosen.Size = New Size(900, 439)
        TabPageDosen.TabIndex = 3
        TabPageDosen.Text = "Daftar Dosen"
        TabPageDosen.UseVisualStyleBackColor = True

        TextBoxCariDosen.Location = New Point(18, 15)
        TextBoxCariDosen.Margin = New Padding(3, 2, 3, 2)
        TextBoxCariDosen.Name = "TextBoxCariDosen"
        TextBoxCariDosen.PlaceholderText = "Cari Nama Dosen"
        TextBoxCariDosen.Size = New Size(259, 23)
        TextBoxCariDosen.TabIndex = 24

        ButtonCariDosen.Location = New Point(282, 14)
        ButtonCariDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonCariDosen.Name = "ButtonCariDosen"
        ButtonCariDosen.Size = New Size(60, 22)
        ButtonCariDosen.TabIndex = 23
        ButtonCariDosen.Text = "Cari"
        ButtonCariDosen.UseVisualStyleBackColor = True

        Button1.Location = New Point(733, 172)
        Button1.Margin = New Padding(3, 2, 3, 2)
        Button1.Name = "Button1"
        Button1.Size = New Size(146, 22)
        Button1.TabIndex = 22
        Button1.Text = "Reset Password"
        Button1.UseVisualStyleBackColor = True

        ButtonHapusDosen.Location = New Point(733, 86)
        ButtonHapusDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonHapusDosen.Name = "ButtonHapusDosen"
        ButtonHapusDosen.Size = New Size(146, 22)
        ButtonHapusDosen.TabIndex = 21
        ButtonHapusDosen.Text = "Hapus Dosen"
        ButtonHapusDosen.UseVisualStyleBackColor = True

        ButtonTambahDosen.Location = New Point(733, 45)
        ButtonTambahDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonTambahDosen.Name = "ButtonTambahDosen"
        ButtonTambahDosen.Size = New Size(146, 22)
        ButtonTambahDosen.TabIndex = 20
        ButtonTambahDosen.Text = "Tambah Dosen"
        ButtonTambahDosen.UseVisualStyleBackColor = True

        ButtonEditDosen.Location = New Point(733, 129)
        ButtonEditDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonEditDosen.Name = "ButtonEditDosen"
        ButtonEditDosen.Size = New Size(146, 22)
        ButtonEditDosen.TabIndex = 19
        ButtonEditDosen.Text = "Edit Dosen"
        ButtonEditDosen.UseVisualStyleBackColor = True

        PanelDosen.Controls.Add(ListViewDosen)
        PanelDosen.Location = New Point(18, 45)
        PanelDosen.Margin = New Padding(3, 2, 3, 2)
        PanelDosen.Name = "PanelDosen"
        PanelDosen.Size = New Size(692, 383)
        PanelDosen.TabIndex = 18

        ListViewDosen.Columns.AddRange(New ColumnHeader() {ColumnHeader6, ColumnHeader7, ColumnHeader9, ColumnHeader10})
        ListViewDosen.Dock = DockStyle.Fill
        ListViewDosen.Location = New Point(0, 0)
        ListViewDosen.Margin = New Padding(3, 2, 3, 2)
        ListViewDosen.Name = "ListViewDosen"
        ListViewDosen.Size = New Size(692, 383)
        ListViewDosen.TabIndex = 4
        ListViewDosen.UseCompatibleStateImageBehavior = False
        ListViewDosen.View = View.Details

        ColumnHeader6.Text = "No"
        ColumnHeader6.Width = 48

        ColumnHeader7.Text = "NIP"
        ColumnHeader7.Width = 200

        ColumnHeader9.Text = "Nama Dosen"
        ColumnHeader9.Width = 240

        ColumnHeader10.Text = "Status Akun"
        ColumnHeader10.Width = 160

        TabPageKelas.Controls.Add(ListViewKelas)
        TabPageKelas.Controls.Add(Button6)
        TabPageKelas.Controls.Add(TextBox2)
        TabPageKelas.Controls.Add(GroupBox1)
        TabPageKelas.Location = New Point(4, 24)
        TabPageKelas.Margin = New Padding(3, 2, 3, 2)
        TabPageKelas.Name = "TabPageKelas"
        TabPageKelas.Padding = New Padding(3, 2, 3, 2)
        TabPageKelas.Size = New Size(900, 439)
        TabPageKelas.TabIndex = 2
        TabPageKelas.Text = "Daftar Kelas"
        TabPageKelas.UseVisualStyleBackColor = True

        ListViewKelas.Columns.AddRange(New ColumnHeader() {colKelasNo, colKelasNama, colKelasProdi, colKelasAngkatan, colKelasTotalMhs, colKelasStatus})
        ListViewKelas.FullRowSelect = True
        ListViewKelas.GridLines = True
        ListViewKelas.Location = New Point(12, 183)
        ListViewKelas.Margin = New Padding(2)
        ListViewKelas.Name = "ListViewKelas"
        ListViewKelas.Size = New Size(871, 246)
        ListViewKelas.TabIndex = 3
        ListViewKelas.UseCompatibleStateImageBehavior = False
        ListViewKelas.View = View.Details

        colKelasNo.Text = "No"
        colKelasNo.Width = 48

        colKelasNama.Text = "Nama Kelas"
        colKelasNama.Width = 140

        colKelasProdi.Text = "Program Studi"
        colKelasProdi.Width = 300

        colKelasAngkatan.Text = "Angkatan"
        colKelasAngkatan.Width = 110

        colKelasTotalMhs.Text = "Total Mahasiswa"
        colKelasTotalMhs.Width = 140

        colKelasStatus.Text = "Status"
        colKelasStatus.Width = 100

        Button6.Location = New Point(805, 154)
        Button6.Margin = New Padding(2)
        Button6.Name = "Button6"
        Button6.Size = New Size(79, 20)
        Button6.TabIndex = 2
        Button6.Text = "Cari"
        Button6.UseVisualStyleBackColor = True

        TextBox2.Location = New Point(12, 152)
        TextBox2.Margin = New Padding(2)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.PlaceholderText = "Cari Kelas / Program Studi / Angkatan"
        TextBox2.Size = New Size(780, 24)
        TextBox2.TabIndex = 1

        GroupBox1.Controls.Add(Button5)
        GroupBox1.Controls.Add(Button4)
        GroupBox1.Controls.Add(Button3)
        GroupBox1.Controls.Add(Button2)
        GroupBox1.Controls.Add(TextBox1)
        GroupBox1.Controls.Add(ComboBox3)
        GroupBox1.Controls.Add(ComboBox2)
        GroupBox1.Controls.Add(ComboBox1)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(877, 128)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Data Kelas"

        Button5.Location = New Point(604, 94)
        Button5.Margin = New Padding(2)
        Button5.Name = "Button5"
        Button5.Size = New Size(117, 20)
        Button5.TabIndex = 11
        Button5.Text = "Reset"
        Button5.UseVisualStyleBackColor = True

        Button4.Location = New Point(450, 94)
        Button4.Margin = New Padding(2)
        Button4.Name = "Button4"
        Button4.Size = New Size(119, 20)
        Button4.TabIndex = 10
        Button4.Text = "Hapus"
        Button4.UseVisualStyleBackColor = True

        Button3.Location = New Point(305, 94)
        Button3.Margin = New Padding(2)
        Button3.Name = "Button3"
        Button3.Size = New Size(118, 20)
        Button3.TabIndex = 9
        Button3.Text = "Update"
        Button3.UseVisualStyleBackColor = True

        Button2.Location = New Point(163, 94)
        Button2.Margin = New Padding(2)
        Button2.Name = "Button2"
        Button2.Size = New Size(122, 20)
        Button2.TabIndex = 8
        Button2.Text = "Simpan"
        Button2.UseVisualStyleBackColor = True

        TextBox1.Location = New Point(596, 17)
        TextBox1.Margin = New Padding(2)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(230, 23)
        TextBox1.TabIndex = 7

        ComboBox3.FormattingEnabled = True
        ComboBox3.Location = New Point(596, 55)
        ComboBox3.Margin = New Padding(2)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(230, 23)
        ComboBox3.TabIndex = 6

        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(185, 57)
        ComboBox2.Margin = New Padding(2)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(230, 23)
        ComboBox2.TabIndex = 5

        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(185, 17)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(230, 23)
        ComboBox1.TabIndex = 4

        Label4.AutoSize = True
        Label4.Location = New Point(453, 58)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 15)
        Label4.TabIndex = 3
        Label4.Text = "Status:"

        Label3.AutoSize = True
        Label3.Location = New Point(453, 20)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(61, 15)
        Label3.TabIndex = 2
        Label3.Text = "Angkatan:"

        Label2.AutoSize = True
        Label2.Location = New Point(24, 58)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 15)
        Label2.TabIndex = 1
        Label2.Text = "Program Studi:"

        Label1.AutoSize = True
        Label1.Location = New Point(24, 22)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(124, 15)
        Label1.TabIndex = 0
        Label1.Text = "Nama Kelas / Rombel:"

        TabPageMhs.Controls.Add(TextBoxCariMhs)
        TabPageMhs.Controls.Add(ButtonCariMhs)
        TabPageMhs.Controls.Add(ButtonResetPw)
        TabPageMhs.Controls.Add(ButtonHapusMhs)
        TabPageMhs.Controls.Add(ButtonTambahMhs)
        TabPageMhs.Controls.Add(ButtoneditMhs)
        TabPageMhs.Controls.Add(PanelMhs)
        TabPageMhs.Location = New Point(4, 24)
        TabPageMhs.Margin = New Padding(3, 2, 3, 2)
        TabPageMhs.Name = "TabPageMhs"
        TabPageMhs.Padding = New Padding(3, 2, 3, 2)
        TabPageMhs.Size = New Size(900, 439)
        TabPageMhs.TabIndex = 1
        TabPageMhs.Text = "Daftar Mahasiswa"
        TabPageMhs.UseVisualStyleBackColor = True

        TextBoxCariMhs.Location = New Point(19, 19)
        TextBoxCariMhs.Margin = New Padding(3, 2, 3, 2)
        TextBoxCariMhs.Name = "TextBoxCariMhs"
        TextBoxCariMhs.PlaceholderText = "Cari Nama Mahasiswa"
        TextBoxCariMhs.Size = New Size(259, 23)
        TextBoxCariMhs.TabIndex = 19

        ButtonCariMhs.Location = New Point(283, 18)
        ButtonCariMhs.Margin = New Padding(3, 2, 3, 2)
        ButtonCariMhs.Name = "ButtonCariMhs"
        ButtonCariMhs.Size = New Size(60, 22)
        ButtonCariMhs.TabIndex = 18
        ButtonCariMhs.Text = "Cari"
        ButtonCariMhs.UseVisualStyleBackColor = True

        ButtonResetPw.Location = New Point(735, 174)
        ButtonResetPw.Margin = New Padding(3, 2, 3, 2)
        ButtonResetPw.Name = "ButtonResetPw"
        ButtonResetPw.Size = New Size(146, 22)
        ButtonResetPw.TabIndex = 17
        ButtonResetPw.Text = "Reset Password"
        ButtonResetPw.UseVisualStyleBackColor = True

        ButtonHapusMhs.Location = New Point(735, 88)
        ButtonHapusMhs.Margin = New Padding(3, 2, 3, 2)
        ButtonHapusMhs.Name = "ButtonHapusMhs"
        ButtonHapusMhs.Size = New Size(146, 22)
        ButtonHapusMhs.TabIndex = 16
        ButtonHapusMhs.Text = "Hapus Mahasiswa"
        ButtonHapusMhs.UseVisualStyleBackColor = True

        ButtonTambahMhs.Location = New Point(735, 47)
        ButtonTambahMhs.Margin = New Padding(3, 2, 3, 2)
        ButtonTambahMhs.Name = "ButtonTambahMhs"
        ButtonTambahMhs.Size = New Size(146, 22)
        ButtonTambahMhs.TabIndex = 15
        ButtonTambahMhs.Text = "Tambah Mahasiswa"
        ButtonTambahMhs.UseVisualStyleBackColor = True

        ButtoneditMhs.Location = New Point(735, 131)
        ButtoneditMhs.Margin = New Padding(3, 2, 3, 2)
        ButtoneditMhs.Name = "ButtoneditMhs"
        ButtoneditMhs.Size = New Size(146, 22)
        ButtoneditMhs.TabIndex = 14
        ButtoneditMhs.Text = "Edit Mahasiswa"
        ButtoneditMhs.UseVisualStyleBackColor = True

        PanelMhs.Controls.Add(ListViewMhs)
        PanelMhs.Location = New Point(19, 47)
        PanelMhs.Margin = New Padding(3, 2, 3, 2)
        PanelMhs.Name = "PanelMhs"
        PanelMhs.Size = New Size(692, 381)
        PanelMhs.TabIndex = 13

        ListViewMhs.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5})
        ListViewMhs.Dock = DockStyle.Fill
        ListViewMhs.Location = New Point(0, 0)
        ListViewMhs.Margin = New Padding(3, 2, 3, 2)
        ListViewMhs.Name = "ListViewMhs"
        ListViewMhs.Size = New Size(692, 381)
        ListViewMhs.TabIndex = 4
        ListViewMhs.UseCompatibleStateImageBehavior = False
        ListViewMhs.View = View.Details

        ColumnHeader1.Text = "No"
        ColumnHeader1.Width = 48

        ColumnHeader2.Text = "NIM"
        ColumnHeader2.Width = 200

        ColumnHeader3.Text = "Nama Mahasiswa"
        ColumnHeader3.Width = 150

        ColumnHeader4.Text = "Kelas"
        ColumnHeader4.Width = 240

        ColumnHeader5.Text = "Status Akun"
        ColumnHeader5.Width = 160

        TabControl.Controls.Add(TabPageMhs)
        TabControl.Controls.Add(TabPageKelas)
        TabControl.Controls.Add(TabPageDosen)
        TabControl.Controls.Add(TabPageSetup)
        TabControl.Controls.Add(TabPageRekap)
        TabControl.Location = New Point(10, 88)
        TabControl.Margin = New Padding(3, 2, 3, 2)
        TabControl.Name = "TabControl"
        TabControl.SelectedIndex = 0
        TabControl.Size = New Size(908, 467)
        TabControl.TabIndex = 0

        MySqlCommand1.CacheAge = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.EnableCaching = False
        MySqlCommand1.Transaction = Nothing

        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(929, 565)
        Controls.Add(LabelSubtitle)
        Controls.Add(LabelTitle)
        Controls.Add(ButtonAkun)
        Controls.Add(ButtonLogout)
        Controls.Add(LabelHeader)
        Controls.Add(MenuStrip1)
        Controls.Add(TabControl)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MainMenuStrip = MenuStrip1
        Margin = New Padding(3, 2, 3, 2)
        MaximizeBox = False
        Name = "Admin"
        Text = "Admin - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabPageRekap.ResumeLayout(False)
        GroupBoxRekapFilter.ResumeLayout(False)
        GroupBoxRekapFilter.PerformLayout()
        TabPageSetup.ResumeLayout(False)
        GroupBoxPeriode.ResumeLayout(False)
        GroupBoxPeriode.PerformLayout()
        GroupBoxSoal.ResumeLayout(False)
        GroupBoxSoal.PerformLayout()
        TabPageDosen.ResumeLayout(False)
        TabPageDosen.PerformLayout()
        PanelDosen.ResumeLayout(False)
        TabPageKelas.ResumeLayout(False)
        TabPageKelas.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        TabPageMhs.ResumeLayout(False)
        TabPageMhs.PerformLayout()
        PanelMhs.ResumeLayout(False)
        TabControl.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AkunSayaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PanduanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ButtonAkun As Button
    Friend WithEvents ButtonLogout As Button
    Friend WithEvents LabelHeader As Label
    Friend WithEvents LabelTitle As Label
    Friend WithEvents LabelSubtitle As Label
    Friend WithEvents TabPageRekap As TabPage
    Friend WithEvents GroupBoxRekapFilter As GroupBox
    Friend WithEvents LabelRekapPeriode As Label
    Friend WithEvents ComboBoxRekapPeriode As ComboBox
    Friend WithEvents TextBoxCariRekap As TextBox
    Friend WithEvents ButtonCariRekap As Button
    Friend WithEvents ButtonHitungRekap As Button
    Friend WithEvents ButtonDetailRekap As Button
    Friend WithEvents ListViewRekap As ListView
    Friend WithEvents colRekapNo As ColumnHeader
    Friend WithEvents colRekapNip As ColumnHeader
    Friend WithEvents colRekapNama As ColumnHeader
    Friend WithEvents colRekapKelas As ColumnHeader
    Friend WithEvents colRekapRespon As ColumnHeader
    Friend WithEvents colRekapPed As ColumnHeader
    Friend WithEvents colRekapProf As ColumnHeader
    Friend WithEvents colRekapKep As ColumnHeader
    Friend WithEvents colRekapSos As ColumnHeader
    Friend WithEvents colRekapAkhir As ColumnHeader
    Friend WithEvents colRekapPredikat As ColumnHeader
    Friend WithEvents TabPageSetup As TabPage
    Friend WithEvents GroupBoxPeriode As GroupBox
    Friend WithEvents LabelSetupTahun As Label
    Friend WithEvents TextBoxTahunPeriode As TextBox
    Friend WithEvents LabelSetupSemester As Label
    Friend WithEvents ComboBoxSemesterPeriode As ComboBox
    Friend WithEvents LabelSetupMulai As Label
    Friend WithEvents DateTimePickerMulai As DateTimePicker
    Friend WithEvents LabelSetupSelesai As Label
    Friend WithEvents DateTimePickerSelesai As DateTimePicker
    Friend WithEvents ButtonTambahPeriode As Button
    Friend WithEvents ButtonUpdatePeriode As Button
    Friend WithEvents ButtonResetPeriode As Button
    Friend WithEvents ButtonAktifkanPeriode As Button
    Friend WithEvents ButtonHapusPeriode As Button
    Friend WithEvents ListViewPeriode As ListView
    Friend WithEvents colPeriodeNo As ColumnHeader
    Friend WithEvents colPeriodeNama As ColumnHeader
    Friend WithEvents colPeriodeMulai As ColumnHeader
    Friend WithEvents colPeriodeSelesai As ColumnHeader
    Friend WithEvents colPeriodeStatus As ColumnHeader
    Friend WithEvents GroupBoxSoal As GroupBox
    Friend WithEvents LabelKategoriSoal As Label
    Friend WithEvents ComboBoxKategoriSoal As ComboBox
    Friend WithEvents LabelFilterSoal As Label
    Friend WithEvents ComboBoxFilterSoal As ComboBox
    Friend WithEvents ButtonTambahSoal As Button
    Friend WithEvents ButtonUpdateSoal As Button
    Friend WithEvents ButtonHapusSoal As Button
    Friend WithEvents ButtonResetSoal As Button
    Friend WithEvents LabelTeksSoal As Label
    Friend WithEvents TextBoxTeksSoal As TextBox
    Friend WithEvents ListViewSoal As ListView
    Friend WithEvents colSoalNo As ColumnHeader
    Friend WithEvents colSoalKategori As ColumnHeader
    Friend WithEvents colSoalTeks As ColumnHeader
    Friend WithEvents TabPageDosen As TabPage
    Friend WithEvents TabPageKelas As TabPage
    Friend WithEvents TabPageMhs As TabPage
    Friend WithEvents ButtonHapusMhs As Button
    Friend WithEvents ButtonTambahMhs As Button
    Friend WithEvents ButtoneditMhs As Button
    Friend WithEvents PanelMhs As Panel
    Friend WithEvents ListViewMhs As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents TabControl As TabControl
    Friend WithEvents ButtonResetPw As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents ButtonHapusDosen As Button
    Friend WithEvents ButtonTambahDosen As Button
    Friend WithEvents ButtonEditDosen As Button
    Friend WithEvents PanelDosen As Panel
    Friend WithEvents ListViewDosen As ListView
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents ColumnHeader9 As ColumnHeader
    Friend WithEvents ColumnHeader10 As ColumnHeader
    Friend WithEvents TextBoxCariDosen As TextBox
    Friend WithEvents ButtonCariDosen As Button
    Friend WithEvents TextBoxCariMhs As TextBox
    Friend WithEvents ButtonCariMhs As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents ListViewKelas As ListView
    Friend WithEvents colKelasNo As ColumnHeader
    Friend WithEvents colKelasNama As ColumnHeader
    Friend WithEvents colKelasProdi As ColumnHeader
    Friend WithEvents colKelasAngkatan As ColumnHeader
    Friend WithEvents colKelasTotalMhs As ColumnHeader
    Friend WithEvents colKelasStatus As ColumnHeader
    Friend WithEvents Button6 As Button
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
End Class
