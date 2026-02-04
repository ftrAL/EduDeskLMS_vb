<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormLogin))
        PictureBox1 = New PictureBox()
        tbUser = New TextBox()
        tbPw = New TextBox()
        btnLogin = New Button()
        lblHello = New Label()
        lblWlcm = New Label()
        lblUsnUI = New Label()
        lblPwUI = New Label()
        btnRegist = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.White
        PictureBox1.Dock = DockStyle.Left
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(788, 810)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' tbUser
        ' 
        tbUser.Location = New Point(896, 357)
        tbUser.Name = "tbUser"
        tbUser.PlaceholderText = "Type your username"
        tbUser.Size = New Size(415, 43)
        tbUser.TabIndex = 1
        ' 
        ' tbPw
        ' 
        tbPw.Location = New Point(896, 465)
        tbPw.Name = "tbPw"
        tbPw.PlaceholderText = "Type your password"
        tbPw.Size = New Size(415, 43)
        tbPw.TabIndex = 2
        ' 
        ' btnLogin
        ' 
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.Font = New Font("Arial", 10.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.RoyalBlue
        btnLogin.Location = New Point(896, 580)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(415, 80)
        btnLogin.TabIndex = 3
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' lblHello
        ' 
        lblHello.AutoSize = True
        lblHello.Font = New Font("Arial", 22.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHello.ForeColor = Color.White
        lblHello.Location = New Point(881, 147)
        lblHello.Name = "lblHello"
        lblHello.Size = New Size(196, 71)
        lblHello.TabIndex = 4
        lblHello.Text = "Hello,"
        ' 
        ' lblWlcm
        ' 
        lblWlcm.AutoSize = True
        lblWlcm.Font = New Font("Arial", 19.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWlcm.ForeColor = Color.White
        lblWlcm.Location = New Point(881, 225)
        lblWlcm.Name = "lblWlcm"
        lblWlcm.Size = New Size(389, 60)
        lblWlcm.TabIndex = 5
        lblWlcm.Text = "Welcome back!"
        ' 
        ' lblUsnUI
        ' 
        lblUsnUI.AutoSize = True
        lblUsnUI.Font = New Font("Arial", 7.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUsnUI.ForeColor = Color.White
        lblUsnUI.Location = New Point(896, 318)
        lblUsnUI.Name = "lblUsnUI"
        lblUsnUI.Size = New Size(97, 22)
        lblUsnUI.TabIndex = 6
        lblUsnUI.Text = "Username"
        ' 
        ' lblPwUI
        ' 
        lblPwUI.AutoSize = True
        lblPwUI.Font = New Font("Arial", 7.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPwUI.ForeColor = Color.White
        lblPwUI.Location = New Point(896, 428)
        lblPwUI.Name = "lblPwUI"
        lblPwUI.Size = New Size(94, 22)
        lblPwUI.TabIndex = 7
        lblPwUI.Text = "Password"
        ' 
        ' btnRegist
        ' 
        btnRegist.FlatAppearance.BorderSize = 0
        btnRegist.FlatStyle = FlatStyle.Flat
        btnRegist.Font = New Font("Arial", 7.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRegist.ForeColor = Color.White
        btnRegist.Location = New Point(902, 712)
        btnRegist.Name = "btnRegist"
        btnRegist.Size = New Size(403, 55)
        btnRegist.TabIndex = 8
        btnRegist.Text = "Don""t have an account? Register Here."
        btnRegist.UseVisualStyleBackColor = True
        ' 
        ' FormLogin
        ' 
        AutoScaleDimensions = New SizeF(15F, 37F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RoyalBlue
        BackgroundImageLayout = ImageLayout.Center
        ClientSize = New Size(1411, 810)
        Controls.Add(btnRegist)
        Controls.Add(lblPwUI)
        Controls.Add(lblUsnUI)
        Controls.Add(lblWlcm)
        Controls.Add(lblHello)
        Controls.Add(btnLogin)
        Controls.Add(tbPw)
        Controls.Add(tbUser)
        Controls.Add(PictureBox1)
        DoubleBuffered = True
        Font = New Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormLogin"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents tbUser As TextBox
    Friend WithEvents tbPw As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblHello As Label
    Friend WithEvents lblWlcm As Label
    Friend WithEvents lblUsnUI As Label
    Friend WithEvents lblPwUI As Label
    Friend WithEvents btnRegist As Button

End Class
