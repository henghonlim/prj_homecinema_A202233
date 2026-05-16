Public Class frm_updateproducts_a202233
    Dim current_productid As String
    Private Sub frm_updateproducts_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        get_current_productid()
    End Sub
    Private Sub refresh_grid()
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A202233 ORDER BY FLD_PRODUCT_ID ASC"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_product.DataSource = mydatatable
    End Sub
    Private Sub clear_fields()
        txt_productid.Text = ""
        txt_productname.Text = ""
        txt_price.Text = ""
        txt_brand.Text = ""
        txt_producttype.Text = ""
        txt_productorigin.Text = ""
        txt_warranty.Text = ""
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_product_a202233.Show()
        Me.Hide()
    End Sub
    Private Sub get_current_productid()
        If grd_product.CurrentRow IsNot Nothing Then
            Dim current_row As Integer = grd_product.CurrentRow.Index
            current_productid = grd_product(0, current_row).Value

            txt_productid.Text = current_productid
            txt_productname.Text = grd_product(1, current_row).Value
            txt_price.Text = grd_product(2, current_row).Value
            txt_brand.Text = grd_product(3, current_row).Value
            txt_producttype.Text = grd_product(4, current_row).Value
            txt_productorigin.Text = grd_product(5, current_row).Value
            txt_warranty.Text = grd_product(6, current_row).Value
        Else
            current_productid = String.Empty
        End If
    End Sub

    Private Sub grd_product_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_product.CellContentClick
        get_current_productid()
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Try
            ' Validate inputs to ensure required fields are not empty
            If String.IsNullOrWhiteSpace(txt_productname.Text) OrElse
               String.IsNullOrWhiteSpace(txt_price.Text) OrElse
               String.IsNullOrWhiteSpace(txt_brand.Text) OrElse
               String.IsNullOrWhiteSpace(txt_producttype.Text) OrElse
               String.IsNullOrWhiteSpace(txt_productorigin.Text) OrElse
               String.IsNullOrWhiteSpace(txt_warranty.Text) Then

                MsgBox("Please fill in all fields before updating the product.", MsgBoxStyle.Exclamation, "Validation Error")
                Exit Sub
            End If
            run_sql_command("UPDATE TBL_PRODUCTS_A202233 SET FLD_PRODUCT_NAME='" & txt_productname.Text & "' WHERE FLD_PRODUCT_ID='" & current_productid & "'")
            run_sql_command("UPDATE TBL_PRODUCTS_A202233 SET FLD_PRICE=" & txt_price.Text & " WHERE FLD_PRODUCT_ID='" & current_productid & "'")
            run_sql_command("UPDATE TBL_PRODUCTS_A202233 SET FLD_BRAND='" & txt_brand.Text & "' WHERE FLD_PRODUCT_ID='" & current_productid & "'")
            run_sql_command("UPDATE TBL_PRODUCTS_A202233 SET FLD_PRODUCT_TYPE='" & txt_producttype.Text & "' WHERE FLD_PRODUCT_ID='" & current_productid & "'")
            run_sql_command("UPDATE TBL_PRODUCTS_A202233 SET FLD_PRODUCT_ORIGIN='" & txt_productorigin.Text & "' WHERE FLD_PRODUCT_ID='" & current_productid & "'")
            run_sql_command("UPDATE TBL_PRODUCTS_A202233 SET FLD_WARRANTY='" & txt_warranty.Text & "' WHERE FLD_PRODUCT_ID='" & current_productid & "'")
            Beep()
            MsgBox("You have successfully updated the course """ & current_productid & """.")
            refresh_grid()
            clear_fields()
            get_current_productid()
        Catch ex As Exception
            ' Display error message if the update fails
            MessageBox.Show("There was an error updating the product: " & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        Dim delete_confirmation = MsgBox("Are you sure you would like to delete the course """ & current_productid & """?", MsgBoxStyle.YesNo)
        If delete_confirmation = MsgBoxResult.Yes Then
            Try
                ' Path to the product's picture
                Dim picturePath As String = "C:\Users\User\source\repos\prj_stereoshometheatre_A202233\prj_stereoshometheatre_A202233\bin\Debug\pictures\" & current_productid & ".jpg"

                ' Run the delete command
                run_sql_command("DELETE FROM TBL_PRODUCTS_A202233 WHERE FLD_PRODUCT_ID='" & current_productid & "'")

                ' Delete the product's picture file if it exists
                If System.IO.File.Exists(picturePath) Then
                    System.IO.File.Delete(picturePath)
                End If

                Beep()
                MsgBox("The product """ & current_productid & """ has been successfully deleted.")
                refresh_grid() ' Refresh the grid
                clear_fields() ' Clear input fields
                If grd_product.Rows.Count > 0 Then
                    get_current_productid() ' Update the current product if rows remain
                End If
            Catch ex As Exception
                MessageBox.Show("There was an error deleting the product: " & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class