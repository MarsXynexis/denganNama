<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AkunSaya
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
        ButtonSImpan = New Button()
        Panel = New Panel()
        LabelHeader = New Label()
        TextBoxKonfirPw = New TextBox()
        LabelKonfirmasiPw = New Label()
        TextBoxPwBaru = New TextBox()
        LabelPw = New Label()
        LabelTitle = New Label()
        LabelGantiPw = New Label()
        Panel.SuspendLayout()
        SuspendLayout()
        ' 
        ' ButtonSImpan
        ' 
        ButtonSImpan.Location = New Point(252, 358)
        ButtonSImpan.Name = "ButtonSImpan"
        ButtonSImpan.Size = New Size(94, 29)
        ButtonSImpan.TabIndex = 6
        ButtonSImpan.Text = "Simpan"
        ButtonSImpan.UseVisualStyleBackColor = True
        ' 
        ' Panel
        ' 
        Panel.Controls.Add(LabelGantiPw)
        Panel.Controls.Add(LabelTitle)
        Panel.Controls.Add(LabelHeader)
        Panel.Controls.Add(TextBoxKonfirPw)
        Panel.Controls.Add(LabelKonfirmasiPw)
        Panel.Controls.Add(TextBoxPwBaru)
        Panel.Controls.Add(LabelPw)
        Panel.Controls.Add(ButtonSImpan)
        Panel.Location = New Point(12, 12)
        Panel.Name = "Panel"
        Panel.Size = New Size(358, 409)
        Panel.TabIndex = 7
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(16, 54)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(291, 80)
        LabelHeader.TabIndex = 13
        LabelHeader.Text = "Nama: M. Abdul Raziq Siddiq" & vbCrLf & "Kelas: Teknik Informatika '25 - C" & vbCrLf & "NIM: 2507411052" & vbCrLf & "Email: m.abdul.raziq.siddiq.tik25@pnj.ac.id"
        ' 
        ' TextBoxKonfirPw
        ' 
        TextBoxKonfirPw.Location = New Point(16, 308)
        TextBoxKonfirPw.Name = "TextBoxKonfirPw"
        TextBoxKonfirPw.Size = New Size(330, 27)
        TextBoxKonfirPw.TabIndex = 12
        ' 
        ' LabelKonfirmasiPw
        ' 
        LabelKonfirmasiPw.AutoSize = True
        LabelKonfirmasiPw.Location = New Point(16, 276)
        LabelKonfirmasiPw.Name = "LabelKonfirmasiPw"
        LabelKonfirmasiPw.Size = New Size(182, 20)
        LabelKonfirmasiPw.TabIndex = 11
        LabelKonfirmasiPw.Text = "Konfirmasi Password Baru:"
        ' 
        ' TextBoxPwBaru
        ' 
        TextBoxPwBaru.Location = New Point(16, 237)
        TextBoxPwBaru.Name = "TextBoxPwBaru"
        TextBoxPwBaru.Size = New Size(330, 27)
        TextBoxPwBaru.TabIndex = 10
        ' 
        ' LabelPw
        ' 
        LabelPw.AutoSize = True
        LabelPw.Location = New Point(16, 205)
        LabelPw.Name = "LabelPw"
        LabelPw.Size = New Size(107, 20)
        LabelPw.TabIndex = 9
        LabelPw.Text = "Password Baru:"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(107, 11)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(141, 31)
        LabelTitle.TabIndex = 15
        LabelTitle.Text = "Detail Akun"
        ' 
        ' LabelGantiPw
        ' 
        LabelGantiPw.AutoSize = True
        LabelGantiPw.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelGantiPw.Location = New Point(97, 159)
        LabelGantiPw.Name = "LabelGantiPw"
        LabelGantiPw.Size = New Size(151, 28)
        LabelGantiPw.TabIndex = 16
        LabelGantiPw.Text = "Ganti Password"
        ' 
        ' AkunSaya
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(382, 433)
        Controls.Add(Panel)
        Name = "AkunSaya"
        Text = "Akun Saya - EDOM By Tandain"
        Panel.ResumeLayout(False)
        Panel.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents ButtonSImpan As Button
    Friend WithEvents Panel As Panel
    Friend WithEvents TextBoxPwBaru As TextBox
    Friend WithEvents LabelPw As Label
    Friend WithEvents TextBoxKonfirPw As TextBox
    Friend WithEvents LabelKonfirmasiPw As Label
    Friend WithEvents LabelHeader As Label
    Friend WithEvents LabelTitle As Label
    Friend WithEvents LabelGantiPw As Label
End Class
