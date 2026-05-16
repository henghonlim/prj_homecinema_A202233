Public Class frm_insertproduct_a202233
    Dim defaultpicture As String =  "C:\Users\User\source\repos\prj_stereoshometheatre_A202233\prj_stereoshometheatre_A202233\bin\Debug\pictures\nophoto.jpg"
    Private Sub frm_insertproduct_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grd_product.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCTS_A202233 ORDER BY FLD_PRODUCT_ID ASC")
        txt_productid.Text = generate_productid()

        txt_picture.Text = defaultpicture
        pic_products.BackgroundImage = Image.FromFile(defaultpicture)
    End Sub
    Private Function generate_productid() As String
        Dim lastproductid As String = run_sql_query("SELECT MAX(FLD_PRODUCT_ID) AS LASTPRODUCTID FROM TBL_PRODUCTS_A202233").Rows(0).Item("LASTPRODUCTID")
        MsgBox(lastproductid)
        ' Extract the numeric part of the product ID
        Dim numericPart As Integer = CInt(Mid(lastproductid, 2))
        Dim newNumericPart As Integer = numericPart + 1

        ' Prepend "P0" if less than 100; otherwise prepend "P"
        Dim newProductID As String
        If newNumericPart < 100 Then
            newProductID = "P0" & newNumericPart.ToString()
        Else
            newProductID = "P" & newNumericPart.ToString()
        End If

        Return newProductID
    End Function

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

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        ' Check if any required fields are empty
        If String.IsNullOrEmpty(txt_productid.Text) OrElse
       String.IsNullOrEmpty(txt_productname.Text) OrElse
       String.IsNullOrEmpty(txt_price.Text) OrElse
       String.IsNullOrEmpty(txt_brand.Text) OrElse
       String.IsNullOrEmpty(txt_producttype.Text) OrElse
       String.IsNullOrEmpty(txt_productorigin.Text) OrElse
       String.IsNullOrEmpty(txt_warranty.Text) Then
            Beep()
            MessageBox.Show("All fields are required. Please fill in all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Validate numeric input for price
        Dim price As Decimal
        If Not Decimal.TryParse(txt_price.Text, price) Then
            Beep()
            MessageBox.Show("Please enter a valid numeric value for the price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim mysql As String = "INSERT INTO TBL_PRODUCTS_A202233 VALUES ('" & txt_productid.Text & "', '" & txt_productname.Text & "', " & txt_price.Text & ", '" & txt_brand.Text & "', '" & txt_producttype.Text & "', '" & txt_productorigin.Text & "', '" & txt_warranty.Text & "')"
        Dim mywriter As New OleDb.OleDbCommand(mysql, myconnection2)
        Try
            mywriter.Connection.Open()
            mywriter.ExecuteNonQuery()
            mywriter.Connection.Close()

            My.Computer.FileSystem.CopyFile(txt_picture.Text, "C:\Users\User\source\repos\prj_stereoshometheatre_A202233\prj_stereoshometheatre_A202233\bin\Debug\pictures\" & txt_productid.Text & ".jpg")

            grd_product.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCTS_A202233 ORDER BY FLD_PRODUCT_ID ASC")
            txt_productid.Text = ""
            txt_productname.Text = ""
            txt_price.Text = ""
            txt_brand.Text = ""
            txt_producttype.Text = ""
            txt_productorigin.Text = ""
            txt_warranty.Text = ""
            txt_picture.Text = defaultpicture
            pic_products.BackgroundImage = Image.FromFile(defaultpicture)
            refresh_grid()
            clear_fields()
            MessageBox.Show("Record inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Beep()
            MsgBox(“There is a mistake in the data you entered, as shown below” & vbCrLf & vbCrLf & ex.Message)
            mywriter.Connection.Close()
        End Try
    End Sub

    Private Sub btn_picture_Click(sender As Object, e As EventArgs) Handles btn_picture.Click
        Dim mydesktop As String = My.Computer.FileSystem.SpecialDirectories.Desktop

        OpenFileDialog1.InitialDirectory = mydesktop
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "JPG files (*.jpg)|*.jpg"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            If System.IO.File.Exists(OpenFileDialog1.FileName) Then
                pic_products.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
                txt_picture.Text = OpenFileDialog1.FileName
            Else
                MessageBox.Show("The selected file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

    End Sub
End Class