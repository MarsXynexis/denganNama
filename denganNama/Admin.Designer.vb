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
        Dim ListViewItem7 As ListViewItem = New ListViewItem(New String() {"1", "Ibra Setiawadiawan, N.Sp.,", "Teknik Informatika - 98", "ibra@pnj.ac.id"}, -1)
        Dim ListViewItem8 As ListViewItem = New ListViewItem(New String() {"2", "Skeletonayla, S.Ke, L.E., T.On", "Teknik Skeleton - 3C", "nayla@pnj.ac.id"}, -1)
        Dim ListViewItem9 As ListViewItem = New ListViewItem(New String() {"3", "M. Abdul Raziq Siddiq", "Teknik Informatika - 1", "m.abdul.raziq.siddiq.tik25@pnj.ac.id"}, -1)
        Dim ListViewItem10 As ListViewItem = New ListViewItem(New String() {"1", "Ibra Setiawadiawan, N.Sp.,", "ibra@pnj.ac.id"}, -1)
        Dim ListViewItem11 As ListViewItem = New ListViewItem(New String() {"2", "Skeletonayla, S.Ke, L.E., T.On", "nayla@pnj.ac.id"}, -1)
        Dim ListViewItem12 As ListViewItem = New ListViewItem(New String() {"3", "M. Abdul Raziq Siddiq", "m.abdul.raziq.siddiq.tik25@pnj.ac.id"}, -1)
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
        TabPageKelas = New TabPage()
        TabPageMhs = New TabPage()
        PanelMhs = New Panel()
        ListViewMhs = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ButtoneditMhs = New Button()
        ButtonTambahMhs = New Button()
        ButtonHapusMhs = New Button()
        TabControl = New TabControl()
        ButtonResetPw = New Button()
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
        ButtonCariMhs = New Button()
        TextBoxCariMhs = New TextBox()
        TextBoxCariDosen = New TextBox()
        ButtonCariDosen = New Button()
        MenuStrip1.SuspendLayout()
        TabPageDosen.SuspendLayout()
        TabPageMhs.SuspendLayout()
        PanelMhs.SuspendLayout()
        TabControl.SuspendLayout()
        PanelDosen.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, AboutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1062, 28)
        MenuStrip1.TabIndex = 8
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
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {PanduanToolStripMenuItem, AboutToolStripMenuItem1})
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(64, 24)
        AboutToolStripMenuItem.Text = "About"
        ' 
        ' PanduanToolStripMenuItem
        ' 
        PanduanToolStripMenuItem.Name = "PanduanToolStripMenuItem"
        PanduanToolStripMenuItem.Size = New Size(148, 26)
        PanduanToolStripMenuItem.Text = "Panduan"
        ' 
        ' AboutToolStripMenuItem1
        ' 
        AboutToolStripMenuItem1.Name = "AboutToolStripMenuItem1"
        AboutToolStripMenuItem1.Size = New Size(148, 26)
        AboutToolStripMenuItem1.Text = "About"
        ' 
        ' ButtonAkun
        ' 
        ButtonAkun.Location = New Point(945, 38)
        ButtonAkun.Name = "ButtonAkun"
        ButtonAkun.Size = New Size(101, 29)
        ButtonAkun.TabIndex = 11
        ButtonAkun.Text = "Akun Saya"
        ButtonAkun.UseVisualStyleBackColor = True
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.Location = New Point(945, 70)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(101, 29)
        ButtonLogout.TabIndex = 10
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(655, 38)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(284, 60)
        LabelHeader.TabIndex = 9
        LabelHeader.Text = "Nama: Ferry Irwandi, S.Uki." & vbCrLf & "Jurusan: Teknik Informatika dan Komputer" & vbCrLf & "NIP: 6281291150387"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(12, 38)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(593, 31)
        LabelTitle.TabIndex = 12
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelSubtitle.Location = New Point(16, 69)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(414, 20)
        LabelSubtitle.TabIndex = 13
        LabelSubtitle.Text = "Panel Utama Manajemen & Penilaian Kinerja Pengajaran Dosen"
        ' 
        ' TabPageRekap
        ' 
        TabPageRekap.Location = New Point(4, 29)
        TabPageRekap.Name = "TabPageRekap"
        TabPageRekap.Padding = New Padding(3)
        TabPageRekap.Size = New Size(1030, 590)
        TabPageRekap.TabIndex = 5
        TabPageRekap.Text = "Rekapitulasi EDOM"
        TabPageRekap.UseVisualStyleBackColor = True
        ' 
        ' TabPageSetup
        ' 
        TabPageSetup.Location = New Point(4, 29)
        TabPageSetup.Name = "TabPageSetup"
        TabPageSetup.Padding = New Padding(3)
        TabPageSetup.Size = New Size(1030, 590)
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
        TabPageDosen.Location = New Point(4, 29)
        TabPageDosen.Name = "TabPageDosen"
        TabPageDosen.Padding = New Padding(3)
        TabPageDosen.Size = New Size(1030, 590)
        TabPageDosen.TabIndex = 3
        TabPageDosen.Text = "Daftar Dosen"
        TabPageDosen.UseVisualStyleBackColor = True
        ' 
        ' TabPageKelas
        ' 
        TabPageKelas.Location = New Point(4, 29)
        TabPageKelas.Name = "TabPageKelas"
        TabPageKelas.Padding = New Padding(3)
        TabPageKelas.Size = New Size(1030, 590)
        TabPageKelas.TabIndex = 2
        TabPageKelas.Text = "Daftar Kelas"
        TabPageKelas.UseVisualStyleBackColor = True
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
        TabPageMhs.Location = New Point(4, 29)
        TabPageMhs.Name = "TabPageMhs"
        TabPageMhs.Padding = New Padding(3)
        TabPageMhs.Size = New Size(1030, 590)
        TabPageMhs.TabIndex = 1
        TabPageMhs.Text = "Daftar Mahasiswa"
        TabPageMhs.UseVisualStyleBackColor = True
        ' 
        ' PanelMhs
        ' 
        PanelMhs.Controls.Add(ListViewMhs)
        PanelMhs.Location = New Point(22, 63)
        PanelMhs.Name = "PanelMhs"
        PanelMhs.Size = New Size(791, 508)
        PanelMhs.TabIndex = 13
        ' 
        ' ListViewMhs
        ' 
        ListViewMhs.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5})
        ListViewMhs.Dock = DockStyle.Fill
        ListViewItem7.Checked = True
        ListViewItem7.StateImageIndex = 1
        ListViewMhs.Items.AddRange(New ListViewItem() {ListViewItem7, ListViewItem8, ListViewItem9})
        ListViewMhs.Location = New Point(0, 0)
        ListViewMhs.Name = "ListViewMhs"
        ListViewMhs.Size = New Size(791, 508)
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
        ' ButtoneditMhs
        ' 
        ButtoneditMhs.Location = New Point(840, 175)
        ButtoneditMhs.Name = "ButtoneditMhs"
        ButtoneditMhs.Size = New Size(167, 29)
        ButtoneditMhs.TabIndex = 14
        ButtoneditMhs.Text = "Edit Mahasiswa"
        ButtoneditMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahMhs
        ' 
        ButtonTambahMhs.Location = New Point(840, 63)
        ButtonTambahMhs.Name = "ButtonTambahMhs"
        ButtonTambahMhs.Size = New Size(167, 29)
        ButtonTambahMhs.TabIndex = 15
        ButtonTambahMhs.Text = "Tambah Mahasiswa"
        ButtonTambahMhs.UseVisualStyleBackColor = True
        ' 
        ' ButtonHapusMhs
        ' 
        ButtonHapusMhs.Location = New Point(840, 118)
        ButtonHapusMhs.Name = "ButtonHapusMhs"
        ButtonHapusMhs.Size = New Size(167, 29)
        ButtonHapusMhs.TabIndex = 16
        ButtonHapusMhs.Text = "Hapus Mahasiswa"
        ButtonHapusMhs.UseVisualStyleBackColor = True
        ' 
        ' TabControl
        ' 
        TabControl.Controls.Add(TabPageMhs)
        TabControl.Controls.Add(TabPageKelas)
        TabControl.Controls.Add(TabPageDosen)
        TabControl.Controls.Add(TabPageSetup)
        TabControl.Controls.Add(TabPageRekap)
        TabControl.Location = New Point(12, 118)
        TabControl.Name = "TabControl"
        TabControl.SelectedIndex = 0
        TabControl.Size = New Size(1038, 623)
        TabControl.TabIndex = 0
        ' 
        ' ButtonResetPw
        ' 
        ButtonResetPw.Location = New Point(840, 232)
        ButtonResetPw.Name = "ButtonResetPw"
        ButtonResetPw.Size = New Size(167, 29)
        ButtonResetPw.TabIndex = 17
        ButtonResetPw.Text = "Reset Password"
        ButtonResetPw.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(838, 229)
        Button1.Name = "Button1"
        Button1.Size = New Size(167, 29)
        Button1.TabIndex = 22
        Button1.Text = "Reset Password"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' ButtonHapusDosen
        ' 
        ButtonHapusDosen.Location = New Point(838, 115)
        ButtonHapusDosen.Name = "ButtonHapusDosen"
        ButtonHapusDosen.Size = New Size(167, 29)
        ButtonHapusDosen.TabIndex = 21
        ButtonHapusDosen.Text = "Hapus Dosen"
        ButtonHapusDosen.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahDosen
        ' 
        ButtonTambahDosen.Location = New Point(838, 60)
        ButtonTambahDosen.Name = "ButtonTambahDosen"
        ButtonTambahDosen.Size = New Size(167, 29)
        ButtonTambahDosen.TabIndex = 20
        ButtonTambahDosen.Text = "Tambah Dosen"
        ButtonTambahDosen.UseVisualStyleBackColor = True
        ' 
        ' ButtonEditDosen
        ' 
        ButtonEditDosen.Location = New Point(838, 172)
        ButtonEditDosen.Name = "ButtonEditDosen"
        ButtonEditDosen.Size = New Size(167, 29)
        ButtonEditDosen.TabIndex = 19
        ButtonEditDosen.Text = "Edit Dosen"
        ButtonEditDosen.UseVisualStyleBackColor = True
        ' 
        ' PanelDosen
        ' 
        PanelDosen.Controls.Add(ListViewDosen)
        PanelDosen.Location = New Point(21, 60)
        PanelDosen.Name = "PanelDosen"
        PanelDosen.Size = New Size(791, 511)
        PanelDosen.TabIndex = 18
        ' 
        ' ListViewDosen
        ' 
        ListViewDosen.Columns.AddRange(New ColumnHeader() {ColumnHeader6, ColumnHeader7, ColumnHeader9, ColumnHeader10})
        ListViewDosen.Dock = DockStyle.Fill
        ListViewItem10.Checked = True
        ListViewItem10.StateImageIndex = 1
        ListViewDosen.Items.AddRange(New ListViewItem() {ListViewItem10, ListViewItem11, ListViewItem12})
        ListViewDosen.Location = New Point(0, 0)
        ListViewDosen.Name = "ListViewDosen"
        ListViewDosen.Size = New Size(791, 511)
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
        ' ButtonCariMhs
        ' 
        ButtonCariMhs.Location = New Point(323, 24)
        ButtonCariMhs.Name = "ButtonCariMhs"
        ButtonCariMhs.Size = New Size(68, 29)
        ButtonCariMhs.TabIndex = 18
        ButtonCariMhs.Text = "Cari"
        ButtonCariMhs.UseVisualStyleBackColor = True
        ' 
        ' TextBoxCariMhs
        ' 
        TextBoxCariMhs.Location = New Point(22, 25)
        TextBoxCariMhs.Name = "TextBoxCariMhs"
        TextBoxCariMhs.PlaceholderText = "Cari Nama Mahasiswa"
        TextBoxCariMhs.Size = New Size(295, 27)
        TextBoxCariMhs.TabIndex = 19
        ' 
        ' TextBoxCariDosen
        ' 
        TextBoxCariDosen.Location = New Point(21, 20)
        TextBoxCariDosen.Name = "TextBoxCariDosen"
        TextBoxCariDosen.PlaceholderText = "Cari Nama Dosen"
        TextBoxCariDosen.Size = New Size(295, 27)
        TextBoxCariDosen.TabIndex = 24
        ' 
        ' ButtonCariDosen
        ' 
        ButtonCariDosen.Location = New Point(322, 19)
        ButtonCariDosen.Name = "ButtonCariDosen"
        ButtonCariDosen.Size = New Size(68, 29)
        ButtonCariDosen.TabIndex = 23
        ButtonCariDosen.Text = "Cari"
        ButtonCariDosen.UseVisualStyleBackColor = True
        ' 
        ' Admin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1062, 753)
        Controls.Add(LabelSubtitle)
        Controls.Add(LabelTitle)
        Controls.Add(ButtonAkun)
        Controls.Add(ButtonLogout)
        Controls.Add(LabelHeader)
        Controls.Add(MenuStrip1)
        Controls.Add(TabControl)
        Name = "Admin"
        Text = "Admin - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabPageDosen.ResumeLayout(False)
        TabPageDosen.PerformLayout()
        TabPageMhs.ResumeLayout(False)
        TabPageMhs.PerformLayout()
        PanelMhs.ResumeLayout(False)
        TabControl.ResumeLayout(False)
        PanelDosen.ResumeLayout(False)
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
End Class
