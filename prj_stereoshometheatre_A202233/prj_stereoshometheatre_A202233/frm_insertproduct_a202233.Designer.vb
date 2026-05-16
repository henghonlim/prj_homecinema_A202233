<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_insertproduct_a202233
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim lbl_title As System.Windows.Forms.Label
        Me.btn_back = New System.Windows.Forms.Button()
        Me.grd_product = New System.Windows.Forms.DataGridView()
        Me.txt_productid = New System.Windows.Forms.TextBox()
        Me.txt_productname = New System.Windows.Forms.TextBox()
        Me.txt_price = New System.Windows.Forms.TextBox()
        Me.txt_brand = New System.Windows.Forms.TextBox()
        Me.txt_producttype = New System.Windows.Forms.TextBox()
        Me.txt_productorigin = New System.Windows.Forms.TextBox()
        Me.txt_warranty = New System.Windows.Forms.TextBox()
        Me.btn_insert = New System.Windows.Forms.Button()
        Me.lbl_productid = New System.Windows.Forms.Label()
        Me.lbl_productname = New System.Windows.Forms.Label()
        Me.lbl_price = New System.Windows.Forms.Label()
        Me.lbl_brand = New System.Windows.Forms.Label()
        Me.lbl_producttype = New System.Windows.Forms.Label()
        Me.lbl_productorigin = New System.Windows.Forms.Label()
        Me.lbl_warranty = New System.Windows.Forms.Label()
        Me.btn_picture = New System.Windows.Forms.Button()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.txt_picture = New System.Windows.Forms.TextBox()
        Me.pic_products = New System.Windows.Forms.PictureBox()
        lbl_title = New System.Windows.Forms.Label()
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        lbl_title.AutoSize = True
        lbl_title.BackColor = System.Drawing.SystemColors.ButtonHighlight
        lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        lbl_title.Location = New System.Drawing.Point(42, 19)
        lbl_title.Name = "lbl_title"
        lbl_title.Size = New System.Drawing.Size(181, 23)
        lbl_title.TabIndex = 3
        lbl_title.Text = "Add New Product"
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Orange
        Me.btn_back.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(661, 400)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(111, 29)
        Me.btn_back.TabIndex = 12
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'grd_product
        '
        Me.grd_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_product.Location = New System.Drawing.Point(46, 57)
        Me.grd_product.Name = "grd_product"
        Me.grd_product.RowHeadersWidth = 51
        Me.grd_product.RowTemplate.Height = 24
        Me.grd_product.Size = New System.Drawing.Size(393, 322)
        Me.grd_product.TabIndex = 13
        '
        'txt_productid
        '
        Me.txt_productid.Location = New System.Drawing.Point(461, 42)
        Me.txt_productid.Name = "txt_productid"
        Me.txt_productid.Size = New System.Drawing.Size(100, 22)
        Me.txt_productid.TabIndex = 14
        '
        'txt_productname
        '
        Me.txt_productname.Location = New System.Drawing.Point(607, 42)
        Me.txt_productname.Name = "txt_productname"
        Me.txt_productname.Size = New System.Drawing.Size(150, 22)
        Me.txt_productname.TabIndex = 15
        '
        'txt_price
        '
        Me.txt_price.Location = New System.Drawing.Point(461, 107)
        Me.txt_price.Name = "txt_price"
        Me.txt_price.Size = New System.Drawing.Size(100, 22)
        Me.txt_price.TabIndex = 16
        '
        'txt_brand
        '
        Me.txt_brand.Location = New System.Drawing.Point(607, 107)
        Me.txt_brand.Name = "txt_brand"
        Me.txt_brand.Size = New System.Drawing.Size(100, 22)
        Me.txt_brand.TabIndex = 17
        '
        'txt_producttype
        '
        Me.txt_producttype.Location = New System.Drawing.Point(461, 176)
        Me.txt_producttype.Name = "txt_producttype"
        Me.txt_producttype.Size = New System.Drawing.Size(107, 22)
        Me.txt_producttype.TabIndex = 18
        '
        'txt_productorigin
        '
        Me.txt_productorigin.Location = New System.Drawing.Point(607, 176)
        Me.txt_productorigin.Name = "txt_productorigin"
        Me.txt_productorigin.Size = New System.Drawing.Size(113, 22)
        Me.txt_productorigin.TabIndex = 19
        '
        'txt_warranty
        '
        Me.txt_warranty.Location = New System.Drawing.Point(461, 244)
        Me.txt_warranty.Name = "txt_warranty"
        Me.txt_warranty.Size = New System.Drawing.Size(100, 22)
        Me.txt_warranty.TabIndex = 20
        '
        'btn_insert
        '
        Me.btn_insert.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_insert.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_insert.Location = New System.Drawing.Point(12, 400)
        Me.btn_insert.Name = "btn_insert"
        Me.btn_insert.Size = New System.Drawing.Size(111, 29)
        Me.btn_insert.TabIndex = 21
        Me.btn_insert.Text = "INSERT"
        Me.btn_insert.UseVisualStyleBackColor = False
        '
        'lbl_productid
        '
        Me.lbl_productid.AutoSize = True
        Me.lbl_productid.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productid.Location = New System.Drawing.Point(457, 17)
        Me.lbl_productid.Name = "lbl_productid"
        Me.lbl_productid.Size = New System.Drawing.Size(88, 22)
        Me.lbl_productid.TabIndex = 22
        Me.lbl_productid.Text = "Product ID:"
        '
        'lbl_productname
        '
        Me.lbl_productname.AutoSize = True
        Me.lbl_productname.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productname.Location = New System.Drawing.Point(603, 17)
        Me.lbl_productname.Name = "lbl_productname"
        Me.lbl_productname.Size = New System.Drawing.Size(112, 22)
        Me.lbl_productname.TabIndex = 23
        Me.lbl_productname.Text = "Product Name:"
        '
        'lbl_price
        '
        Me.lbl_price.AutoSize = True
        Me.lbl_price.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_price.Location = New System.Drawing.Point(457, 82)
        Me.lbl_price.Name = "lbl_price"
        Me.lbl_price.Size = New System.Drawing.Size(50, 22)
        Me.lbl_price.TabIndex = 24
        Me.lbl_price.Text = "Price:"
        '
        'lbl_brand
        '
        Me.lbl_brand.AutoSize = True
        Me.lbl_brand.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_brand.Location = New System.Drawing.Point(603, 82)
        Me.lbl_brand.Name = "lbl_brand"
        Me.lbl_brand.Size = New System.Drawing.Size(57, 22)
        Me.lbl_brand.TabIndex = 25
        Me.lbl_brand.Text = "Brand:"
        '
        'lbl_producttype
        '
        Me.lbl_producttype.AutoSize = True
        Me.lbl_producttype.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_producttype.Location = New System.Drawing.Point(457, 151)
        Me.lbl_producttype.Name = "lbl_producttype"
        Me.lbl_producttype.Size = New System.Drawing.Size(108, 22)
        Me.lbl_producttype.TabIndex = 26
        Me.lbl_producttype.Text = "Product Type:"
        '
        'lbl_productorigin
        '
        Me.lbl_productorigin.AutoSize = True
        Me.lbl_productorigin.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productorigin.Location = New System.Drawing.Point(603, 151)
        Me.lbl_productorigin.Name = "lbl_productorigin"
        Me.lbl_productorigin.Size = New System.Drawing.Size(117, 22)
        Me.lbl_productorigin.TabIndex = 27
        Me.lbl_productorigin.Text = "Product Origin:"
        '
        'lbl_warranty
        '
        Me.lbl_warranty.AutoSize = True
        Me.lbl_warranty.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_warranty.Location = New System.Drawing.Point(457, 219)
        Me.lbl_warranty.Name = "lbl_warranty"
        Me.lbl_warranty.Size = New System.Drawing.Size(78, 22)
        Me.lbl_warranty.TabIndex = 28
        Me.lbl_warranty.Text = "Warranty:"
        '
        'btn_picture
        '
        Me.btn_picture.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_picture.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_picture.Location = New System.Drawing.Point(461, 350)
        Me.btn_picture.Name = "btn_picture"
        Me.btn_picture.Size = New System.Drawing.Size(140, 29)
        Me.btn_picture.TabIndex = 29
        Me.btn_picture.Text = "Select Picture"
        Me.btn_picture.UseVisualStyleBackColor = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'txt_picture
        '
        Me.txt_picture.Location = New System.Drawing.Point(615, 244)
        Me.txt_picture.Name = "txt_picture"
        Me.txt_picture.Size = New System.Drawing.Size(100, 22)
        Me.txt_picture.TabIndex = 30
        '
        'pic_products
        '
        Me.pic_products.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_products.Location = New System.Drawing.Point(616, 281)
        Me.pic_products.Name = "pic_products"
        Me.pic_products.Size = New System.Drawing.Size(140, 98)
        Me.pic_products.TabIndex = 31
        Me.pic_products.TabStop = False
        '
        'frm_insertproduct_a202233
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.pic_products)
        Me.Controls.Add(Me.txt_picture)
        Me.Controls.Add(Me.btn_picture)
        Me.Controls.Add(Me.lbl_warranty)
        Me.Controls.Add(Me.lbl_productorigin)
        Me.Controls.Add(Me.lbl_producttype)
        Me.Controls.Add(Me.lbl_brand)
        Me.Controls.Add(Me.lbl_price)
        Me.Controls.Add(Me.lbl_productname)
        Me.Controls.Add(Me.lbl_productid)
        Me.Controls.Add(Me.btn_insert)
        Me.Controls.Add(Me.txt_warranty)
        Me.Controls.Add(Me.txt_productorigin)
        Me.Controls.Add(Me.txt_producttype)
        Me.Controls.Add(Me.txt_brand)
        Me.Controls.Add(Me.txt_price)
        Me.Controls.Add(Me.txt_productname)
        Me.Controls.Add(Me.txt_productid)
        Me.Controls.Add(Me.grd_product)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(lbl_title)
        Me.Name = "frm_insertproduct_a202233"
        Me.Text = "frm_insertproduct_a202233"
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_back As Button
    Friend WithEvents grd_product As DataGridView
    Friend WithEvents txt_productid As TextBox
    Friend WithEvents txt_productname As TextBox
    Friend WithEvents txt_price As TextBox
    Friend WithEvents txt_brand As TextBox
    Friend WithEvents txt_producttype As TextBox
    Friend WithEvents txt_productorigin As TextBox
    Friend WithEvents txt_warranty As TextBox
    Friend WithEvents btn_insert As Button
    Friend WithEvents lbl_productid As Label
    Friend WithEvents lbl_productname As Label
    Friend WithEvents lbl_price As Label
    Friend WithEvents lbl_brand As Label
    Friend WithEvents lbl_producttype As Label
    Friend WithEvents lbl_productorigin As Label
    Friend WithEvents lbl_warranty As Label
    Friend WithEvents btn_picture As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents txt_picture As TextBox
    Friend WithEvents pic_products As PictureBox
End Class
