<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Home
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
        Dim ListViewItem1 As ListViewItem = New ListViewItem(New String() {"1", "Ibra Setiawadiawan, N.Sp.,", "Algoritma Jacobi", "Belum Diisi", ""}, -1)
        Dim ListViewItem2 As ListViewItem = New ListViewItem(New String() {"2", "Skeletonayla, S.Ke, L.E., T.On", "Skeletonigraf", "Sudah Diisi"}, -1)
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        AkunSayaToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        PanduanToolStripMenuItem = New ToolStripMenuItem()
        AboutToolStripMenuItem1 = New ToolStripMenuItem()
        Panel2 = New Panel()
        ListViewDosen = New ListView()
        No = New ColumnHeader()
        NamaDosen = New ColumnHeader()
        Matkul = New ColumnHeader()
        Status = New ColumnHeader()
        LabelHeader = New Label()
        ComboBoxTahun = New ComboBox()
        ButtonLogout = New Button()
        ButtonMulai = New Button()
        ButtonAkun = New Button()
        Panel1 = New Panel()
        LabelSubtitle = New Label()
        LabelTitle = New Label()
        MenuStrip1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, AboutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(664, 28)
        MenuStrip1.TabIndex = 6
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
        ' Panel2
        ' 
        Panel2.Controls.Add(ListViewDosen)
        Panel2.Location = New Point(20, 200)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(603, 287)
        Panel2.TabIndex = 7
        ' 
        ' ListViewDosen
        ' 
        ListViewDosen.Columns.AddRange(New ColumnHeader() {No, NamaDosen, Matkul, Status})
        ListViewDosen.Dock = DockStyle.Fill
        ListViewItem1.Checked = True
        ListViewItem1.StateImageIndex = 1
        ListViewDosen.Items.AddRange(New ListViewItem() {ListViewItem1, ListViewItem2})
        ListViewDosen.Location = New Point(0, 0)
        ListViewDosen.Name = "ListViewDosen"
        ListViewDosen.Size = New Size(603, 287)
        ListViewDosen.TabIndex = 3
        ListViewDosen.UseCompatibleStateImageBehavior = False
        ListViewDosen.View = View.Details
        ' 
        ' No
        ' 
        No.Text = "No"
        No.Width = 48
        ' 
        ' NamaDosen
        ' 
        NamaDosen.Text = "Nama Dosen"
        NamaDosen.Width = 200
        ' 
        ' Matkul
        ' 
        Matkul.Text = "Mata Kuliah"
        Matkul.Width = 150
        ' 
        ' Status
        ' 
        Status.Text = "Status"
        Status.TextAlign = HorizontalAlignment.Center
        Status.Width = 100
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(140, 80)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(218, 60)
        LabelHeader.TabIndex = 0
        LabelHeader.Text = "Nama: M. Abdul Raziq Siddiq" & vbCrLf & "Kelas: Teknik Informatika '25 - C" & vbCrLf & "NIM: 2507411052" & vbCrLf
        ' 
        ' ComboBoxTahun
        ' 
        ComboBoxTahun.FormattingEnabled = True
        ComboBoxTahun.Items.AddRange(New Object() {"2026/2027 Ganjil", "2026/2067 Genap"})
        ComboBoxTahun.Location = New Point(20, 154)
        ComboBoxTahun.Name = "ComboBoxTahun"
        ComboBoxTahun.Size = New Size(603, 28)
        ComboBoxTahun.TabIndex = 2
        ComboBoxTahun.Text = "--Pilih Tahun Akademik--"
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.Location = New Point(20, 112)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(101, 29)
        ButtonLogout.TabIndex = 5
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True
        ' 
        ' ButtonMulai
        ' 
        ButtonMulai.Location = New Point(16, 493)
        ButtonMulai.Name = "ButtonMulai"
        ButtonMulai.Size = New Size(607, 29)
        ButtonMulai.TabIndex = 4
        ButtonMulai.Text = "Mulai Kuisioner"
        ButtonMulai.UseVisualStyleBackColor = True
        ' 
        ' ButtonAkun
        ' 
        ButtonAkun.Location = New Point(20, 80)
        ButtonAkun.Name = "ButtonAkun"
        ButtonAkun.Size = New Size(101, 29)
        ButtonAkun.TabIndex = 6
        ButtonAkun.Text = "Akun Saya"
        ButtonAkun.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(LabelSubtitle)
        Panel1.Controls.Add(ButtonAkun)
        Panel1.Controls.Add(LabelTitle)
        Panel1.Controls.Add(ButtonMulai)
        Panel1.Controls.Add(ButtonLogout)
        Panel1.Controls.Add(ComboBoxTahun)
        Panel1.Controls.Add(LabelHeader)
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(12, 31)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(640, 537)
        Panel1.TabIndex = 7
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelSubtitle.Location = New Point(20, 40)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(280, 20)
        LabelSubtitle.TabIndex = 15
        LabelSubtitle.Text = "Panel Penilaian Kinerja Pengajaran Dosen"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(16, 9)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(593, 31)
        LabelTitle.TabIndex = 14
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' Home
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(664, 580)
        Controls.Add(MenuStrip1)
        Controls.Add(Panel1)
        Name = "Home"
        Text = "Home - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel2 As Panel
    Friend WithEvents ListViewDosen As ListView
    Friend WithEvents No As ColumnHeader
    Friend WithEvents NamaDosen As ColumnHeader
    Friend WithEvents Matkul As ColumnHeader
    Friend WithEvents Status As ColumnHeader
    Friend WithEvents LabelHeader As Label
    Friend WithEvents ComboBoxTahun As ComboBox
    Friend WithEvents ButtonLogout As Button
    Friend WithEvents ButtonMulai As Button
    Friend WithEvents ButtonAkun As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents AkunSayaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PanduanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents LabelSubtitle As Label
    Friend WithEvents LabelTitle As Label
End Class
