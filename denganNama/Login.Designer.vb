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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Label1 = New Label()
        LabelEmail = New Label()
        txtUsername = New TextBox()
        LabelPw = New Label()
        txtPassword = New TextBox()
        LinkLupaPassword = New LinkLabel()
        btnMasuk = New Button()
        LabelSubtitle = New Label()
        LabelTitle = New Label()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(320, 68)
        Label1.Name = "Label1"
        Label1.Size = New Size(269, 38)
        Label1.TabIndex = 0
        Label1.Text = "Silahkan login disini"
        ' 
        ' LabelEmail
        ' 
        LabelEmail.AutoSize = True
        LabelEmail.Location = New Point(332, 158)
        LabelEmail.Name = "LabelEmail"
        LabelEmail.Size = New Size(150, 20)
        LabelEmail.TabIndex = 1
        LabelEmail.Text = "NIM / NIP Pengguna: "
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(332, 191)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(282, 27)
        txtUsername.TabIndex = 2
        ' 
        ' LabelPw
        ' 
        LabelPw.AutoSize = True
        LabelPw.Location = New Point(332, 241)
        LabelPw.Name = "LabelPw"
        LabelPw.Size = New Size(73, 20)
        LabelPw.TabIndex = 3
        LabelPw.Text = "Password:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(332, 276)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(282, 27)
        txtPassword.TabIndex = 4
        ' 
        ' LinkLupaPassword
        ' 
        LinkLupaPassword.AutoSize = True
        LinkLupaPassword.Location = New Point(332, 318)
        LinkLupaPassword.Name = "LinkLupaPassword"
        LinkLupaPassword.Size = New Size(162, 20)
        LinkLupaPassword.TabIndex = 5
        LinkLupaPassword.TabStop = True
        LinkLupaPassword.Text = "Lupa Kata Sandi Anda?"
        ' 
        ' btnMasuk
        ' 
        btnMasuk.BackColor = SystemColors.HighlightText
        btnMasuk.Location = New Point(332, 388)
        btnMasuk.Name = "btnMasuk"
        btnMasuk.Size = New Size(282, 29)
        btnMasuk.TabIndex = 6
        btnMasuk.Text = "Masuk"
        btnMasuk.UseVisualStyleBackColor = False
        ' 
        ' LabelSubtitle
        ' 
        LabelSubtitle.AutoSize = True
        LabelSubtitle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelSubtitle.Location = New Point(25, 49)
        LabelSubtitle.Name = "LabelSubtitle"
        LabelSubtitle.Size = New Size(455, 20)
        LabelSubtitle.TabIndex = 17
        LabelSubtitle.Text = "Pengukuran Kinerja Dosen Berbasis Logika Samar dan Multi-Kriteria"
        ' 
        ' LabelTitle
        ' 
        LabelTitle.AutoSize = True
        LabelTitle.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTitle.Location = New Point(21, 18)
        LabelTitle.Name = "LabelTitle"
        LabelTitle.Size = New Size(593, 31)
        LabelTitle.TabIndex = 16
        LabelTitle.Text = "SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.Highlight
        PictureBox1.BorderStyle = BorderStyle.Fixed3D
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(25, 86)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(290, 331)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 18
        PictureBox1.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(12, 18)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(627, 419)
        Panel1.TabIndex = 19
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(651, 449)
        Controls.Add(PictureBox1)
        Controls.Add(LabelSubtitle)
        Controls.Add(LabelTitle)
        Controls.Add(btnMasuk)
        Controls.Add(LinkLupaPassword)
        Controls.Add(txtPassword)
        Controls.Add(LabelPw)
        Controls.Add(txtUsername)
        Controls.Add(LabelEmail)
        Controls.Add(Panel1)
        Name = "Login"
        Text = "Login - EDOM By Tandain"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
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
    Friend WithEvents LabelSubtitle As Label
    Friend WithEvents LabelTitle As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel

End Class
