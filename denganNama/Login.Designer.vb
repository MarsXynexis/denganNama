<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        LabelEmail = New Label()
        txtUsername = New TextBox()
        LabelPw = New Label()
        txtPassword = New TextBox()
        LinkLupaPassword = New LinkLabel()
        btnMasuk = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(95, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(282, 38)
        Label1.TabIndex = 0
        Label1.Text = "Silahkan login disini"
        ' 
        ' LabelEmail
        ' 
        LabelEmail.AutoSize = True
        LabelEmail.Location = New Point(95, 103)
        LabelEmail.Name = "LabelEmail"
        LabelEmail.Size = New Size(118, 20)
        LabelEmail.TabIndex = 1
        LabelEmail.Text = "Email Pengguna:"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(95, 136)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(282, 27)
        txtUsername.TabIndex = 2
        ' 
        ' LabelPw
        ' 
        LabelPw.AutoSize = True
        LabelPw.Location = New Point(95, 186)
        LabelPw.Name = "LabelPw"
        LabelPw.Size = New Size(73, 20)
        LabelPw.TabIndex = 3
        LabelPw.Text = "Password:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(95, 221)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(282, 27)
        txtPassword.TabIndex = 4
        ' 
        ' LinkLupaPassword
        ' 
        LinkLupaPassword.AutoSize = True
        LinkLupaPassword.Location = New Point(95, 267)
        LinkLupaPassword.Name = "LinkLupaPassword"
        LinkLupaPassword.Size = New Size(162, 20)
        LinkLupaPassword.TabIndex = 5
        LinkLupaPassword.TabStop = True
        LinkLupaPassword.Text = "Lupa Kata Sandi Anda?"
        ' 
        ' btnMasuk
        ' 
        btnMasuk.BackColor = SystemColors.HighlightText
        btnMasuk.Location = New Point(95, 313)
        btnMasuk.Name = "btnMasuk"
        btnMasuk.Size = New Size(282, 29)
        btnMasuk.TabIndex = 6
        btnMasuk.Text = "Masuk"
        btnMasuk.UseVisualStyleBackColor = False
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(498, 408)
        Controls.Add(btnMasuk)
        Controls.Add(LinkLupaPassword)
        Controls.Add(txtPassword)
        Controls.Add(LabelPw)
        Controls.Add(txtUsername)
        Controls.Add(LabelEmail)
        Controls.Add(Label1)
        Name = "Login"
        Text = "Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents LabelEmail As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents LabelPw As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents LinkLupaPassword As LinkLabel
    Friend WithEvents btnMasuk As Button

End Class
