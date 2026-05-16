Public Class frm_insertcustomer_a202233
    Private Sub frm_insertcustomer_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grd_customer.DataSource = run_sql_query("SELECT * FROM TBL_CUSTOMER_A202233 ORDER BY FLD_CUSTOMER_ID ASC")
        txt_customerid.Text = generate_customerid()
    End Sub
    Private Function generate_customerid() As String
        Dim lastcustomerid As String = run_sql_query("SELECT MAX(FLD_CUSTOMER_ID) AS LASTCUSTOMERID FROM TBL_CUSTOMER_A202233").Rows(0).Item("LASTCUSTOMERID")
        MsgBox(lastcustomerid)
        Dim numericPart As Integer = Convert.ToInt32(Mid(lastcustomerid, 5)) ' Assuming the ID starts with 'CUST' and increments the numeric part
        numericPart += 1
        Dim newcustomerid As String = "CUST" & numericPart.ToString("D3") ' Ensure 3 digits with leading zeros if necessary
        Return newcustomerid
    End Function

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

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        Dim mysql As String = "INSERT INTO TBL_CUSTOMER_A202233 VALUES ('” & txt_customerid.Text & "', '" & txt_customername.Text & "')"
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

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_customer_a202233.Show()
        Me.Hide()
    End Sub


End Class
