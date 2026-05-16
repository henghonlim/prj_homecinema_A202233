Public Class frm_makeorder_a202233
    Private Sub frm_makeorder_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        txt_orderid.Text = generate_orderid()
        txt_date.Text = DateTime.Now.ToString("yyyy-MM-dd") ' Display current date in the format YYYY-MM-DD
        LoadCustomerIDs()
        LoadStaffIDs()

        ' Initialize grd_neworder columns
        InitializeNewOrderGrid()

        ' Disable the Add button initially
        btn_add.Enabled = False
        btn_confirm.Enabled = False
    End Sub

    Private Function generate_orderid() As String
        Dim result As DataTable = run_sql_query("SELECT MAX(FLD_ORDER_ID) AS LASTORDERID FROM TBL_ORDER_A202233")
        Dim lastorderid As String = If(IsDBNull(result.Rows(0).Item("LASTORDERID")), "", result.Rows(0).Item("LASTORDERID").ToString())

        If String.IsNullOrEmpty(lastorderid) Then
            Return "ORDER001"
        End If

        Dim numericPart As Integer = Convert.ToInt32(Mid(lastorderid, 6)) ' Extract from the 6th character onward
        numericPart += 1
        Return "ORDER" & numericPart.ToString("D3") ' Ensure 3 digits with leading zeros
    End Function

    Private Sub refresh_grid()
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A202233 ORDER BY FLD_PRODUCT_ID ASC"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_product.DataSource = mydatatable
    End Sub

    Private Sub grd_product_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_product.CellClick
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim selectedProductId As String = grd_product.Rows(e.RowIndex).Cells("FLD_PRODUCT_ID").Value.ToString()
            ShowProductImage(selectedProductId)
        End If
    End Sub

    Private Sub ShowProductImage(productId As String)
        Try
            Dim imagePath As String = IO.Path.Combine(Application.StartupPath, "pictures", productId & ".jpg")
            If IO.File.Exists(imagePath) Then
                pic_product.BackgroundImage = Image.FromFile(imagePath)
            Else
                pic_product.BackgroundImage = Image.FromFile(IO.Path.Combine(Application.StartupPath, "pictures", "nophoto.jpg"))
            End If
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadCustomerIDs()
        Try
            Dim mysql As String = "SELECT FLD_CUSTOMER_ID FROM TBL_CUSTOMER_A202233"
            Dim mydatatable As New DataTable
            Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
            myreader.Fill(mydatatable)

            For Each row As DataRow In mydatatable.Rows
                cb_customerid.Items.Add(row("FLD_CUSTOMER_ID").ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Failed to load Customer IDs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadStaffIDs()
        Try
            Dim mysql As String = "SELECT FLD_STAFF_ID FROM TBL_STAFF_A202233"
            Dim mydatatable As New DataTable
            Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
            myreader.Fill(mydatatable)

            For Each row As DataRow In mydatatable.Rows
                cb_staffid.Items.Add(row("FLD_STAFF_ID").ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Failed to load Staff IDs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InitializeNewOrderGrid()
        grd_neworder.ColumnCount = 4
        grd_neworder.Columns(0).Name = "Product ID"
        grd_neworder.Columns(1).Name = "Product Name"
        grd_neworder.Columns(2).Name = "Quantity"
        grd_neworder.Columns(3).Name = "Sub Total"
    End Sub

    ' Validate inputs before enabling the Add button
    Private Sub ValidateAddButton()
        If cb_customerid.SelectedIndex >= 0 AndAlso cb_staffid.SelectedIndex >= 0 AndAlso nud_quantity.Value > 0 Then
            btn_add.Enabled = True
        Else
            btn_add.Enabled = False
        End If
    End Sub

    Private Sub UpdateConfirmButton()
        ' Enable the confirm button only if there is at least one row in grd_neworder
        If grd_neworder.Rows.Count > 0 Then
            btn_confirm.Enabled = True
        Else
            btn_confirm.Enabled = False
        End If
    End Sub

    ' This method is called whenever the selection in the ComboBoxes or NumericUpDown changes
    Private Sub cb_customerid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_customerid.SelectedIndexChanged
        ValidateAddButton()
    End Sub

    Private Sub cb_staffid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_staffid.SelectedIndexChanged
        ValidateAddButton()
    End Sub

    Private Sub nud_quantity_ValueChanged(sender As Object, e As EventArgs) Handles nud_quantity.ValueChanged
        ValidateAddButton()
    End Sub

    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click
        If grd_product.SelectedRows.Count > 0 Then
            ' Retrieve selected product details
            Dim selectedRow As DataGridViewRow = grd_product.SelectedRows(0)
            Dim productId As String = selectedRow.Cells("FLD_PRODUCT_ID").Value.ToString()
            Dim productName As String = selectedRow.Cells("FLD_PRODUCT_NAME").Value.ToString()
            Dim price As Decimal = Convert.ToDecimal(selectedRow.Cells("FLD_PRICE").Value)
            Dim quantity As Integer = nud_quantity.Value

            If String.IsNullOrEmpty(productId) OrElse quantity <= 0 Then
                MessageBox.Show("Product ID or Quantity is missing or invalid. Please select a valid product and quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim subtotal As Decimal = price * quantity

            ' Add details to grd_neworder
            grd_neworder.Rows.Add(productId, productName, quantity, subtotal.ToString("F2"))

            ' Update total price in txt_total
            UpdateTotalPrice()

            ' Update confirm button state
            UpdateConfirmButton()
        Else
            MessageBox.Show("Please select a product before adding.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Calculate the total price by summing all subtotals in grd_neworder and display it in txt_total
    Private Sub UpdateTotalPrice()
        Dim total As Decimal = 0
        For Each row As DataGridViewRow In grd_neworder.Rows
            total += Convert.ToDecimal(row.Cells("Sub Total").Value)
        Next
        txt_total.Text = total.ToString("F2")
    End Sub
    ' Confirm and insert order into the database
    ' Confirm and insert order into the database
    Private Sub btn_confirm_Click(sender As Object, e As EventArgs) Handles btn_confirm.Click
        ' Validate that all required fields are filled
        If cb_customerid.SelectedIndex < 0 Or cb_staffid.SelectedIndex < 0 Or grd_neworder.Rows.Count = 0 Then
            MessageBox.Show("Please complete all fields before confirming the order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Ensure that the connection is open
        If myconnection2.State = ConnectionState.Closed Then
            myconnection2.Open()
        End If

        ' Start the transaction
        Dim mytransaction As OleDb.OleDbTransaction = myconnection2.BeginTransaction()

        ' Get the Order ID, Customer ID, Staff ID, and Date
        Dim orderID As String = txt_orderid.Text
        Dim customerID As String = cb_customerid.SelectedItem.ToString()
        Dim staffID As String = cb_staffid.SelectedItem.ToString()
        Dim orderDate As String = txt_date.Text

        Try
            ' Insert into TBL_ORDER_A202233
            Dim insertOrderQuery As String = "INSERT INTO TBL_ORDER_A202233 (FLD_ORDER_ID, FLD_CUSTOMER, FLD_STAFF) " & "VALUES (@OrderID, @CustomerID, @StaffID)"
            Using cmd As New OleDb.OleDbCommand(insertOrderQuery, myconnection2, mytransaction)
                cmd.Parameters.AddWithValue("@OrderID", orderID)
                cmd.Parameters.AddWithValue("@CustomerID", customerID)
                cmd.Parameters.AddWithValue("@StaffID", staffID)
                cmd.ExecuteNonQuery()
            End Using

            ' Insert into TBL_ORDERDETAILS_A202233 (Order details)
            For Each row As DataGridViewRow In grd_neworder.Rows
                If row.Cells("Product ID").Value IsNot Nothing AndAlso row.Cells("Quantity").Value IsNot Nothing Then
                    Dim productID As String = row.Cells("Product ID").Value.ToString()
                    Dim quantity As Integer = Integer.Parse(row.Cells("Quantity").Value.ToString())

                    ' Insert order details into TBL_ORDERDETAILS_A202233
                    Dim insertOrderDetailsQuery As String = "INSERT INTO TBL_ORDERDETAILS_A202233 (FLD_ORDER_ID, FLD_PRODUCT, FLD_QUANTITY, FLD_ORDER_DATE) " & "VALUES (@OrderID, @ProductID, @Quantity, @OrderDate)"
                    Using cmdOrderDetails As New OleDb.OleDbCommand(insertOrderDetailsQuery, myconnection2, mytransaction)
                        cmdOrderDetails.Parameters.AddWithValue("@OrderID", orderID)
                        cmdOrderDetails.Parameters.AddWithValue("@ProductID", productID)
                        cmdOrderDetails.Parameters.AddWithValue("@Quantity", quantity)
                        cmdOrderDetails.Parameters.AddWithValue("@OrderDate", orderDate)
                        cmdOrderDetails.ExecuteNonQuery()
                    End Using
                End If
            Next

            ' Commit the transaction
            mytransaction.Commit()

            ' Close the connection
            myconnection2.Close()

            ' Notify the user of success
            Beep()
            MessageBox.Show("Order confirmed and added to the database!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Optionally, clear fields after order is confirmed
            txt_orderid.Text = generate_orderid() ' Regenerate the order ID
            ClearFields() ' Clear other input fields (optional)

        Catch ex As Exception
            ' In case of an error, rollback the transaction
            Beep()
            MessageBox.Show("Problem with transaction:" & vbCrLf & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            mytransaction.Rollback()
            myconnection2.Close()
        End Try

        ' Refresh the grid after clearing the cart
        refresh_grid()
    End Sub




    ' Clear all fields after the order is confirmed
    Private Sub ClearFields()
        cb_customerid.SelectedIndex = -1
        cb_staffid.SelectedIndex = -1
        nud_quantity.Value = 1
        grd_neworder.Rows.Clear()
        txt_total.Clear()
        btn_confirm.Enabled = False ' Disable the confirm button after clearing fields
    End Sub
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_order_a202233.Show()
        Me.Hide()
    End Sub
End Class
