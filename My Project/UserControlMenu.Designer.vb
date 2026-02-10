<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UserControlMenu
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.flpCatalog = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblClock = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        ' Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64)
        Me.Label1.Location = New System.Drawing.Point(20, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(294, 41)
        Me.Label1.Text = "Katalog Mata Kuliah"
        '
        ' lblClock
        '
        Me.lblClock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblClock.Font = New System.Drawing.Font("Consolas", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblClock.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215)
        Me.lblClock.Location = New System.Drawing.Point(350, 15)
        Me.lblClock.Name = "lblClock"
        Me.lblClock.Size = New System.Drawing.Size(250, 45)
        Me.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        ' lblDate
        '
        Me.lblDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDate.ForeColor = System.Drawing.Color.Gray
        Me.lblDate.Location = New System.Drawing.Point(300, 60)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(300, 25)
        Me.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        ' flpCatalog
        '
        ' Lebar 480px ini kunci biar cuma muat 2 card kecil berdampingan
        Me.flpCatalog.AutoScroll = True
        Me.flpCatalog.BackColor = System.Drawing.Color.Transparent
        Me.flpCatalog.Location = New System.Drawing.Point(20, 100)
        Me.flpCatalog.Name = "flpCatalog"
        Me.flpCatalog.Size = New System.Drawing.Size(480, 730)
        Me.flpCatalog.TabIndex = 1
        '
        ' UserControlMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(245, 246, 250)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.lblClock)
        Me.Controls.Add(Me.flpCatalog)
        Me.Controls.Add(Me.Label1)
        Me.Name = "UserControlMenu"
        Me.Size = New System.Drawing.Size(650, 850)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents flpCatalog As FlowLayoutPanel
    Friend WithEvents lblClock As Label
    Friend WithEvents lblDate As Label
End Class