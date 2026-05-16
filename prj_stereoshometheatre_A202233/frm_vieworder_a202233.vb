Public Class frm_vieworder_a202233
    ' Form Load event to populate the ComboBox with Order IDs
    Private Sub frm_vieworder_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load Order IDs into the ComboBox
        LoadOrderIDs()
    End Sub

    ' Load all Order IDs into ComboBox
    Private Sub LoadOrderIDs()
        Try
            ' Ensure connection is open
            If myconnection2.State = ConnectionState.Closed Then
                myconnection2.Open()
            End If

            Dim mysql As String = "SELECT FLD_ORDER_ID FROM TBL_ORDER_A202233"
            Dim mydatatable As New DataTable
            Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection2)
            myreader.Fill(mydatatable)

            ' Clear existing items before adding new ones
            cb_orderid.Items.Clear()

            For Each row As DataRow In mydatatable.Rows
                cb_orderid.Items.Add(row("FLD_ORDER_ID").ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Failed to load Order IDs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close connection after use to avoid memory leaks
            If myconnection2.State = ConnectionState.Open Then
                myconnection2.Close()
            End If
        End Try
    End Sub

    ' Event when Order ID is selected in ComboBox
    Private Sub cb_orderid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_orderid.SelectedIndexChanged
        ' Check if an order ID is selected
        If cb_orderid.SelectedIndex >= 0 Then
            ' Get the selected Order ID
            Dim orderID As String = cb_orderid.SelectedItem.ToString()
            ' Load the corresponding data for that Order ID
            LoadOrderDetails(orderID)
        End If
    End Sub

    ' Load the Order details based on selected Order ID
    Private Sub LoadOrderDetails(orderID As String)
        Try
            ' Ensure connection is open
            If myconnection2.State = ConnectionState.Closed Then
                myconnection2.Open()
            End If

            ' Query to get the customer ID, staff ID and date from TBL_ORDER_A202233
            Dim mysqlOrder As String = "SELECT FLD_CUSTOMER, FLD_STAFF FROM TBL_ORDER_A202233 WHERE FLD_ORDER_ID = @OrderID"
            Using cmd As New OleDb.OleDbCommand(mysqlOrder, myconnection2)
                cmd.Parameters.AddWithValue("@OrderID", orderID)
                Dim reader As OleDb.OleDbDataReader = cmd.ExecuteReader()

                If reader.HasRows Then
                    While reader.Read()
                        ' Display the Customer ID and Staff ID in the appropriate fields
                        txt_customerid.Text = reader("FLD_CUSTOMER").ToString()
                        txt_staffid.Text = reader("FLD_STAFF").ToString()
                    End While
                End If
                reader.Close()
            End Using

            ' Query to get the order date from TBL_ORDERDETAILS_A202233
            Dim mysqlDetails As String = "SELECT FLD_ORDER_DATE FROM TBL_ORDERDETAILS_A202233 WHERE FLD_ORDER_ID = @OrderID"
            Using cmdDetails As New OleDb.OleDbCommand(mysqlDetails, myconnection2)
                cmdDetails.Parameters.AddWithValue("@OrderID", orderID)
                Dim readerDetails As OleDb.OleDbDataReader = cmdDetails.ExecuteReader()

                If readerDetails.HasRows Then
                    While readerDetails.Read()
                        ' Display the Order Date in the corresponding field
                        txt_date.Text = readerDetails("FLD_ORDER_DATE").ToString()
                    End While
                End If
                readerDetails.Close()
            End Using

            ' Optionally, load order details (products) into a grid or other control
            LoadOrderProductDetails(orderID)

        Catch ex As Exception
            MessageBox.Show("Failed to load order details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close connection after use
            If myconnection2.State = ConnectionState.Open Then
                myconnection2.Close()
            End If
        End Try
    End Sub

    ' Load the product details for the selected Order ID
    Private Sub LoadOrderProductDetails(orderID As String)
        Try
            ' Ensure connection is open
            If myconnection2.State = ConnectionState.Closed Then
                myconnection2.Open()
            End If

            ' Query to get the product details for this order from TBL_ORDERDETAILS_A202233
            Dim mysqlProduct As String = "SELECT O.FLD_PRODUCT, O.FLD_QUANTITY, P.FLD_PRODUCT_NAME, P.FLD_PRICE FROM TBL_ORDERDETAILS_A202233 O " &
                                         "INNER JOIN TBL_PRODUCTS_A202233 P ON O.FLD_PRODUCT = P.FLD_PRODUCT_ID WHERE O.FLD_ORDER_ID = @OrderID"
            Dim mydatatable As New DataTable
            Using cmdProduct As New OleDb.OleDbCommand(mysqlProduct, myconnection2)
                cmdProduct.Parameters.AddWithValue("@OrderID", orderID)
                Dim myreader As New OleDb.OleDbDataAdapter(cmdProduct)
                myreader.Fill(mydatatable)
            End Using

            If Not grd_orderdetails.Columns.Contains("Sub Total") Then
                grd_orderdetails.Columns.Add("Sub Total", "Sub Total")
            End If
            ' Populate the DataGridView with data
            grd_orderdetails.DataSource = mydatatable

            ' Ensure Sub Total column is at the last position
            grd_orderdetails.Columns("Sub Total").DisplayIndex = grd_orderdetails.Columns.Count - 1

            ' After binding data, calculate the Sub Total for each row
            CalculateSubTotal()


        Catch ex As Exception
            MessageBox.Show("Failed to load product details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close connection after use
            If myconnection2.State = ConnectionState.Open Then
                myconnection2.Close()
            End If
        End Try
    End Sub

    ' Update Sub Total and Total Price
    Private Sub CalculateSubTotal()
        Dim totalPrice As Decimal = 0

        ' Loop through the rows to calculate Sub Total for each item
        For Each row As DataGridViewRow In grd_orderdetails.Rows
            If row.Cells("FLD_PRICE").Value IsNot Nothing AndAlso row.Cells("FLD_QUANTITY").Value IsNot Nothing Then
                Dim price As Decimal = Convert.ToDecimal(row.Cells("FLD_PRICE").Value)
                Dim quantity As Integer = Convert.ToInt32(row.Cells("FLD_QUANTITY").Value)
                Dim subTotal As Decimal = price * quantity
                row.Cells("Sub Total").Value = subTotal ' Set the SubTotal value in the grid

                totalPrice += subTotal ' Accumulate total price
            End If
        Next

        ' Display the total price in txt_total
        txt_total.Text = totalPrice.ToString("F2")
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_order_a202233.Show()
        Me.Hide()
    End Sub
End Class
