<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserControlMenu
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(543, 407)
        Label1.Name = "Label1"
        Label1.Size = New Size(322, 78)
        Label1.TabIndex = 0
        Label1.Text = "INI HOME"
        ' 
        ' UserControlMenu
        ' 
        AutoScaleDimensions = New SizeF(37F, 78F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Label1)
        Font = New Font("Segoe UI Black", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(9, 7, 9, 7)
        Name = "UserControlMenu"
        Size = New Size(1437, 881)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label

End Class
