Public Class frm_updatecustomer_a202233
    Dim current_customerid As String
    Private Sub frm_updatecustomer_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        get_current_customerid()
    End Sub
    Private Sub refresh_grid()
        Dim mysql As String = "SELECT * FROM TBL_CUSTOMER_A202233 ORDER BY FLD_CUSTOMER_ID ASC"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_customer.DataSource = mydatatable
    End Sub
    Private Sub clear_fields()
        txt_customerid.Text = ""
        txt_customername.Text = ""
    End Sub
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_customer_a202233.Show()
        Me.Hide()
    End Sub
    Private Sub get_current_customerid()
        Dim current_row As Integer = grd_customer.CurrentRow.Index
        current_customerid = grd_customer(0, current_row).Value
        txt_customerid.Text = current_customerid
        txt_customername.Text = grd_customer(1, current_row).Value
    End Sub

    Private Sub grd_customer_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_customer.CellContentClick
        get_current_customerid()
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        run_sql_command("UPDATE TBL_CUSTOMER_A202233 SET FLD_CUSTOMER_NAME='" & txt_customername.Text & "' WHERE FLD_CUSTOMER_ID='" & current_customerid & "'")
        Beep()
        MsgBox("You have successfully updated the course """ & current_customerid & """.")
        refresh_grid()
        clear_fields()
        get_current_customerid()
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        Dim delete_confirmation = MsgBox("Are you sure you would like to delete the course """ & current_customerid & """?", MsgBoxStyle.YesNo)
        If delete_confirmation = MsgBoxResult.Yes Then
            run_sql_command("DELETE FROM TBL_CUSTOMER_A202233 WHERE FLD_CUSTOMER_ID='" & current_customerid & "'")
            Beep()
            MsgBox("The course """ & current_customerid & """ has been successfully deleted.")
            refresh_grid()
            clear_fields()
            get_current_customerid()
        End If
    End Sub

    Private Sub lbl_customerid_Click(sender As Object, e As EventArgs) Handles lbl_customerid.Click

    End Sub

    Private Sub txt_customerid_TextChanged(sender As Object, e As EventArgs) Handles txt_customerid.TextChanged

    End Sub

    Private Sub lbl_customername_Click(sender As Object, e As EventArgs) Handles lbl_customername.Click

    End Sub

    Private Sub txt_customername_TextChanged(sender As Object, e As EventArgs) Handles txt_customername.TextChanged

    End Sub
End Class