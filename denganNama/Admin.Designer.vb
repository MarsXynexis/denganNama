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
        Dim ListViewItem1 As ListViewItem = New ListViewItem(New String() {"1", "Ibra Setiawadiawan, N.Sp.,", "ibra@pnj.ac.id"}, -1)
        Dim ListViewItem2 As ListViewItem = New ListViewItem(New String() {"2", "Skeletonayla, S.Ke, L.E., T.On", "nayla@pnj.ac.id"}, -1)
        Dim ListViewItem3 As ListViewItem = New ListViewItem(New String() {"3", "M. Abdul Raziq Siddiq", "m.abdul.raziq.siddiq.tik25@pnj.ac.id"}, -1)
        Dim ListViewItem4 As ListViewItem = New ListViewItem(New String() {"1", "Ibra Setiawadiawan, N.Sp.,", "Teknik Informatika - 98", "ibra@pnj.ac.id"}, -1)
        Dim ListViewItem5 As ListViewItem = New ListViewItem(New String() {"2", "Skeletonayla, S.Ke, L.E., T.On", "Teknik Skeleton - 3C", "nayla@pnj.ac.id"}, -1)
        Dim ListViewItem6 As ListViewItem = New ListViewItem(New String() {"3", "M. Abdul Raziq Siddiq", "Teknik Informatika - 1", "m.abdul.raziq.siddiq.tik25@pnj.ac.id"}, -1)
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
        DataGridView1 = New DataGridView()
        No = New DataGridViewTextBoxColumn()
        Kelas = New DataGridViewTextBoxColumn()
        Dosen_Pengampu = New DataGridViewTextBoxColumn()
        Mata_Kuliah = New DataGridViewTextBoxColumn()
        Tahun_Akademik = New DataGridViewTextBoxColumn()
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
        TabPageDosen.SuspendLayout()
        PanelDosen.SuspendLayout()
        TabPageKelas.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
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
        MenuStrip1.Padding = New Padding(8, 2, 0, 2)
        MenuStrip1.Size = New Size(1328, 33)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AkunSayaToolStripMenuItem, LogOutToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(54, 29)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' AkunSayaToolStripMenuItem
        ' 
        AkunSayaToolStripMenuItem.Name = "AkunSayaToolStripMenuItem"
        AkunSayaToolStripMenuItem.Size = New Size(197, 34)
        AkunSayaToolStripMenuItem.Text = "Akun Saya"
        ' 
        ' LogOutToolStripMenuItem
        ' 
        LogOutToolStripMenuItem.Name = "LogOutToolStripMenuItem"
        LogOutToolStripMenuItem.Size = New Size(197, 34)
        LogOutToolStripMenuItem.Text = "Log Out"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(197, 34)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {PanduanToolStripMenuItem, AboutToolStripMenuItem1})
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(78, 29)
        AboutToolStripMenuItem.Text = "About"
        ' 
        ' PanduanToolStripMenuItem
        ' 
        PanduanToolStripMenuItem.Name = "PanduanToolStripMenuItem"
        PanduanToolStripMenuItem.Size = New Size(182, 34)
        PanduanToolStripMenuItem.Text = "Panduan"
        ' 
        ' AboutToolStripMenuItem1
        ' 
        AboutToolStripMenuItem1.Name = "AboutToolStripMenuItem1"
        AboutToolStripMenuItem1.Size = New Size(182, 34)
        AboutToolStripMenuItem1.Text = "About"
        ' 
        ' ButtonAkun
        ' 
        ButtonAkun.Location = New Point(1181, 48)
        ButtonAkun.Margin = New Padding(4)
        ButtonAkun.Name = "ButtonAkun"
        ButtonAkun.Size = New Size(126, 36)
        ButtonAkun.TabIndex = 11
        ButtonAkun.Text = "Akun Saya"
        ButtonAkun.UseVisualStyleBackColor = True
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.Location = New Point(1181, 88)
        ButtonLogout.Margin = New Padding(4)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(126, 36)
        ButtonLogout.TabIndex = 10
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(819, 48)
        LabelHeader.Margin = New Padding(4, 0, 4, 0)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(343, 75)
        LabelHeader.TabIndex = 9
        LabelHeader.Text = "Nama: Ferry Irwandi, S.Uki." & vbCrLf & "Jurusan: Teknik Informatika dan Komputer" & vbCrLf & "NIP: 6281291150387"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(15, 48)
        LabelTitle.Margin = New Padding(4, 0, 4, 0)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(732, 38)
        LabelTitle.TabIndex = 12
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelSubtitle.Location = New Point(20, 86)
        LabelSubtitle.Margin = New Padding(4, 0, 4, 0)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(489, 25)
        LabelSubtitle.TabIndex = 13
        LabelSubtitle.Text = "Panel Utama Manajemen & Penilaian Kinerja Pengajaran Dosen"
        ' 
        ' TabPageRekap
        ' 
        TabPageRekap.Location = New Point(4, 34)
        TabPageRekap.Margin = New Padding(4)
        TabPageRekap.Name = "TabPageRekap"
        TabPageRekap.Padding = New Padding(4)
        TabPageRekap.Size = New Size(1290, 741)
        TabPageRekap.TabIndex = 5
        TabPageRekap.Text = "Rekapitulasi EDOM"
        TabPageRekap.UseVisualStyleBackColor = True
        ' 
        ' TabPageSetup
        ' 
        TabPageSetup.Location = New Point(4, 34)
        TabPageSetup.Margin = New Padding(4)
        TabPageSetup.Name = "TabPageSetup"
        TabPageSetup.Padding = New Padding(4)
        TabPageSetup.Size = New Size(1290, 741)
        TabPageSetup.TabIndex = 4
        TabPageSetup.Text = "Setup EDOM"
        TabPageSetup.UseVisualStyleBackColor = True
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
        TabPageDosen.Location = New Point(4, 34)
        TabPageDosen.Margin = New Padding(4)
        TabPageDosen.Name = "TabPageDosen"
        TabPageDosen.Padding = New Padding(4)
        TabPageDosen.Size = New Size(1290, 741)
        TabPageDosen.TabIndex = 3
        TabPageDosen.Text = "Daftar Dosen"
        TabPageDosen.UseVisualStyleBackColor = True
        ' 
        ' TextBoxCariDosen
        ' 
        TextBoxCariDosen.Location = New Point(26, 25)
        TextBoxCariDosen.Margin = New Padding(4)
        TextBoxCariDosen.Name = "TextBoxCariDosen"
        TextBoxCariDosen.PlaceholderText = "Cari Nama Dosen"
        TextBoxCariDosen.Size = New Size(368, 31)
        TextBoxCariDosen.TabIndex = 24
        ' 
        ' ButtonCariDosen
        ' 
        ButtonCariDosen.Location = New Point(402, 24)
        ButtonCariDosen.Margin = New Padding(4)
        ButtonCariDosen.Name = "ButtonCariDosen"
        ButtonCariDosen.Size = New Size(85, 36)
        ButtonCariDosen.TabIndex = 23
        ButtonCariDosen.Text = "Cari"
        ButtonCariDosen.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(1048, 286)
        Button1.Margin = New Padding(4)
        Button1.Name = "Button1"
        Button1.Size = New Size(209, 36)
        Button1.TabIndex = 22
        Button1.Text = "Reset Password"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' ButtonHapusDosen
        ' 
        ButtonHapusDosen.Location = New Point(1048, 144)
        ButtonHapusDosen.Margin = New Padding(4)
        ButtonHapusDosen.Name = "ButtonHapusDosen"
        ButtonHapusDosen.Size = New Size(209, 36)
        ButtonHapusDosen.TabIndex = 21
        ButtonHapusDosen.Text = "Hapus Dosen"
        ButtonHapusDosen.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahDosen
        ' 
        ButtonTambahDosen.Location = New Point(1048, 75)
        ButtonTambahDosen.Margin = New Padding(4)
        ButtonTambahDosen.Name = "ButtonTambahDosen"
        ButtonTambahDosen.Size = New Size(209, 36)
        ButtonTambahDosen.TabIndex = 20
        ButtonTambahDosen.Text = "Tambah Dosen"
        ButtonTambahDosen.UseVisualStyleBackColor = True
        ' 
        ' ButtonEditDosen
        ' 
        ButtonEditDosen.Location = New Point(1048, 215)
        ButtonEditDosen.Margin = New Padding(4)
        ButtonEditDosen.Name = "ButtonEditDosen"
        ButtonEditDosen.Size = New Size(209, 36)
        ButtonEditDosen.TabIndex = 19
        ButtonEditDosen.Text = "Edit Dosen"
        ButtonEditDosen.UseVisualStyleBackColor = True
        ' 
        ' PanelDosen
        ' 
        PanelDosen.Controls.Add(ListViewDosen)
        PanelDosen.Location = New Point(26, 75)
        PanelDosen.Margin = New Padding(4)
        PanelDosen.Name = "PanelDosen"
        PanelDosen.Size = New Size(989, 639)
        PanelDosen.TabIndex = 18
        ' 
        ' ListViewDosen
        ' 
        ListViewDosen.Columns.AddRange(New ColumnHeader() {ColumnHeader6, ColumnHeader7, ColumnHeader9, ColumnHeader10})
        ListViewDosen.Dock = DockStyle.Fill
        ListViewItem1.Checked = True
        ListViewItem1.StateImageIndex = 1
        ListViewDosen.Items.AddRange(New ListViewItem() {ListViewItem1, ListViewItem2, ListViewItem3})
        ListViewDosen.Location = New Point(0, 0)
        ListViewDosen.Margin = New Padding(4)
        ListViewDosen.Name = "ListViewDosen"
        ListViewDosen.Size = New Size(989, 639)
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
        ColumnHeader7.Text = "Nama"
        ColumnHeader7.Width = 200
        ' 
        ' ColumnHeader9
        ' 
        ColumnHeader9.Text = "Email"
        ColumnHeader9.Width = 240
        ' 
        ' ColumnHeader10
        ' 
        ColumnHeader10.Text = "Login Terakhir"
        ColumnHeader10.Width = 160
        ' 
        ' TabPageKelas
        ' 
        TabPageKelas.Controls.Add(DataGridView1)
        TabPageKelas.Controls.Add(Button6)
        TabPageKelas.Controls.Add(TextBox2)
        TabPageKelas.Controls.Add(GroupBox1)
        TabPageKelas.Location = New Point(4, 34)
        TabPageKelas.Margin = New Padding(4)
        TabPageKelas.Name = "TabPageKelas"
        TabPageKelas.Padding = New Padding(4)
        TabPageKelas.Size = New Size(1290, 741)
        TabPageKelas.TabIndex = 2
        TabPageKelas.Text = "Daftar Kelas"
        TabPageKelas.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {No, Kelas, Dosen_Pengampu, Mata_Kuliah, Tahun_Akademik})
        DataGridView1.Location = New Point(18, 305)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(1244, 408)
        DataGridView1.TabIndex = 3
        ' 
        ' No
        ' 
        No.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        No.FillWeight = 50F
        No.HeaderText = "No"
        No.MinimumWidth = 8
        No.Name = "No"
        ' 
        ' Kelas
        ' 
        Kelas.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Kelas.HeaderText = "Kelas"
        Kelas.MinimumWidth = 8
        Kelas.Name = "Kelas"
        ' 
        ' Dosen_Pengampu
        ' 
        Dosen_Pengampu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Dosen_Pengampu.HeaderText = "Dosen_Pengampu"
        Dosen_Pengampu.MinimumWidth = 8
        Dosen_Pengampu.Name = "Dosen_Pengampu"
        ' 
        ' Mata_Kuliah
        ' 
        Mata_Kuliah.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Mata_Kuliah.HeaderText = "Mata_Kuliah"
        Mata_Kuliah.MinimumWidth = 8
        Mata_Kuliah.Name = "Mata_Kuliah"
        ' 
        ' Tahun_Akademik
        ' 
        Tahun_Akademik.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Tahun_Akademik.HeaderText = "Tahun_Akademik"
        Tahun_Akademik.MinimumWidth = 8
        Tahun_Akademik.Name = "Tahun_Akademik"
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(1150, 256)
        Button6.Name = "Button6"
        Button6.Size = New Size(112, 34)
        Button6.TabIndex = 2
        Button6.Text = "Cari"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(18, 253)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(1113, 37)
        TextBox2.TabIndex = 1
        TextBox2.Text = "Cari Kelas / Dosen / Mata Kuliah"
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
        GroupBox1.Location = New Point(18, 20)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1252, 212)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Input Mapping Kelas"
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(862, 158)
        Button5.Name = "Button5"
        Button5.Size = New Size(167, 34)
        Button5.TabIndex = 11
        Button5.Text = "Reset"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(643, 158)
        Button4.Name = "Button4"
        Button4.Size = New Size(170, 34)
        Button4.TabIndex = 10
        Button4.Text = "Hapus Mapping"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(436, 158)
        Button3.Name = "Button3"
        Button3.Size = New Size(169, 34)
        Button3.TabIndex = 9
        Button3.Text = "Update Mapping"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(233, 158)
        Button2.Name = "Button2"
        Button2.Size = New Size(175, 34)
        Button2.TabIndex = 8
        Button2.Text = "Simpan Mapping"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(851, 29)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(326, 31)
        TextBox1.TabIndex = 7
        ' 
        ' ComboBox3
        ' 
        ComboBox3.FormattingEnabled = True
        ComboBox3.Location = New Point(851, 91)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(326, 33)
        ComboBox3.TabIndex = 6
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(264, 95)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(326, 33)
        ComboBox2.TabIndex = 5
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(264, 29)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(326, 33)
        ComboBox1.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(647, 98)
        Label4.Name = "Label4"
        Label4.Size = New Size(146, 25)
        Label4.TabIndex = 3
        Label4.Text = "Tahun Akademik:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(647, 32)
        Label3.Name = "Label3"
        Label3.Size = New Size(108, 25)
        Label3.TabIndex = 2
        Label3.Text = "Mata Kuliah:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(34, 98)
        Label2.Name = "Label2"
        Label2.Size = New Size(159, 25)
        Label2.TabIndex = 1
        Label2.Text = "Dosen pengampu:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(34, 37)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 25)
        Label1.TabIndex = 0
        Label1.Text = "Kelas:"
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
        TabPageMhs.Location = New Point(4, 34)
        TabPageMhs.Margin = New Padding(4)
        TabPageMhs.Name = "TabPageMhs"
        TabPageMhs.Padding = New Padding(4)
        TabPageMhs.Size = New Size(1290, 741)
        TabPageMhs.TabIndex = 1
        TabPageMhs.Text = "Daftar Mahasiswa"
        TabPageMhs.UseVisualStyleBackColor = True
        ' 
        ' TextBoxCariMhs
        ' 
        TextBoxCariMhs.Location = New Point(28, 31)
        TextBoxCariMhs.Margin = New Padding(4)
        TextBoxCariMhs.Name = "TextBoxCariMhs"
        TextBoxCariMhs.PlaceholderText = "Cari Nama Mahasiswa"
        TextBoxCariMhs.Size = New Size(368, 31)
        TextBoxCariMhs.TabIndex = 19
        ' 
        ' ButtonCariMhs
        ' 
        ButtonCariMhs.Location = New Point(404, 30)
        ButtonCariMhs.Margin = New Padding(4)
        ButtonCariMhs.Name = "ButtonCariMhs"
        ButtonCariMhs.Size = New Size(85, 36)
        ButtonCariMhs.TabIndex = 18
        ButtonCariMhs.Text = "Cari"
        ButtonCariMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtonResetPw
        ' 
        ButtonResetPw.Location = New Point(1050, 290)
        ButtonResetPw.Margin = New Padding(4)
        ButtonResetPw.Name = "ButtonResetPw"
        ButtonResetPw.Size = New Size(209, 36)
        ButtonResetPw.TabIndex = 17
        ButtonResetPw.Text = "Reset Password"
        ButtonResetPw.UseVisualStyleBackColor = True
        ' 
        ' ButtonHapusMhs
        ' 
        ButtonHapusMhs.Location = New Point(1050, 148)
        ButtonHapusMhs.Margin = New Padding(4)
        ButtonHapusMhs.Name = "ButtonHapusMhs"
        ButtonHapusMhs.Size = New Size(209, 36)
        ButtonHapusMhs.TabIndex = 16
        ButtonHapusMhs.Text = "Hapus Mahasiswa"
        ButtonHapusMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahMhs
        ' 
        ButtonTambahMhs.Location = New Point(1050, 79)
        ButtonTambahMhs.Margin = New Padding(4)
        ButtonTambahMhs.Name = "ButtonTambahMhs"
        ButtonTambahMhs.Size = New Size(209, 36)
        ButtonTambahMhs.TabIndex = 15
        ButtonTambahMhs.Text = "Tambah Mahasiswa"
        ButtonTambahMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtoneditMhs
        ' 
        ButtoneditMhs.Location = New Point(1050, 219)
        ButtoneditMhs.Margin = New Padding(4)
        ButtoneditMhs.Name = "ButtoneditMhs"
        ButtoneditMhs.Size = New Size(209, 36)
        ButtoneditMhs.TabIndex = 14
        ButtoneditMhs.Text = "Edit Mahasiswa"
        ButtoneditMhs.UseVisualStyleBackColor = True
        ' 
        ' PanelMhs
        ' 
        PanelMhs.Controls.Add(ListViewMhs)
        PanelMhs.Location = New Point(28, 79)
        PanelMhs.Margin = New Padding(4)
        PanelMhs.Name = "PanelMhs"
        PanelMhs.Size = New Size(989, 635)
        PanelMhs.TabIndex = 13
        ' 
        ' ListViewMhs
        ' 
        ListViewMhs.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5})
        ListViewMhs.Dock = DockStyle.Fill
        ListViewItem4.Checked = True
        ListViewItem4.StateImageIndex = 1
        ListViewMhs.Items.AddRange(New ListViewItem() {ListViewItem4, ListViewItem5, ListViewItem6})
        ListViewMhs.Location = New Point(0, 0)
        ListViewMhs.Margin = New Padding(4)
        ListViewMhs.Name = "ListViewMhs"
        ListViewMhs.Size = New Size(989, 635)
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
        ColumnHeader2.Text = "Nama"
        ColumnHeader2.Width = 200
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Kelas"
        ColumnHeader3.Width = 150
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Email"
        ColumnHeader4.Width = 240
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "Login Terakhir"
        ColumnHeader5.Width = 160
        ' 
        ' TabControl
        ' 
        TabControl.Controls.Add(TabPageMhs)
        TabControl.Controls.Add(TabPageKelas)
        TabControl.Controls.Add(TabPageDosen)
        TabControl.Controls.Add(TabPageSetup)
        TabControl.Controls.Add(TabPageRekap)
        TabControl.Location = New Point(15, 148)
        TabControl.Margin = New Padding(4)
        TabControl.Name = "TabControl"
        TabControl.SelectedIndex = 0
        TabControl.Size = New Size(1298, 779)
        TabControl.TabIndex = 0
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CacheAge = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.EnableCaching = False
        MySqlCommand1.Transaction = Nothing
        ' 
        ' Admin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1328, 941)
        Controls.Add(LabelSubtitle)
        Controls.Add(LabelTitle)
        Controls.Add(ButtonAkun)
        Controls.Add(ButtonLogout)
        Controls.Add(LabelHeader)
        Controls.Add(MenuStrip1)
        Controls.Add(TabControl)
        Margin = New Padding(4)
        Name = "Admin"
        Text = "Admin - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabPageDosen.ResumeLayout(False)
        TabPageDosen.PerformLayout()
        PanelDosen.ResumeLayout(False)
        TabPageKelas.ResumeLayout(False)
        TabPageKelas.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button6 As Button
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
    Friend WithEvents No As DataGridViewTextBoxColumn
    Friend WithEvents Kelas As DataGridViewTextBoxColumn
    Friend WithEvents Dosen_Pengampu As DataGridViewTextBoxColumn
    Friend WithEvents Mata_Kuliah As DataGridViewTextBoxColumn
    Friend WithEvents Tahun_Akademik As DataGridViewTextBoxColumn
End Class
