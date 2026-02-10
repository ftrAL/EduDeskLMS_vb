<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMain))
        Panel1 = New Panel()
        btnLogout = New Button()
        pnlStats = New Panel()
        lblMhsswa = New Label()
        lblName = New Label()
        pctureBoxProfile = New PictureBox()
        btnVlueRecp = New Button()
        btnMark = New Button()
        btnClass = New Button()
        btnAnnouncement = New Button()
        btnTimeline = New Button()
        btnHome = New Button()
        Panel2 = New Panel()
        UcVlueRcp1 = New UCVlueRcp()
        UcMark1 = New UCMark()
        UcClass1 = New UCClass()
        UcAnnounce1 = New UCAnnounce()
        UcTimeline1 = New UCTimeline()
        UserControlMenu1 = New UserControlMenu()
        Panel1.SuspendLayout()
        CType(pctureBoxProfile, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.RoyalBlue
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(pnlStats)
        Panel1.Controls.Add(lblMhsswa)
        Panel1.Controls.Add(lblName)
        Panel1.Controls.Add(pctureBoxProfile)
        Panel1.Controls.Add(btnVlueRecp)
        Panel1.Controls.Add(btnMark)
        Panel1.Controls.Add(btnClass)
        Panel1.Controls.Add(btnAnnouncement)
        Panel1.Controls.Add(btnTimeline)
        Panel1.Controls.Add(btnHome)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(315, 900) ' Tinggi naik ke 900
        Panel1.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.System
        btnLogout.ForeColor = Color.Red
        btnLogout.Location = New Point(150, 810) ' Posisi disesuaikan tinggi baru
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(150, 69)
        btnLogout.TabIndex = 8
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' pnlStats
        ' 
        pnlStats.BackColor = Color.White
        pnlStats.Location = New Point(12, 180)
        pnlStats.Name = "pnlStats"
        pnlStats.Size = New Size(5, 30)
        pnlStats.TabIndex = 3
        ' 
        ' lblMhsswa
        ' 
        lblMhsswa.AutoSize = True
        lblMhsswa.Font = New Font("Segoe UI Semilight", 7.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMhsswa.ForeColor = Color.White
        lblMhsswa.Location = New Point(98, 64)
        lblMhsswa.Name = "lblMhsswa"
        lblMhsswa.Size = New Size(130, 30)
        lblMhsswa.TabIndex = 9
        lblMhsswa.Text = "MAHASISWA"
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.ForeColor = Color.White
        lblName.Location = New Point(96, 38)
        lblName.Name = "lblName"
        lblName.Size = New Size(99, 37)
        lblName.TabIndex = 8
        lblName.Text = "FATHIR"
        ' 
        ' pctureBoxProfile
        ' 
        pctureBoxProfile.BackColor = Color.Transparent
        pctureBoxProfile.BackgroundImageLayout = ImageLayout.Center
        pctureBoxProfile.Image = CType(resources.GetObject("pctureBoxProfile.Image"), Image)
        pctureBoxProfile.Location = New Point(12, 12)
        pctureBoxProfile.Name = "pctureBoxProfile"
        pctureBoxProfile.Size = New Size(100, 100)
        pctureBoxProfile.SizeMode = PictureBoxSizeMode.Zoom
        pctureBoxProfile.TabIndex = 2
        pctureBoxProfile.TabStop = False
        ' 
        ' btnVlueRecp
        ' 
        btnVlueRecp.FlatAppearance.BorderSize = 0
        btnVlueRecp.FlatStyle = FlatStyle.Flat
        btnVlueRecp.ForeColor = Color.White
        btnVlueRecp.ImageAlign = ContentAlignment.MiddleLeft
        btnVlueRecp.Location = New Point(12, 478)
        btnVlueRecp.Name = "btnVlueRecp"
        btnVlueRecp.Size = New Size(288, 46)
        btnVlueRecp.TabIndex = 7
        btnVlueRecp.Text = "Value Recap"
        btnVlueRecp.TextAlign = ContentAlignment.MiddleLeft
        btnVlueRecp.TextImageRelation = TextImageRelation.ImageBeforeText
        btnVlueRecp.UseVisualStyleBackColor = True
        ' 
        ' btnMark
        ' 
        btnMark.FlatAppearance.BorderSize = 0
        btnMark.FlatStyle = FlatStyle.Flat
        btnMark.ForeColor = Color.White
        btnMark.ImageAlign = ContentAlignment.MiddleLeft
        btnMark.Location = New Point(12, 421)
        btnMark.Name = "btnMark"
        btnMark.Size = New Size(288, 46)
        btnMark.TabIndex = 6
        btnMark.Text = "Mark"
        btnMark.TextAlign = ContentAlignment.MiddleLeft
        btnMark.TextImageRelation = TextImageRelation.ImageBeforeText
        btnMark.UseVisualStyleBackColor = True
        ' 
        ' btnClass
        ' 
        btnClass.FlatAppearance.BorderSize = 0
        btnClass.FlatStyle = FlatStyle.Flat
        btnClass.ForeColor = Color.White
        btnClass.ImageAlign = ContentAlignment.MiddleLeft
        btnClass.Location = New Point(12, 357)
        btnClass.Name = "btnClass"
        btnClass.Size = New Size(288, 46)
        btnClass.TabIndex = 5
        btnClass.Text = "Class"
        btnClass.TextAlign = ContentAlignment.MiddleLeft
        btnClass.TextImageRelation = TextImageRelation.ImageBeforeText
        btnClass.UseVisualStyleBackColor = True
        ' 
        ' btnAnnouncement
        ' 
        btnAnnouncement.FlatAppearance.BorderSize = 0
        btnAnnouncement.FlatStyle = FlatStyle.Flat
        btnAnnouncement.ForeColor = Color.White
        btnAnnouncement.ImageAlign = ContentAlignment.MiddleLeft
        btnAnnouncement.Location = New Point(12, 294)
        btnAnnouncement.Name = "btnAnnouncement"
        btnAnnouncement.Size = New Size(288, 46)
        btnAnnouncement.TabIndex = 4
        btnAnnouncement.Text = "Announcement"
        btnAnnouncement.TextAlign = ContentAlignment.MiddleLeft
        btnAnnouncement.TextImageRelation = TextImageRelation.ImageBeforeText
        btnAnnouncement.UseVisualStyleBackColor = True
        ' 
        ' btnTimeline
        ' 
        btnTimeline.FlatAppearance.BorderSize = 0
        btnTimeline.FlatStyle = FlatStyle.Flat
        btnTimeline.ForeColor = Color.White
        btnTimeline.ImageAlign = ContentAlignment.MiddleLeft
        btnTimeline.Location = New Point(12, 235)
        btnTimeline.Name = "btnTimeline"
        btnTimeline.Size = New Size(288, 46)
        btnTimeline.TabIndex = 3
        btnTimeline.Text = "Timeline"
        btnTimeline.TextAlign = ContentAlignment.MiddleLeft
        btnTimeline.TextImageRelation = TextImageRelation.ImageBeforeText
        btnTimeline.UseVisualStyleBackColor = True
        ' 
        ' btnHome
        ' 
        btnHome.FlatAppearance.BorderSize = 0
        btnHome.FlatStyle = FlatStyle.Flat
        btnHome.ForeColor = Color.White
        btnHome.ImageAlign = ContentAlignment.MiddleLeft
        btnHome.Location = New Point(12, 170)
        btnHome.Name = "btnHome"
        btnHome.Size = New Size(288, 46)
        btnHome.TabIndex = 2
        btnHome.Text = "Home"
        btnHome.TextAlign = ContentAlignment.MiddleLeft
        btnHome.TextImageRelation = TextImageRelation.ImageBeforeText
        btnHome.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(315, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1285, 66) ' Lebar disesuaikan
        Panel2.TabIndex = 1
        ' 
        ' UcVlueRcp1
        ' 
        UcVlueRcp1.Dock = DockStyle.Fill
        UcVlueRcp1.Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UcVlueRcp1.Location = New Point(0, 0)
        UcVlueRcp1.Margin = New Padding(9, 7, 9, 7)
        UcVlueRcp1.Name = "UcVlueRcp1"
        UcVlueRcp1.Size = New Size(1600, 900)
        UcVlueRcp1.TabIndex = 2
        ' 
        ' UcMark1
        ' 
        UcMark1.Dock = DockStyle.Fill
        UcMark1.Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UcMark1.Location = New Point(0, 0)
        UcMark1.Margin = New Padding(9, 7, 9, 7)
        UcMark1.Name = "UcMark1"
        UcMark1.Size = New Size(1600, 900)
        UcMark1.TabIndex = 3
        ' 
        ' UcClass1
        ' 
        UcClass1.Dock = DockStyle.Fill
        UcClass1.Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UcClass1.Location = New Point(0, 0)
        UcClass1.Margin = New Padding(9, 7, 9, 7)
        UcClass1.Name = "UcClass1"
        UcClass1.Size = New Size(1600, 900)
        UcClass1.TabIndex = 4
        ' 
        ' UcAnnounce1
        ' 
        UcAnnounce1.Dock = DockStyle.Fill
        UcAnnounce1.Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UcAnnounce1.Location = New Point(0, 0)
        UcAnnounce1.Margin = New Padding(9, 7, 9, 7)
        UcAnnounce1.Name = "UcAnnounce1"
        UcAnnounce1.Size = New Size(1600, 900)
        UcAnnounce1.TabIndex = 5
        ' 
        ' UcTimeline1
        ' 
        UcTimeline1.Dock = DockStyle.Fill
        UcTimeline1.Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UcTimeline1.Location = New Point(0, 0)
        UcTimeline1.Margin = New Padding(9, 7, 9, 7)
        UcTimeline1.Name = "UcTimeline1"
        UcTimeline1.Size = New Size(1600, 900)
        UcTimeline1.TabIndex = 6
        ' 
        ' UserControlMenu1
        ' 
        'UserControlMenu1.Dock = DockStyle.Fill
        'UserControlMenu1.Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        'UserControlMenu1.Location = New Point(0, 0)
        'UserControlMenu1.Margin = New Padding(9, 7, 9, 7)
        'UserControlMenu1.Name = "UserControlMenu1"
        'UserControlMenu1.Size = New Size(1600, 900)
        'UserControlMenu1.TabIndex = 7

        Me.UserControlMenu1.Dock = System.Windows.Forms.DockStyle.None
        Me.UserControlMenu1.Location = New System.Drawing.Point(315, 66)
        Me.UserControlMenu1.Name = "UserControlMenu1"
        Me.UserControlMenu1.Size = New System.Drawing.Size(1000, 834)
        Me.UserControlMenu1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)

        Me.UserControlMenu1.TabIndex = 7

        ''Di dalam InitializeComponent FormMain
        'Me.UserControlMenu1.Location = New System.Drawing.Point(315, 66) ' 315 adalah lebar sidebar biru kamu
        'Me.UserControlMenu1.Name = "UserControlMenu1"
        'Me.UserControlMenu1.Size = New System.Drawing.Size(1285, 834) ' Sisa layar
        'Me.UserControlMenu1.TabIndex = 7
        ''Me.UserControlMenu1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
        ''    Or System.Windows.Forms.AnchorStyles.Left) _
        ''    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '' JANGAN PAKAI DockStyle.Fill, biarkan kosong atau pakai None/Anchor
        'Me.UserControlMenu1.Dock = System.Windows.Forms.DockStyle.None
        ' 
        ' FormMain
        ' 
        AutoScaleDimensions = New SizeF(15.0F, 37.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1600, 900) ' REVISI UKURAN DI SINI
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(UserControlMenu1)
        Controls.Add(UcTimeline1)
        Controls.Add(UcAnnounce1)
        Controls.Add(UcClass1)
        Controls.Add(UcMark1)
        Controls.Add(UcVlueRcp1)
        DoubleBuffered = True
        Font = New Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Name = "FormMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormMain"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(pctureBoxProfile, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnHome As Button
    Friend WithEvents btnTimeline As Button
    Friend WithEvents btnAnnouncement As Button
    Friend WithEvents btnClass As Button
    Friend WithEvents btnMark As Button
    Friend WithEvents btnVlueRecp As Button
    Friend WithEvents pctureBoxProfile As PictureBox
    Friend WithEvents lblMhsswa As Label
    Friend WithEvents lblName As Label
    Friend WithEvents pnlStats As Panel
    Friend WithEvents UcVlueRcp1 As UCVlueRcp
    Friend WithEvents UcMark1 As UCMark
    Friend WithEvents UcClass1 As UCClass
    Friend WithEvents UcAnnounce1 As UCAnnounce
    Friend WithEvents UcTimeline1 As UCTimeline
    Friend WithEvents UserControlMenu1 As UserControlMenu
    Friend WithEvents btnLogout As Button
End Class