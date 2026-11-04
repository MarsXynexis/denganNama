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
        LabelEmail = New Label()
        ButtonSImpan = New Button()
        Panel1 = New Panel()
        TextBoxKonfirPw = New TextBox()
        LabelKonfirmasiPw = New Label()
        TextBoxPwBaru = New TextBox()
        LabelPw = New Label()
        TextBoxEmail = New TextBox()
        LabelHeader = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' LabelEmail
        ' 
        LabelEmail.AutoSize = True
        LabelEmail.Location = New Point(16, 131)
        LabelEmail.Name = "LabelEmail"
        LabelEmail.Size = New Size(49, 20)
        LabelEmail.TabIndex = 5
        LabelEmail.Text = "Email:"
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
        ' Panel1
        ' 
        Panel1.Controls.Add(LabelHeader)
        Panel1.Controls.Add(LabelEmail)
        Panel1.Controls.Add(TextBoxKonfirPw)
        Panel1.Controls.Add(LabelKonfirmasiPw)
        Panel1.Controls.Add(TextBoxPwBaru)
        Panel1.Controls.Add(LabelPw)
        Panel1.Controls.Add(TextBoxEmail)
        Panel1.Controls.Add(ButtonSImpan)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(358, 409)
        Panel1.TabIndex = 7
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
        ' TextBoxEmail
        ' 
        TextBoxEmail.Location = New Point(16, 163)
        TextBoxEmail.Name = "TextBoxEmail"
        TextBoxEmail.Size = New Size(330, 27)
        TextBoxEmail.TabIndex = 8
        ' 
        ' LabelHeader
        ' 
        LabelHeader.AutoSize = True
        LabelHeader.Location = New Point(16, 68)
        LabelHeader.Name = "LabelHeader"
        LabelHeader.Size = New Size(204, 40)
        LabelHeader.TabIndex = 13
        LabelHeader.Text = "Nama: M. Abdul Raziq Siddiq" & vbCrLf & "Kelas: TI - 3C"
        ' 
        ' AkunSaya
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(382, 433)
        Controls.Add(Panel1)
        Name = "AkunSaya"
        Text = "Akun Saya"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents LabelEmail As Label
    Friend WithEvents ButtonSImpan As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TextBoxPwBaru As TextBox
    Friend WithEvents LabelPw As Label
    Friend WithEvents TextBoxEmail As TextBox
    Friend WithEvents TextBoxKonfirPw As TextBox
    Friend WithEvents LabelKonfirmasiPw As Label
    Friend WithEvents LabelHeader As Label
End Class
