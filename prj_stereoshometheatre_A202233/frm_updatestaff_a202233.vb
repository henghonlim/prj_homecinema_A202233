Public Class frm_updatestaff_a202233
    Dim current_staffid As String
    Private Sub frm_updatestaff_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        get_current_staffid()
    End Sub
    Private Sub refresh_grid()
        Dim mysql As String = "SELECT * FROM TBL_STAFF_A202233 ORDER BY FLD_STAFF_ID ASC"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_staff.DataSource = mydatatable
    End Sub
    Private Sub clear_fields()
        txt_staffid.Text = ""
        txt_staffname.Text = ""
        txt_phoneno.Text = ""
        txt_email.Text = ""
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_staff_a202233.Show()
        Me.Hide()
    End Sub
    Private Sub get_current_staffid()
        Dim current_row As Integer = grd_staff.CurrentRow.Index
        current_staffid = grd_staff(0, current_row).Value
        txt_staffname.Text = current_staffid
        txt_staffname.Text = grd_staff(1, current_row).Value
        txt_phoneno.Text = grd_staff(2, current_row).Value
        txt_email.Text = grd_staff(3, current_row).Value
    End Sub

    Private Sub grd_staff_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_staff.CellContentClick
        get_current_staffid()
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        run_sql_command("UPDATE TBL_STAFF_A202233 SET FLD_STAFF_NAME='" & txt_staffname.Text & "' WHERE FLD_STAFF_ID='" & current_staffid & "'")
        run_sql_command("UPDATE TBL_STAFF_A202233 SET FLD_STAFF_PHONE_NUMBER='" & txt_phoneno.Text & "' WHERE FLD_STAFF_ID='" & current_staffid & "'")
        run_sql_command("UPDATE TBL_STAFF_A202233 SET FLD_STAFF_EMAIL='" & txt_email.Text & "' WHERE FLD_STAFF_ID='" & current_staffid & "'")
        Beep()
        MsgBox("You have successfully updated the course """ & current_staffid & """.")
        refresh_grid()
        clear_fields()
        get_current_staffid()
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        Dim delete_confirmation = MsgBox("Are you sure you would like to delete the course """ & current_staffid & """?", MsgBoxStyle.YesNo)
        If delete_confirmation = MsgBoxResult.Yes Then
            Try
                run_sql_command("DELETE FROM TBL_STAFF_A202233 WHERE FLD_STAFF_ID='" & current_staffid & "'")
                Beep()
                MsgBox("The course """ & current_staffid & """ has been successfully deleted.")
                refresh_grid()
                clear_fields()
                get_current_staffid()
            Catch ex As Exception
                Beep()
                MsgBox("There is a mistake in the data you entered, as shown below:" & vbCrLf & vbCrLf & ex.Message)
            End Try
        End If
    End Sub
End Class