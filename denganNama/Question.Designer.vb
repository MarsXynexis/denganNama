<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Question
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
        TabControl = New TabControl()
        TabPagePendagogik = New TabPage()
        PanelPendagogik = New FlowLayoutPanel()
        TabPagePengetahuan = New TabPage()
        TabPageKepribadian = New TabPage()
        TabPageSosial = New TabPage()
        LabelHeader = New Label()
        ButtonSubmit = New Button()
        ButtonReset = New Button()
        LabelSubtitle = New Label()
        LabelTitle = New Label()
        MenuStrip1.SuspendLayout()
        TabControl.SuspendLayout()
        TabPagePendagogik.SuspendLayout()
        PanelPendagogik.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, AboutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(782, 28)
        MenuStrip1.TabIndex = 7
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
        ' TabControl
        ' 
        TabControl.Controls.Add(TabPagePendagogik)
        TabControl.Controls.Add(TabPagePengetahuan)
        TabControl.Controls.Add(TabPageKepribadian)
        TabControl.Controls.Add(TabPageSosial)
        TabControl.Location = New Point(12, 177)
        TabControl.Name = "TabControl"
        TabControl.SelectedIndex = 0
        TabControl.Size = New Size(758, 407)
        TabControl.TabIndex = 8
        ' 
        ' TabPagePendagogik
        ' 
        TabPagePendagogik.Controls.Add(PanelPendagogik)
        TabPagePendagogik.Location = New Point(4, 29)
        TabPagePendagogik.Name = "TabPagePendagogik"
        TabPagePendagogik.Padding = New Padding(3)
        TabPagePendagogik.Size = New Size(750, 374)
        TabPagePendagogik.TabIndex = 0
        TabPagePendagogik.Text = "Pendagogik"
        TabPagePendagogik.UseVisualStyleBackColor = True
        ' 
        ' PanelPendagogik
        ' 
        PanelPendagogik.AutoScroll = True
        PanelPendagogik.Dock = DockStyle.Fill
        PanelPendagogik.FlowDirection = FlowDirection.TopDown
        PanelPendagogik.Location = New Point(3, 3)
        PanelPendagogik.Name = "PanelPendagogik"
        PanelPendagogik.Size = New Size(744, 368)
        PanelPendagogik.TabIndex = 0
        PanelPendagogik.WrapContents = False
        ' 
        ' TabPagePengetahuan
        ' 
        TabPagePengetahuan.Location = New Point(4, 29)
        TabPagePengetahuan.Name = "TabPagePengetahuan"
        TabPagePengetahuan.Padding = New Padding(3)
        TabPagePengetahuan.Size = New Size(750, 374)
        TabPagePengetahuan.TabIndex = 1
        TabPagePengetahuan.Text = "Pengetahuan"
        TabPagePengetahuan.UseVisualStyleBackColor = True
        ' 
        ' TabPageKepribadian
        ' 
        TabPageKepribadian.Location = New Point(4, 29)
        TabPageKepribadian.Name = "TabPageKepribadian"
        TabPageKepribadian.Padding = New Padding(3)
        TabPageKepribadian.Size = New Size(750, 374)
        TabPageKepribadian.TabIndex = 2
        TabPageKepribadian.Text = "Kepribadian"
        TabPageKepribadian.UseVisualStyleBackColor = True
        ' 
        ' TabPageSosial
        ' 
        TabPageSosial.Location = New Point(4, 29)
        TabPageSosial.Name = "TabPageSosial"
        TabPageSosial.Padding = New Padding(3)
        TabPageSosial.Size = New Size(750, 374)
        TabPageSosial.TabIndex = 3
        TabPageSosial.Text = "Sosial"
        TabPageSosial.UseVisualStyleBackColor = True
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(16, 105)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(255, 60)
        LabelHeader.TabIndex = 9
        LabelHeader.Text = "Nama Dosen: -" & vbCrLf & "Mata Kuliah: -" & vbCrLf & "Periode: -" & vbCrLf
        ' 
        ' ButtonSubmit
        ' 
        ButtonSubmit.Location = New Point(570, 609)
        ButtonSubmit.Name = "ButtonSubmit"
        ButtonSubmit.Size = New Size(197, 29)
        ButtonSubmit.TabIndex = 10
        ButtonSubmit.Text = "Submit"
        ButtonSubmit.UseVisualStyleBackColor = True
        ' 
        ' ButtonReset
        ' 
        ButtonReset.Location = New Point(358, 609)
        ButtonReset.Name = "ButtonReset"
        ButtonReset.Size = New Size(197, 29)
        ButtonReset.TabIndex = 11
        ButtonReset.Text = "Reset"
        ButtonReset.UseVisualStyleBackColor = True
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelSubtitle.Location = New Point(20, 68)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(280, 20)
        LabelSubtitle.TabIndex = 17
        LabelSubtitle.Text = "Panel Penilaian Kinerja Pengajaran Dosen"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(16, 37)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(593, 31)
        LabelTitle.TabIndex = 16
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' Question
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(782, 664)
        Controls.Add(LabelSubtitle)
        Controls.Add(LabelTitle)
        Controls.Add(ButtonReset)
        Controls.Add(ButtonSubmit)
        Controls.Add(LabelHeader)
        Controls.Add(TabControl)
        Controls.Add(MenuStrip1)
        Name = "Question"
        Text = "Question - EDOM By Tandain"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabControl.ResumeLayout(False)
        TabPagePendagogik.ResumeLayout(False)
        PanelPendagogik.ResumeLayout(False)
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
    Friend WithEvents TabControl As TabControl
    Friend WithEvents TabPagePendagogik As TabPage
    Friend WithEvents TabPagePengetahuan As TabPage
    Friend WithEvents LabelHeader As Label
    Friend WithEvents TabPageKepribadian As TabPage
    Friend WithEvents TabPageSosial As TabPage
    Friend WithEvents PanelPendagogik As FlowLayoutPanel
    Friend WithEvents ButtonSubmit As Button
    Friend WithEvents ButtonReset As Button
    Friend WithEvents LabelSubtitle As Label
    Friend WithEvents LabelTitle As Label
End Class
