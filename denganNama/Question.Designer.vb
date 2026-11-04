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
        Panel1 = New Panel()
        LabelQA1 = New Label()
        RadioButton1 = New RadioButton()
        RadioButton3 = New RadioButton()
        RadioButton4 = New RadioButton()
        RadioButton5 = New RadioButton()
        RadioButton2 = New RadioButton()
        Panel2 = New Panel()
        LabelQA2 = New Label()
        RadioButton6 = New RadioButton()
        RadioButton7 = New RadioButton()
        RadioButton8 = New RadioButton()
        RadioButton9 = New RadioButton()
        RadioButton10 = New RadioButton()
        TabPagePengetahuan = New TabPage()
        TabPageKepribadian = New TabPage()
        TabPageSosial = New TabPage()
        LabelHeader = New Label()
        ButtonSubmit = New Button()
        ButtonReset = New Button()
        MenuStrip1.SuspendLayout()
        TabControl.SuspendLayout()
        TabPagePendagogik.SuspendLayout()
        PanelPendagogik.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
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
        TabControl.Location = New Point(12, 134)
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
        PanelPendagogik.AllowDrop = True
        PanelPendagogik.AutoScroll = True
        PanelPendagogik.Controls.Add(Panel1)
        PanelPendagogik.Controls.Add(Panel2)
        PanelPendagogik.FlowDirection = FlowDirection.TopDown
        PanelPendagogik.Location = New Point(6, 6)
        PanelPendagogik.Name = "PanelPendagogik"
        PanelPendagogik.Size = New Size(738, 362)
        PanelPendagogik.TabIndex = 0
        PanelPendagogik.WrapContents = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(LabelQA1)
        Panel1.Controls.Add(RadioButton1)
        Panel1.Controls.Add(RadioButton3)
        Panel1.Controls.Add(RadioButton4)
        Panel1.Controls.Add(RadioButton5)
        Panel1.Controls.Add(RadioButton2)
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(365, 196)
        Panel1.TabIndex = 17
        ' 
        ' LabelQA1
        ' 
        LabelQA1.AutoSize = True
        LabelQA1.Location = New Point(3, 12)
        LabelQA1.Name = "LabelQA1"
        LabelQA1.Size = New Size(272, 20)
        LabelQA1.TabIndex = 10
        LabelQA1.Text = "1. Penguasaan materi kuliah oleh dosen:"
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(3, 45)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(38, 24)
        RadioButton1.TabIndex = 11
        RadioButton1.TabStop = True
        RadioButton1.Text = "1"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Location = New Point(3, 105)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(38, 24)
        RadioButton3.TabIndex = 13
        RadioButton3.TabStop = True
        RadioButton3.Text = "3"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.Location = New Point(3, 135)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(38, 24)
        RadioButton4.TabIndex = 14
        RadioButton4.TabStop = True
        RadioButton4.Text = "4"
        RadioButton4.UseVisualStyleBackColor = True
        ' 
        ' RadioButton5
        ' 
        RadioButton5.AutoSize = True
        RadioButton5.Location = New Point(3, 165)
        RadioButton5.Name = "RadioButton5"
        RadioButton5.Size = New Size(38, 24)
        RadioButton5.TabIndex = 15
        RadioButton5.TabStop = True
        RadioButton5.Text = "5"
        RadioButton5.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(3, 75)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(38, 24)
        RadioButton2.TabIndex = 12
        RadioButton2.TabStop = True
        RadioButton2.Text = "2"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(LabelQA2)
        Panel2.Controls.Add(RadioButton6)
        Panel2.Controls.Add(RadioButton7)
        Panel2.Controls.Add(RadioButton8)
        Panel2.Controls.Add(RadioButton9)
        Panel2.Controls.Add(RadioButton10)
        Panel2.Location = New Point(3, 205)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(365, 196)
        Panel2.TabIndex = 18
        ' 
        ' LabelQA2
        ' 
        LabelQA2.AutoSize = True
        LabelQA2.Location = New Point(3, 12)
        LabelQA2.Name = "LabelQA2"
        LabelQA2.Size = New Size(272, 20)
        LabelQA2.TabIndex = 10
        LabelQA2.Text = "2. Penguasaan materi kuliah oleh dosen:"
        ' 
        ' RadioButton6
        ' 
        RadioButton6.AutoSize = True
        RadioButton6.Location = New Point(3, 45)
        RadioButton6.Name = "RadioButton6"
        RadioButton6.Size = New Size(38, 24)
        RadioButton6.TabIndex = 11
        RadioButton6.TabStop = True
        RadioButton6.Text = "1"
        RadioButton6.UseVisualStyleBackColor = True
        ' 
        ' RadioButton7
        ' 
        RadioButton7.AutoSize = True
        RadioButton7.Location = New Point(3, 105)
        RadioButton7.Name = "RadioButton7"
        RadioButton7.Size = New Size(38, 24)
        RadioButton7.TabIndex = 13
        RadioButton7.TabStop = True
        RadioButton7.Text = "3"
        RadioButton7.UseVisualStyleBackColor = True
        ' 
        ' RadioButton8
        ' 
        RadioButton8.AutoSize = True
        RadioButton8.Location = New Point(3, 135)
        RadioButton8.Name = "RadioButton8"
        RadioButton8.Size = New Size(38, 24)
        RadioButton8.TabIndex = 14
        RadioButton8.TabStop = True
        RadioButton8.Text = "4"
        RadioButton8.UseVisualStyleBackColor = True
        ' 
        ' RadioButton9
        ' 
        RadioButton9.AutoSize = True
        RadioButton9.Location = New Point(3, 165)
        RadioButton9.Name = "RadioButton9"
        RadioButton9.Size = New Size(38, 24)
        RadioButton9.TabIndex = 15
        RadioButton9.TabStop = True
        RadioButton9.Text = "5"
        RadioButton9.UseVisualStyleBackColor = True
        ' 
        ' RadioButton10
        ' 
        RadioButton10.AutoSize = True
        RadioButton10.Location = New Point(3, 75)
        RadioButton10.Name = "RadioButton10"
        RadioButton10.Size = New Size(38, 24)
        RadioButton10.TabIndex = 12
        RadioButton10.TabStop = True
        RadioButton10.Text = "2"
        RadioButton10.UseVisualStyleBackColor = True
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
        LabelHeader.Location = New Point(16, 71)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(255, 60)
        LabelHeader.TabIndex = 9
        LabelHeader.Text = "Nama Dosen: Ibra Setiadiawian, N.Sp" & vbCrLf & "Mata Kuliah: Algoritma Jacobi" & vbCrLf & "Tahun Ajaran : 2026/2027 Ganjil" & vbCrLf
        ' 
        ' ButtonSubmit
        ' 
        ButtonSubmit.Location = New Point(569, 561)
        ButtonSubmit.Name = "ButtonSubmit"
        ButtonSubmit.Size = New Size(197, 29)
        ButtonSubmit.TabIndex = 10
        ButtonSubmit.Text = "Submit"
        ButtonSubmit.UseVisualStyleBackColor = True
        ' 
        ' ButtonReset
        ' 
        ButtonReset.Location = New Point(357, 561)
        ButtonReset.Name = "ButtonReset"
        ButtonReset.Size = New Size(197, 29)
        ButtonReset.TabIndex = 11
        ButtonReset.Text = "Reset"
        ButtonReset.UseVisualStyleBackColor = True
        ' 
        ' Question
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(782, 613)
        Controls.Add(ButtonReset)
        Controls.Add(ButtonSubmit)
        Controls.Add(LabelHeader)
        Controls.Add(TabControl)
        Controls.Add(MenuStrip1)
        Name = "Question"
        Text = "Question"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TabControl.ResumeLayout(False)
        TabPagePendagogik.ResumeLayout(False)
        PanelPendagogik.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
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
    Friend WithEvents LabelQA1 As Label
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents LabelQA2 As Label
    Friend WithEvents RadioButton6 As RadioButton
    Friend WithEvents RadioButton7 As RadioButton
    Friend WithEvents RadioButton8 As RadioButton
    Friend WithEvents RadioButton9 As RadioButton
    Friend WithEvents RadioButton10 As RadioButton
    Friend WithEvents ButtonSubmit As Button
    Friend WithEvents ButtonReset As Button
End Class
