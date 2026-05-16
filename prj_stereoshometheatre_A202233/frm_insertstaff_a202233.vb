Public Class frm_insertstaff_a202233
    Private Sub frm_insertstaff_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grd_staff.DataSource = run_sql_query("SELECT * FROM TBL_STAFF_A202233 ORDER BY FLD_STAFF_ID ASC")
        txt_staffid.Text = generate_staffid()
    End Sub
    Private Function generate_staffid() As String
        Dim laststaffid As String = run_sql_query("SELECT MAX(FLD_STAFF_ID) AS LASTSTAFFID FROM TBL_STAFF_A202233").Rows(0).Item("LASTSTAFFID")
        MsgBox(laststaffid)
        Dim numericPart As Integer = Integer.Parse(Mid(laststaffid, 5)) ' Extracting numeric part and ensuring it is an integer
        numericPart += 1
        Dim newstaffid As String = "STAF" & numericPart.ToString("D3") ' Ensure 3 digits with leading zeros if necessary
        Return newstaffid
    End Function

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
        frm_customer_a202233.Show()
        Me.Hide()
    End Sub

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        Dim mysql As String = "INSERT INTO TBL_STAFF_A202233 VALUES ('" & txt_staffid.Text & "', '" & txt_staffname.Text & "', '" & txt_phoneno.Text & "', '" & txt_email.Text & "')"
        Dim mywriter As New OleDb.OleDbCommand(mysql, myconnection2)
        Try
            mywriter.Connection.Open()
            mywriter.ExecuteNonQuery()
            mywriter.Connection.Close()
            refresh_grid()
            clear_fields()
        Catch ex As Exception
            Beep()
            MsgBox(“There is a mistake in the data you entered, as shown below” & vbCrLf & vbCrLf & ex.Message)
            mywriter.Connection.Close()
        End Try
    End Sub

End Class