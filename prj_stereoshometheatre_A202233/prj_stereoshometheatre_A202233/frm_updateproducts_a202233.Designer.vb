<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_updateproducts_a202233
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.grd_product = New System.Windows.Forms.DataGridView()
        Me.lbl_warranty = New System.Windows.Forms.Label()
        Me.lbl_productorigin = New System.Windows.Forms.Label()
        Me.lbl_producttype = New System.Windows.Forms.Label()
        Me.lbl_brand = New System.Windows.Forms.Label()
        Me.lbl_price = New System.Windows.Forms.Label()
        Me.lbl_productname = New System.Windows.Forms.Label()
        Me.lbl_productid = New System.Windows.Forms.Label()
        Me.txt_warranty = New System.Windows.Forms.TextBox()
        Me.txt_productorigin = New System.Windows.Forms.TextBox()
        Me.txt_producttype = New System.Windows.Forms.TextBox()
        Me.txt_brand = New System.Windows.Forms.TextBox()
        Me.txt_price = New System.Windows.Forms.TextBox()
        Me.txt_productname = New System.Windows.Forms.TextBox()
        Me.txt_productid = New System.Windows.Forms.TextBox()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.btn_delete = New System.Windows.Forms.Button()
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Orange
        Me.btn_back.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(668, 409)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(111, 29)
        Me.btn_back.TabIndex = 13
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(34, 32)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(232, 32)
        Me.lbl_title.TabIndex = 14
        Me.lbl_title.Text = "Update Product"
        '
        'grd_product
        '
        Me.grd_product.AllowUserToAddRows = False
        Me.grd_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_product.Location = New System.Drawing.Point(41, 85)
        Me.grd_product.Name = "grd_product"
        Me.grd_product.ReadOnly = True
        Me.grd_product.RowHeadersWidth = 51
        Me.grd_product.RowTemplate.Height = 24
        Me.grd_product.Size = New System.Drawing.Size(390, 299)
        Me.grd_product.TabIndex = 15
        '
        'lbl_warranty
        '
        Me.lbl_warranty.AutoSize = True
        Me.lbl_warranty.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_warranty.Location = New System.Drawing.Point(463, 243)
        Me.lbl_warranty.Name = "lbl_warranty"
        Me.lbl_warranty.Size = New System.Drawing.Size(78, 22)
        Me.lbl_warranty.TabIndex = 42
        Me.lbl_warranty.Text = "Warranty:"
        '
        'lbl_productorigin
        '
        Me.lbl_productorigin.AutoSize = True
        Me.lbl_productorigin.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productorigin.Location = New System.Drawing.Point(609, 175)
        Me.lbl_productorigin.Name = "lbl_productorigin"
        Me.lbl_productorigin.Size = New System.Drawing.Size(117, 22)
        Me.lbl_productorigin.TabIndex = 41
        Me.lbl_productorigin.Text = "Product Origin:"
        '
        'lbl_producttype
        '
        Me.lbl_producttype.AutoSize = True
        Me.lbl_producttype.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_producttype.Location = New System.Drawing.Point(463, 175)
        Me.lbl_producttype.Name = "lbl_producttype"
        Me.lbl_producttype.Size = New System.Drawing.Size(108, 22)
        Me.lbl_producttype.TabIndex = 40
        Me.lbl_producttype.Text = "Product Type:"
        '
        'lbl_brand
        '
        Me.lbl_brand.AutoSize = True
        Me.lbl_brand.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_brand.Location = New System.Drawing.Point(609, 106)
        Me.lbl_brand.Name = "lbl_brand"
        Me.lbl_brand.Size = New System.Drawing.Size(57, 22)
        Me.lbl_brand.TabIndex = 39
        Me.lbl_brand.Text = "Brand:"
        '
        'lbl_price
        '
        Me.lbl_price.AutoSize = True
        Me.lbl_price.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_price.Location = New System.Drawing.Point(463, 106)
        Me.lbl_price.Name = "lbl_price"
        Me.lbl_price.Size = New System.Drawing.Size(50, 22)
        Me.lbl_price.TabIndex = 38
        Me.lbl_price.Text = "Price:"
        '
        'lbl_productname
        '
        Me.lbl_productname.AutoSize = True
        Me.lbl_productname.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productname.Location = New System.Drawing.Point(609, 41)
        Me.lbl_productname.Name = "lbl_productname"
        Me.lbl_productname.Size = New System.Drawing.Size(112, 22)
        Me.lbl_productname.TabIndex = 37
        Me.lbl_productname.Text = "Product Name:"
        '
        'lbl_productid
        '
        Me.lbl_productid.AutoSize = True
        Me.lbl_productid.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productid.Location = New System.Drawing.Point(463, 41)
        Me.lbl_productid.Name = "lbl_productid"
        Me.lbl_productid.Size = New System.Drawing.Size(88, 22)
        Me.lbl_productid.TabIndex = 36
        Me.lbl_productid.Text = "Product ID:"
        '
        'txt_warranty
        '
        Me.txt_warranty.Location = New System.Drawing.Point(467, 268)
        Me.txt_warranty.Name = "txt_warranty"
        Me.txt_warranty.Size = New System.Drawing.Size(100, 22)
        Me.txt_warranty.TabIndex = 35
        '
        'txt_productorigin
        '
        Me.txt_productorigin.Location = New System.Drawing.Point(613, 200)
        Me.txt_productorigin.Name = "txt_productorigin"
        Me.txt_productorigin.Size = New System.Drawing.Size(113, 22)
        Me.txt_productorigin.TabIndex = 34
        '
        'txt_producttype
        '
        Me.txt_producttype.Location = New System.Drawing.Point(467, 200)
        Me.txt_producttype.Name = "txt_producttype"
        Me.txt_producttype.Size = New System.Drawing.Size(107, 22)
        Me.txt_producttype.TabIndex = 33
        '
        'txt_brand
        '
        Me.txt_brand.Location = New System.Drawing.Point(613, 131)
        Me.txt_brand.Name = "txt_brand"
        Me.txt_brand.Size = New System.Drawing.Size(100, 22)
        Me.txt_brand.TabIndex = 32
        '
        'txt_price
        '
        Me.txt_price.Location = New System.Drawing.Point(467, 131)
        Me.txt_price.Name = "txt_price"
        Me.txt_price.Size = New System.Drawing.Size(100, 22)
        Me.txt_price.TabIndex = 31
        '
        'txt_productname
        '
        Me.txt_productname.Location = New System.Drawing.Point(613, 66)
        Me.txt_productname.Name = "txt_productname"
        Me.txt_productname.Size = New System.Drawing.Size(150, 22)
        Me.txt_productname.TabIndex = 30
        '
        'txt_productid
        '
        Me.txt_productid.Location = New System.Drawing.Point(467, 66)
        Me.txt_productid.Name = "txt_productid"
        Me.txt_productid.ReadOnly = True
        Me.txt_productid.Size = New System.Drawing.Size(100, 22)
        Me.txt_productid.TabIndex = 29
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_update.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_update.Location = New System.Drawing.Point(40, 409)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Size = New System.Drawing.Size(111, 29)
        Me.btn_update.TabIndex = 43
        Me.btn_update.Text = "UPDATE"
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'btn_delete
        '
        Me.btn_delete.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_delete.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_delete.Location = New System.Drawing.Point(181, 409)
        Me.btn_delete.Name = "btn_delete"
        Me.btn_delete.Size = New System.Drawing.Size(111, 29)
        Me.btn_delete.TabIndex = 44
        Me.btn_delete.Text = "DELETE"
        Me.btn_delete.UseVisualStyleBackColor = False
        '
        'frm_updateproducts_a202233
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btn_delete)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.lbl_warranty)
        Me.Controls.Add(Me.lbl_productorigin)
        Me.Controls.Add(Me.lbl_producttype)
        Me.Controls.Add(Me.lbl_brand)
        Me.Controls.Add(Me.lbl_price)
        Me.Controls.Add(Me.lbl_productname)
        Me.Controls.Add(Me.lbl_productid)
        Me.Controls.Add(Me.txt_warranty)
        Me.Controls.Add(Me.txt_productorigin)
        Me.Controls.Add(Me.txt_producttype)
        Me.Controls.Add(Me.txt_brand)
        Me.Controls.Add(Me.txt_price)
        Me.Controls.Add(Me.txt_productname)
        Me.Controls.Add(Me.txt_productid)
        Me.Controls.Add(Me.grd_product)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.btn_back)
        Me.Name = "frm_updateproducts_a202233"
        Me.Text = "frm_updateproducts_a202233"
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_back As Button
    Friend WithEvents lbl_title As Label
    Friend WithEvents grd_product As DataGridView
    Friend WithEvents lbl_warranty As Label
    Friend WithEvents lbl_productorigin As Label
    Friend WithEvents lbl_producttype As Label
    Friend WithEvents lbl_brand As Label
    Friend WithEvents lbl_price As Label
    Friend WithEvents lbl_productname As Label
    Friend WithEvents lbl_productid As Label
    Friend WithEvents txt_warranty As TextBox
    Friend WithEvents txt_productorigin As TextBox
    Friend WithEvents txt_producttype As TextBox
    Friend WithEvents txt_brand As TextBox
    Friend WithEvents txt_price As TextBox
    Friend WithEvents txt_productname As TextBox
    Friend WithEvents txt_productid As TextBox
    Friend WithEvents btn_update As Button
    Friend WithEvents btn_delete As Button
End Class
