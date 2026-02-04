<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRegister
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormRegister))
        btnConfirm = New Button()
        tbConfirPw = New TextBox()
        tbRgstUser = New TextBox()
        Panel1 = New Panel()
        btnBackLgn = New Button()
        lblLtssign = New Label()
        lblCnfrmPwUI = New Label()
        lblPwUI = New Label()
        lblUsnUI = New Label()
        tbRgstPw = New TextBox()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        btnConfirm.FlatAppearance.BorderSize = 0
        btnConfirm.Font = New Font("Arial", 10.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnConfirm.ForeColor = Color.RoyalBlue
        btnConfirm.Location = New Point(222, 594)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(415, 77)
        btnConfirm.TabIndex = 6
        btnConfirm.Text = "Confirm"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' tbConfirPw
        ' 
        tbConfirPw.BorderStyle = BorderStyle.FixedSingle
        tbConfirPw.Location = New Point(222, 469)
        tbConfirPw.Name = "tbConfirPw"
        tbConfirPw.PlaceholderText = "Confirm your password"
        tbConfirPw.Size = New Size(415, 43)
        tbConfirPw.TabIndex = 5
        ' 
        ' tbRgstUser
        ' 
        tbRgstUser.Location = New Point(222, 222)
        tbRgstUser.Name = "tbRgstUser"
        tbRgstUser.PlaceholderText = "Username"
        tbRgstUser.Size = New Size(415, 43)
        tbRgstUser.TabIndex = 4
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Panel1.BackColor = Color.Transparent
        Panel1.Controls.Add(btnBackLgn)
        Panel1.Controls.Add(lblLtssign)
        Panel1.Controls.Add(lblCnfrmPwUI)
        Panel1.Controls.Add(lblPwUI)
        Panel1.Controls.Add(lblUsnUI)
        Panel1.Controls.Add(tbConfirPw)
        Panel1.Controls.Add(btnConfirm)
        Panel1.Controls.Add(tbRgstUser)
        Panel1.Controls.Add(tbRgstPw)
        Panel1.Location = New Point(271, 40)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(861, 743)
        Panel1.TabIndex = 7
        ' 
        ' btnBackLgn
        ' 
        btnBackLgn.BackColor = Color.Transparent
        btnBackLgn.BackgroundImageLayout = ImageLayout.Center
        btnBackLgn.FlatAppearance.BorderSize = 0
        btnBackLgn.FlatStyle = FlatStyle.Flat
        btnBackLgn.ForeColor = Color.Transparent
        btnBackLgn.Image = CType(resources.GetObject("btnBackLgn.Image"), Image)
        btnBackLgn.Location = New Point(3, 22)
        btnBackLgn.Name = "btnBackLgn"
        btnBackLgn.Size = New Size(112, 90)
        btnBackLgn.TabIndex = 8
        btnBackLgn.Text = "."
        btnBackLgn.UseVisualStyleBackColor = False
        ' 
        ' lblLtssign
        ' 
        lblLtssign.AutoSize = True
        lblLtssign.Font = New Font("Arial", 22.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLtssign.ForeColor = Color.White
        lblLtssign.Location = New Point(219, 41)
        lblLtssign.Name = "lblLtssign"
        lblLtssign.Size = New Size(421, 71)
        lblLtssign.TabIndex = 10
        lblLtssign.Text = "Let's sign up!"
        ' 
        ' lblCnfrmPwUI
        ' 
        lblCnfrmPwUI.AutoSize = True
        lblCnfrmPwUI.Font = New Font("Arial", 7.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCnfrmPwUI.ForeColor = Color.White
        lblCnfrmPwUI.Location = New Point(224, 424)
        lblCnfrmPwUI.Name = "lblCnfrmPwUI"
        lblCnfrmPwUI.Size = New Size(164, 22)
        lblCnfrmPwUI.TabIndex = 9
        lblCnfrmPwUI.Text = "Confirm password"
        ' 
        ' lblPwUI
        ' 
        lblPwUI.AutoSize = True
        lblPwUI.Font = New Font("Arial", 7.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPwUI.ForeColor = Color.White
        lblPwUI.Location = New Point(222, 300)
        lblPwUI.Name = "lblPwUI"
        lblPwUI.Size = New Size(154, 22)
        lblPwUI.TabIndex = 8
        lblPwUI.Text = "Create password"
        ' 
        ' lblUsnUI
        ' 
        lblUsnUI.AutoSize = True
        lblUsnUI.Font = New Font("Arial", 7.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUsnUI.ForeColor = Color.White
        lblUsnUI.Location = New Point(222, 175)
        lblUsnUI.Name = "lblUsnUI"
        lblUsnUI.Size = New Size(156, 22)
        lblUsnUI.TabIndex = 7
        lblUsnUI.Text = "Create username"
        ' 
        ' tbRgstPw
        ' 
        tbRgstPw.BorderStyle = BorderStyle.FixedSingle
        tbRgstPw.Location = New Point(222, 341)
        tbRgstPw.Name = "tbRgstPw"
        tbRgstPw.PlaceholderText = "Password (8 - 20 Character)"
        tbRgstPw.Size = New Size(415, 43)
        tbRgstPw.TabIndex = 6
        ' 
        ' FormRegister
        ' 
        AutoScaleDimensions = New SizeF(15F, 37F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RoyalBlue
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(1411, 810)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Font = New Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Name = "FormRegister"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormRegister"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnConfirm As Button
    Friend WithEvents tbConfirPw As TextBox
    Friend WithEvents tbRgstUser As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents tbRgstPw As TextBox
    Friend WithEvents lblUsnUI As Label
    Friend WithEvents lblCnfrmPwUI As Label
    Friend WithEvents lblPwUI As Label
    Friend WithEvents lblLtssign As Label
    Friend WithEvents btnBackLgn As Button
End Class
