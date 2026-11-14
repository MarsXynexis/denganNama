<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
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
        TabPageSetup = New TabPage()
        btnHapusData = New Button()
        btnEditPertanyaan = New Button()
        btnAddPertanyaan = New Button()
        ListView1 = New ListView()
        ColumnHeader8 = New ColumnHeader()
        ColumnHeader11 = New ColumnHeader()
        ColumnHeader12 = New ColumnHeader()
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
        ComboBox4 = New ComboBox()
        Label5 = New Label()
        MenuStrip1.SuspendLayout()
        TabPageSetup.SuspendLayout()
        TabPageDosen.SuspendLayout()
        PanelDosen.SuspendLayout()
        TabPageKelas.SuspendLayout()
        GroupBox1.SuspendLayout()
        TabPageMhs.SuspendLayout()
        PanelMhs.SuspendLayout()
        TabControl.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, AboutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(5, 2, 0, 2)
        MenuStrip1.Size = New Size(929, 24)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AkunSayaToolStripMenuItem, LogOutToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(37, 20)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' AkunSayaToolStripMenuItem
        ' 
        AkunSayaToolStripMenuItem.Name = "AkunSayaToolStripMenuItem"
        AkunSayaToolStripMenuItem.Size = New Size(129, 22)
        AkunSayaToolStripMenuItem.Text = "Akun Saya"
        ' 
        ' LogOutToolStripMenuItem
        ' 
        LogOutToolStripMenuItem.Name = "LogOutToolStripMenuItem"
        LogOutToolStripMenuItem.Size = New Size(129, 22)
        LogOutToolStripMenuItem.Text = "Log Out"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(129, 22)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {PanduanToolStripMenuItem, AboutToolStripMenuItem1})
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(52, 20)
        AboutToolStripMenuItem.Text = "About"
        ' 
        ' PanduanToolStripMenuItem
        ' 
        PanduanToolStripMenuItem.Name = "PanduanToolStripMenuItem"
        PanduanToolStripMenuItem.Size = New Size(121, 22)
        PanduanToolStripMenuItem.Text = "Panduan"
        ' 
        ' AboutToolStripMenuItem1
        ' 
        AboutToolStripMenuItem1.Name = "AboutToolStripMenuItem1"
        AboutToolStripMenuItem1.Size = New Size(121, 22)
        AboutToolStripMenuItem1.Text = "About"
        ' 
        ' ButtonAkun
        ' 
        ButtonAkun.Location = New Point(827, 28)
        ButtonAkun.Margin = New Padding(3, 2, 3, 2)
        ButtonAkun.Name = "ButtonAkun"
        ButtonAkun.Size = New Size(88, 22)
        ButtonAkun.TabIndex = 11
        ButtonAkun.Text = "Akun Saya"
        ButtonAkun.UseVisualStyleBackColor = True
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.Location = New Point(827, 52)
        ButtonLogout.Margin = New Padding(3, 2, 3, 2)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(88, 22)
        ButtonLogout.TabIndex = 10
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(573, 28)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(230, 45)
        LabelHeader.TabIndex = 9
        LabelHeader.Text = "Nama: Ferry Irwandi, S.Uki." & vbCrLf & "Jurusan: Teknik Informatika dan Komputer" & vbCrLf & "NIP: 6281291150387"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold)
        LabelTitle.Location = New Point(10, 28)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(494, 25)
        LabelTitle.TabIndex = 12
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F)
        LabelSubtitle.Location = New Point(14, 52)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(331, 15)
        LabelSubtitle.TabIndex = 13
        LabelSubtitle.Text = "Panel Utama Manajemen & Penilaian Kinerja Pengajaran Dosen"
        ' 
        ' TabPageRekap
        ' 
        TabPageRekap.Location = New Point(4, 24)
        TabPageRekap.Margin = New Padding(3, 2, 3, 2)
        TabPageRekap.Name = "TabPageRekap"
        TabPageRekap.Padding = New Padding(3, 2, 3, 2)
        TabPageRekap.Size = New Size(900, 439)
        TabPageRekap.TabIndex = 5
        TabPageRekap.Text = "Rekapitulasi EDOM"
        TabPageRekap.UseVisualStyleBackColor = True
        ' 
        ' TabPageSetup
        ' 
        TabPageSetup.Controls.Add(Label5)
        TabPageSetup.Controls.Add(ComboBox4)
        TabPageSetup.Controls.Add(btnHapusData)
        TabPageSetup.Controls.Add(btnEditPertanyaan)
        TabPageSetup.Controls.Add(btnAddPertanyaan)
        TabPageSetup.Controls.Add(ListView1)
        TabPageSetup.Location = New Point(4, 24)
        TabPageSetup.Margin = New Padding(3, 2, 3, 2)
        TabPageSetup.Name = "TabPageSetup"
        TabPageSetup.Padding = New Padding(3, 2, 3, 2)
        TabPageSetup.Size = New Size(900, 439)
        TabPageSetup.TabIndex = 4
        TabPageSetup.Text = "Setup EDOM"
        TabPageSetup.UseVisualStyleBackColor = True
        ' 
        ' btnHapusData
        ' 
        btnHapusData.Location = New Point(527, 101)
        btnHapusData.Name = "btnHapusData"
        btnHapusData.Size = New Size(120, 23)
        btnHapusData.TabIndex = 4
        btnHapusData.Text = "Hapus Data"
        btnHapusData.UseVisualStyleBackColor = True
        ' 
        ' btnEditPertanyaan
        ' 
        btnEditPertanyaan.Location = New Point(527, 72)
        btnEditPertanyaan.Name = "btnEditPertanyaan"
        btnEditPertanyaan.Size = New Size(120, 23)
        btnEditPertanyaan.TabIndex = 3
        btnEditPertanyaan.Text = "Edit Data"
        btnEditPertanyaan.UseVisualStyleBackColor = True
        ' 
        ' btnAddPertanyaan
        ' 
        btnAddPertanyaan.Location = New Point(527, 43)
        btnAddPertanyaan.Name = "btnAddPertanyaan"
        btnAddPertanyaan.Size = New Size(120, 23)
        btnAddPertanyaan.TabIndex = 2
        btnAddPertanyaan.Text = "Tambah Data"
        btnAddPertanyaan.UseVisualStyleBackColor = True
        ' 
        ' ListView1
        ' 
        ListView1.Columns.AddRange(New ColumnHeader() {ColumnHeader8, ColumnHeader11, ColumnHeader12})
        ListView1.Location = New Point(42, 43)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(448, 213)
        ListView1.TabIndex = 0
        ListView1.UseCompatibleStateImageBehavior = False
        ListView1.View = View.Details
        ' 
        ' ColumnHeader8
        ' 
        ColumnHeader8.Text = "No"
        ' 
        ' ColumnHeader11
        ' 
        ColumnHeader11.Text = "Kategori Kompetensi"
        ColumnHeader11.Width = 130
        ' 
        ' ColumnHeader12
        ' 
        ColumnHeader12.Text = "Pertanyaan"
        ColumnHeader12.Width = 200
        ' 
        ' TabPageDosen
        ' 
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
        ' 
        ' TextBoxCariDosen
        ' 
        TextBoxCariDosen.Location = New Point(18, 15)
        TextBoxCariDosen.Margin = New Padding(3, 2, 3, 2)
        TextBoxCariDosen.Name = "TextBoxCariDosen"
        TextBoxCariDosen.PlaceholderText = "Cari Nama Dosen"
        TextBoxCariDosen.Size = New Size(259, 23)
        TextBoxCariDosen.TabIndex = 24
        ' 
        ' ButtonCariDosen
        ' 
        ButtonCariDosen.Location = New Point(282, 14)
        ButtonCariDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonCariDosen.Name = "ButtonCariDosen"
        ButtonCariDosen.Size = New Size(60, 22)
        ButtonCariDosen.TabIndex = 23
        ButtonCariDosen.Text = "Cari"
        ButtonCariDosen.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(733, 172)
        Button1.Margin = New Padding(3, 2, 3, 2)
        Button1.Name = "Button1"
        Button1.Size = New Size(146, 22)
        Button1.TabIndex = 22
        Button1.Text = "Reset Password"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' ButtonHapusDosen
        ' 
        ButtonHapusDosen.Location = New Point(733, 86)
        ButtonHapusDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonHapusDosen.Name = "ButtonHapusDosen"
        ButtonHapusDosen.Size = New Size(146, 22)
        ButtonHapusDosen.TabIndex = 21
        ButtonHapusDosen.Text = "Hapus Dosen"
        ButtonHapusDosen.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahDosen
        ' 
        ButtonTambahDosen.Location = New Point(733, 45)
        ButtonTambahDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonTambahDosen.Name = "ButtonTambahDosen"
        ButtonTambahDosen.Size = New Size(146, 22)
        ButtonTambahDosen.TabIndex = 20
        ButtonTambahDosen.Text = "Tambah Dosen"
        ButtonTambahDosen.UseVisualStyleBackColor = True
        ' 
        ' ButtonEditDosen
        ' 
        ButtonEditDosen.Location = New Point(733, 129)
        ButtonEditDosen.Margin = New Padding(3, 2, 3, 2)
        ButtonEditDosen.Name = "ButtonEditDosen"
        ButtonEditDosen.Size = New Size(146, 22)
        ButtonEditDosen.TabIndex = 19
        ButtonEditDosen.Text = "Edit Dosen"
        ButtonEditDosen.UseVisualStyleBackColor = True
        ' 
        ' PanelDosen
        ' 
        PanelDosen.Controls.Add(ListViewDosen)
        PanelDosen.Location = New Point(18, 45)
        PanelDosen.Margin = New Padding(3, 2, 3, 2)
        PanelDosen.Name = "PanelDosen"
        PanelDosen.Size = New Size(692, 383)
        PanelDosen.TabIndex = 18
        ' 
        ' ListViewDosen
        ' 
        ListViewDosen.Columns.AddRange(New ColumnHeader() {ColumnHeader6, ColumnHeader7, ColumnHeader9, ColumnHeader10})
        ListViewDosen.Dock = DockStyle.Fill
        ListViewDosen.Location = New Point(0, 0)
        ListViewDosen.Margin = New Padding(3, 2, 3, 2)
        ListViewDosen.Name = "ListViewDosen"
        ListViewDosen.Size = New Size(692, 383)
        ListViewDosen.TabIndex = 4
        ListViewDosen.UseCompatibleStateImageBehavior = False
        ListViewDosen.View = View.Details
        ' 
        ' ColumnHeader6
        ' 
        ColumnHeader6.Text = "No"
        ColumnHeader6.Width = 48
        ' 
        ' ColumnHeader7
        ' 
        ColumnHeader7.Text = "NIP"
        ColumnHeader7.Width = 200
        ' 
        ' ColumnHeader9
        ' 
        ColumnHeader9.Text = "Nama Dosen"
        ColumnHeader9.Width = 240
        ' 
        ' ColumnHeader10
        ' 
        ColumnHeader10.Text = "Status Akun"
        ColumnHeader10.Width = 160
        ' 
        ' TabPageKelas
        ' 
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
        ' 
        ' ListViewKelas
        ' 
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
        ' 
        ' colKelasNo
        ' 
        colKelasNo.Text = "No"
        colKelasNo.Width = 48
        ' 
        ' colKelasNama
        ' 
        colKelasNama.Text = "Nama Kelas"
        colKelasNama.Width = 140
        ' 
        ' colKelasProdi
        ' 
        colKelasProdi.Text = "Program Studi"
        colKelasProdi.Width = 300
        ' 
        ' colKelasAngkatan
        ' 
        colKelasAngkatan.Text = "Angkatan"
        colKelasAngkatan.Width = 110
        ' 
        ' colKelasTotalMhs
        ' 
        colKelasTotalMhs.Text = "Total Mahasiswa"
        colKelasTotalMhs.Width = 140
        ' 
        ' colKelasStatus
        ' 
        colKelasStatus.Text = "Status"
        colKelasStatus.Width = 100
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(805, 154)
        Button6.Margin = New Padding(2)
        Button6.Name = "Button6"
        Button6.Size = New Size(79, 20)
        Button6.TabIndex = 2
        Button6.Text = "Cari"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(12, 152)
        TextBox2.Margin = New Padding(2)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.PlaceholderText = "Cari Kelas / Program Studi / Angkatan"
        TextBox2.Size = New Size(780, 24)
        TextBox2.TabIndex = 1
        ' 
        ' GroupBox1
        ' 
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
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(604, 94)
        Button5.Margin = New Padding(2)
        Button5.Name = "Button5"
        Button5.Size = New Size(117, 20)
        Button5.TabIndex = 11
        Button5.Text = "Reset"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(450, 94)
        Button4.Margin = New Padding(2)
        Button4.Name = "Button4"
        Button4.Size = New Size(119, 20)
        Button4.TabIndex = 10
        Button4.Text = "Hapus"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(305, 94)
        Button3.Margin = New Padding(2)
        Button3.Name = "Button3"
        Button3.Size = New Size(118, 20)
        Button3.TabIndex = 9
        Button3.Text = "Update"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(163, 94)
        Button2.Margin = New Padding(2)
        Button2.Name = "Button2"
        Button2.Size = New Size(122, 20)
        Button2.TabIndex = 8
        Button2.Text = "Simpan"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(596, 17)
        TextBox1.Margin = New Padding(2)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(230, 23)
        TextBox1.TabIndex = 7
        ' 
        ' ComboBox3
        ' 
        ComboBox3.FormattingEnabled = True
        ComboBox3.Location = New Point(596, 55)
        ComboBox3.Margin = New Padding(2)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(230, 23)
        ComboBox3.TabIndex = 6
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(185, 57)
        ComboBox2.Margin = New Padding(2)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(230, 23)
        ComboBox2.TabIndex = 5
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(185, 17)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(230, 23)
        ComboBox1.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(453, 58)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 15)
        Label4.TabIndex = 3
        Label4.Text = "Status:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(453, 20)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(61, 15)
        Label3.TabIndex = 2
        Label3.Text = "Angkatan:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(24, 58)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 15)
        Label2.TabIndex = 1
        Label2.Text = "Program Studi:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(24, 22)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(124, 15)
        Label1.TabIndex = 0
        Label1.Text = "Nama Kelas / Rombel:"
        ' 
        ' TabPageMhs
        ' 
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
        ' 
        ' TextBoxCariMhs
        ' 
        TextBoxCariMhs.Location = New Point(19, 19)
        TextBoxCariMhs.Margin = New Padding(3, 2, 3, 2)
        TextBoxCariMhs.Name = "TextBoxCariMhs"
        TextBoxCariMhs.PlaceholderText = "Cari Nama Mahasiswa"
        TextBoxCariMhs.Size = New Size(259, 23)
        TextBoxCariMhs.TabIndex = 19
        ' 
        ' ButtonCariMhs
        ' 
        ButtonCariMhs.Location = New Point(283, 18)
        ButtonCariMhs.Margin = New Padding(3, 2, 3, 2)
        ButtonCariMhs.Name = "ButtonCariMhs"
        ButtonCariMhs.Size = New Size(60, 22)
        ButtonCariMhs.TabIndex = 18
        ButtonCariMhs.Text = "Cari"
        ButtonCariMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtonResetPw
        ' 
        ButtonResetPw.Location = New Point(735, 174)
        ButtonResetPw.Margin = New Padding(3, 2, 3, 2)
        ButtonResetPw.Name = "ButtonResetPw"
        ButtonResetPw.Size = New Size(146, 22)
        ButtonResetPw.TabIndex = 17
        ButtonResetPw.Text = "Reset Password"
        ButtonResetPw.UseVisualStyleBackColor = True
        ' 
        ' ButtonHapusMhs
        ' 
        ButtonHapusMhs.Location = New Point(735, 88)
        ButtonHapusMhs.Margin = New Padding(3, 2, 3, 2)
        ButtonHapusMhs.Name = "ButtonHapusMhs"
        ButtonHapusMhs.Size = New Size(146, 22)
        ButtonHapusMhs.TabIndex = 16
        ButtonHapusMhs.Text = "Hapus Mahasiswa"
        ButtonHapusMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahMhs
        ' 
        ButtonTambahMhs.Location = New Point(735, 47)
        ButtonTambahMhs.Margin = New Padding(3, 2, 3, 2)
        ButtonTambahMhs.Name = "ButtonTambahMhs"
        ButtonTambahMhs.Size = New Size(146, 22)
        ButtonTambahMhs.TabIndex = 15
        ButtonTambahMhs.Text = "Tambah Mahasiswa"
        ButtonTambahMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtoneditMhs
        ' 
        ButtoneditMhs.Location = New Point(735, 131)
        ButtoneditMhs.Margin = New Padding(3, 2, 3, 2)
        ButtoneditMhs.Name = "ButtoneditMhs"
        ButtoneditMhs.Size = New Size(146, 22)
        ButtoneditMhs.TabIndex = 14
        ButtoneditMhs.Text = "Edit Mahasiswa"
        ButtoneditMhs.UseVisualStyleBackColor = True
        ' 
        ' PanelMhs
        ' 
        PanelMhs.Controls.Add(ListViewMhs)
        PanelMhs.Location = New Point(19, 47)
        PanelMhs.Margin = New Padding(3, 2, 3, 2)
        PanelMhs.Name = "PanelMhs"
        PanelMhs.Size = New Size(692, 381)
        PanelMhs.TabIndex = 13
        ' 
        ' ListViewMhs
        ' 
        ListViewMhs.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5})
        ListViewMhs.Dock = DockStyle.Fill
        ListViewMhs.Location = New Point(0, 0)
        ListViewMhs.Margin = New Padding(3, 2, 3, 2)
        ListViewMhs.Name = "ListViewMhs"
        ListViewMhs.Size = New Size(692, 381)
        ListViewMhs.TabIndex = 4
        ListViewMhs.UseCompatibleStateImageBehavior = False
        ListViewMhs.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "No"
        ColumnHeader1.Width = 48
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "NIM"
        ColumnHeader2.Width = 200
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Nama Mahasiswa"
        ColumnHeader3.Width = 150
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Kelas"
        ColumnHeader4.Width = 240
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "Status Akun"
        ColumnHeader5.Width = 160
        ' 
        ' TabControl
        ' 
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
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CacheAge = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.EnableCaching = False
        MySqlCommand1.Transaction = Nothing
        ' 
        ' ComboBox4
        ' 
        ComboBox4.FormattingEnabled = True
        ComboBox4.Location = New Point(728, 44)
        ComboBox4.Name = "ComboBox4"
        ComboBox4.Size = New Size(140, 23)
        ComboBox4.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(728, 26)
        Label5.Name = "Label5"
        Label5.Size = New Size(96, 15)
        Label5.TabIndex = 6
        Label5.Text = "Tahun Akademik"
        ' 
        ' Admin
        ' 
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
        Margin = New Padding(3, 2, 3, 2)
        Name = "Admin"
        Text = "Admin - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabPageSetup.ResumeLayout(False)
        TabPageSetup.PerformLayout()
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
    Friend WithEvents TabPageSetup As TabPage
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
    Friend WithEvents ListView1 As ListView
    Friend WithEvents ColumnHeader8 As ColumnHeader
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents btnEditPertanyaan As Button
    Friend WithEvents btnAddPertanyaan As Button
    Friend WithEvents btnHapusData As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents ComboBox4 As ComboBox
End Class
