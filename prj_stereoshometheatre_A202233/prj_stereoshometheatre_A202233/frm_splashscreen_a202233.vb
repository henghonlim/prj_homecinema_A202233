Public Class frm_splashscreen_a202233
    Private Sub frm_splashscreen_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MsgBox("Welcome!")
    End Sub
    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        Dim mysql As String = "SELECT COUNT(*) AS NUM_MATCHES FROM TBL_USER_A202233 WHERE FLD_USERNAME='" & txt_username.Text & "' and FLD_PASSWORD='" & txt_password.Text & "'"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        Dim num_matches As String = mydatatable.Rows(0).Item("NUM_MATCHES")
        If num_matches = 1 Then
            frm_mainmenu_a202233.Show()
            Me.Hide()
        Else
            txt_username.Text = ""
            txt_password.Text = ""
            MsgBox("Incorrect Username or Password")
        End If
    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        End
    End Sub

End Class
