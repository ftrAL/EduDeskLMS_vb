Public Class FormMain

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        pnlStats.Height = btnHome.Height
        pnlStats.Top = btnHome.Top
        UserControlMenu1.BringToFront()
    End Sub

    Private Sub btnTimeline_Click(sender As Object, e As EventArgs) Handles btnTimeline.Click
        pnlStats.Height = btnTimeline.Height
        pnlStats.Top = btnTimeline.Top
        UcTimeline1.BringToFront()
    End Sub

    Private Sub btnAnnouncement_Click(sender As Object, e As EventArgs) Handles btnAnnouncement.Click
        pnlStats.Height = btnAnnouncement.Height
        pnlStats.Top = btnAnnouncement.Top
        UcAnnounce1.BringToFront()
    End Sub

    Private Sub btnClass_Click(sender As Object, e As EventArgs) Handles btnClass.Click
        pnlStats.Height = btnClass.Height
        pnlStats.Top = btnClass.Top
        UcClass1.BringToFront()
    End Sub

    Private Sub btnMark_Click(sender As Object, e As EventArgs) Handles btnMark.Click
        pnlStats.Height = btnMark.Height
        pnlStats.Top = btnMark.Top
        UcMark1.BringToFront()
    End Sub

    Private Sub btnVlueRecp_Click(sender As Object, e As EventArgs) Handles btnVlueRecp.Click
        pnlStats.Height = btnVlueRecp.Height
        pnlStats.Top = btnVlueRecp.Top
        UcVlueRcp1.BringToFront()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim frm As New FormLogin
        frm.Show()
        Me.Close()
    End Sub
End Class