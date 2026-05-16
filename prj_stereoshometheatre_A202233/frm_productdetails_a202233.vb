Public Class frm_productdetails_a202233
    Private Sub frm_productdetails_a202233_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim myconnection As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_HomeCinema_a202233.accdb;Persist Security Info=False;"
        Dim mysql As String = "SELECT FLD_PRODUCT_ID FROM TBL_PRODUCTS_A202233 ORDER BY FLD_PRODUCT_ID ASC"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        lst_productid.DataSource = mydatatable
        lst_productid.DisplayMember = "FLD_PRODUCT_ID"
        refresh_text(lst_productid.Text)
    End Sub

    Private Sub refresh_text(product As String)
        Dim myconnection As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_HomeCinema_a202233.accdb;Persist Security Info=False;"
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A202233 WHERE FLD_PRODUCT_ID='" & product & "' ORDER BY FLD_PRODUCT_ID ASC"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        If mydatatable.Rows.Count > 0 Then
            txt_productid.Text = mydatatable.Rows(0).Item("FLD_PRODUCT_ID").ToString()
            txt_productname.Text = mydatatable.Rows(0).Item("FLD_PRODUCT_NAME").ToString()
            txt_price.Text = mydatatable.Rows(0).Item("FLD_PRICE").ToString()
            Try
                Dim imagePath As String = "C:\Users\User\source\repos\prj_stereoshometheatre_A202233\prj_stereoshometheatre_A202233\bin\Debug\pictures\" & txt_productid.Text & ".jpg"
                If System.IO.File.Exists(imagePath) Then
                    pic_products.BackgroundImage = Image.FromFile(imagePath)
                Else
                    MessageBox.Show("Image file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    pic_products.BackgroundImage = Image.FromFile("C:\Users\User\source\repos\prj_stereoshometheatre_A202233\prj_stereoshometheatre_A202233\bin\Debug\pictures\nophoto.jpg")
                End If
            Catch ex As Exception
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                pic_products.BackgroundImage = Image.FromFile("C:\Users\User\source\repos\prj_stereoshometheatre_A202233\prj_stereoshometheatre_A202233\bin\Debug\pictures\nophoto.jpg")

            End Try
        Else
            ' Clear the text fields and show a message if no rows are returned
            txt_productid.Text = ""
            txt_productname.Text = ""
            txt_price.Text = ""
        End If
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_product_a202233.Show()
        Me.Hide()
    End Sub

    Private Sub lst_productid_MouseCLick(sender As Object, e As EventArgs) Handles lst_productid.SelectedIndexChanged
        refresh_text(lst_productid.Text)
    End Sub


End Class