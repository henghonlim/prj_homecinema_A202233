<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_makeorder_a202233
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.grd_product = New System.Windows.Forms.DataGridView()
        Me.pic_product = New System.Windows.Forms.PictureBox()
        Me.lbl_orderid = New System.Windows.Forms.Label()
        Me.txt_orderid = New System.Windows.Forms.TextBox()
        Me.lbl_date = New System.Windows.Forms.Label()
        Me.txt_date = New System.Windows.Forms.TextBox()
        Me.lbl_customerid = New System.Windows.Forms.Label()
        Me.lbl_staffid = New System.Windows.Forms.Label()
        Me.cb_customerid = New System.Windows.Forms.ComboBox()
        Me.cb_staffid = New System.Windows.Forms.ComboBox()
        Me.grd_neworder = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btn_add = New System.Windows.Forms.Button()
        Me.btn_confirm = New System.Windows.Forms.Button()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.nud_quantity = New System.Windows.Forms.NumericUpDown()
        Me.lbl_total = New System.Windows.Forms.Label()
        Me.txt_total = New System.Windows.Forms.TextBox()
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_neworder, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_quantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(38, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(180, 36)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Make Order"
        '
        'grd_product
        '
        Me.grd_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_product.Location = New System.Drawing.Point(44, 58)
        Me.grd_product.Name = "grd_product"
        Me.grd_product.RowHeadersWidth = 51
        Me.grd_product.RowTemplate.Height = 24
        Me.grd_product.Size = New System.Drawing.Size(596, 128)
        Me.grd_product.TabIndex = 2
        '
        'pic_product
        '
        Me.pic_product.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_product.Location = New System.Drawing.Point(646, 58)
        Me.pic_product.Name = "pic_product"
        Me.pic_product.Size = New System.Drawing.Size(120, 128)
        Me.pic_product.TabIndex = 1
        Me.pic_product.TabStop = False
        '
        'lbl_orderid
        '
        Me.lbl_orderid.AutoSize = True
        Me.lbl_orderid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_orderid.Location = New System.Drawing.Point(113, 214)
        Me.lbl_orderid.Name = "lbl_orderid"
        Me.lbl_orderid.Size = New System.Drawing.Size(88, 20)
        Me.lbl_orderid.TabIndex = 3
        Me.lbl_orderid.Text = "Order ID:"
        '
        'txt_orderid
        '
        Me.txt_orderid.Location = New System.Drawing.Point(208, 211)
        Me.txt_orderid.Name = "txt_orderid"
        Me.txt_orderid.Size = New System.Drawing.Size(100, 22)
        Me.txt_orderid.TabIndex = 4
        '
        'lbl_date
        '
        Me.lbl_date.AutoSize = True
        Me.lbl_date.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_date.Location = New System.Drawing.Point(113, 253)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(55, 20)
        Me.lbl_date.TabIndex = 5
        Me.lbl_date.Text = "Date:"
        '
        'txt_date
        '
        Me.txt_date.Location = New System.Drawing.Point(208, 253)
        Me.txt_date.Name = "txt_date"
        Me.txt_date.Size = New System.Drawing.Size(100, 22)
        Me.txt_date.TabIndex = 6
        '
        'lbl_customerid
        '
        Me.lbl_customerid.AutoSize = True
        Me.lbl_customerid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_customerid.Location = New System.Drawing.Point(411, 214)
        Me.lbl_customerid.Name = "lbl_customerid"
        Me.lbl_customerid.Size = New System.Drawing.Size(121, 20)
        Me.lbl_customerid.TabIndex = 7
        Me.lbl_customerid.Text = "Customer ID:"
        '
        'lbl_staffid
        '
        Me.lbl_staffid.AutoSize = True
        Me.lbl_staffid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_staffid.Location = New System.Drawing.Point(411, 253)
        Me.lbl_staffid.Name = "lbl_staffid"
        Me.lbl_staffid.Size = New System.Drawing.Size(80, 20)
        Me.lbl_staffid.TabIndex = 8
        Me.lbl_staffid.Text = "Staff ID:"
        '
        'cb_customerid
        '
        Me.cb_customerid.FormattingEnabled = True
        Me.cb_customerid.Location = New System.Drawing.Point(548, 211)
        Me.cb_customerid.Name = "cb_customerid"
        Me.cb_customerid.Size = New System.Drawing.Size(121, 24)
        Me.cb_customerid.TabIndex = 11
        '
        'cb_staffid
        '
        Me.cb_staffid.FormattingEnabled = True
        Me.cb_staffid.Location = New System.Drawing.Point(548, 253)
        Me.cb_staffid.Name = "cb_staffid"
        Me.cb_staffid.Size = New System.Drawing.Size(121, 24)
        Me.cb_staffid.TabIndex = 12
        '
        'grd_neworder
        '
        Me.grd_neworder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_neworder.Location = New System.Drawing.Point(44, 294)
        Me.grd_neworder.Name = "grd_neworder"
        Me.grd_neworder.RowHeadersWidth = 51
        Me.grd_neworder.RowTemplate.Height = 24
        Me.grd_neworder.Size = New System.Drawing.Size(697, 80)
        Me.grd_neworder.TabIndex = 13
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(40, 387)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(144, 20)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Select Quantity:"
        '
        'btn_add
        '
        Me.btn_add.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn_add.Location = New System.Drawing.Point(557, 384)
        Me.btn_add.Name = "btn_add"
        Me.btn_add.Size = New System.Drawing.Size(102, 23)
        Me.btn_add.TabIndex = 16
        Me.btn_add.Text = "ADD"
        Me.btn_add.UseVisualStyleBackColor = False
        '
        'btn_confirm
        '
        Me.btn_confirm.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn_confirm.Location = New System.Drawing.Point(557, 413)
        Me.btn_confirm.Name = "btn_confirm"
        Me.btn_confirm.Size = New System.Drawing.Size(102, 23)
        Me.btn_confirm.TabIndex = 17
        Me.btn_confirm.Text = "CONFIRM"
        Me.btn_confirm.UseVisualStyleBackColor = False
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Orange
        Me.btn_back.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(677, 409)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(111, 29)
        Me.btn_back.TabIndex = 18
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'nud_quantity
        '
        Me.nud_quantity.Location = New System.Drawing.Point(206, 387)
        Me.nud_quantity.Name = "nud_quantity"
        Me.nud_quantity.Size = New System.Drawing.Size(67, 22)
        Me.nud_quantity.TabIndex = 19
        '
        'lbl_total
        '
        Me.lbl_total.AutoSize = True
        Me.lbl_total.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_total.Location = New System.Drawing.Point(279, 389)
        Me.lbl_total.Name = "lbl_total"
        Me.lbl_total.Size = New System.Drawing.Size(91, 20)
        Me.lbl_total.TabIndex = 20
        Me.lbl_total.Text = "Total: RM"
        '
        'txt_total
        '
        Me.txt_total.Location = New System.Drawing.Point(385, 387)
        Me.txt_total.Name = "txt_total"
        Me.txt_total.Size = New System.Drawing.Size(121, 22)
        Me.txt_total.TabIndex = 21
        '
        'frm_makeorder_a202233
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txt_total)
        Me.Controls.Add(Me.lbl_total)
        Me.Controls.Add(Me.nud_quantity)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.btn_confirm)
        Me.Controls.Add(Me.btn_add)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.grd_neworder)
        Me.Controls.Add(Me.cb_staffid)
        Me.Controls.Add(Me.cb_customerid)
        Me.Controls.Add(Me.lbl_staffid)
        Me.Controls.Add(Me.lbl_customerid)
        Me.Controls.Add(Me.txt_date)
        Me.Controls.Add(Me.lbl_date)
        Me.Controls.Add(Me.txt_orderid)
        Me.Controls.Add(Me.lbl_orderid)
        Me.Controls.Add(Me.grd_product)
        Me.Controls.Add(Me.pic_product)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frm_makeorder_a202233"
        Me.Text = "frm_makeorder_a202233"
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_neworder, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_quantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents pic_product As PictureBox
    Friend WithEvents grd_product As DataGridView
    Friend WithEvents lbl_orderid As Label
    Friend WithEvents txt_orderid As TextBox
    Friend WithEvents lbl_date As Label
    Friend WithEvents txt_date As TextBox
    Friend WithEvents lbl_customerid As Label
    Friend WithEvents lbl_staffid As Label
    Friend WithEvents cb_customerid As ComboBox
    Friend WithEvents cb_staffid As ComboBox
    Friend WithEvents grd_neworder As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_add As Button
    Friend WithEvents btn_confirm As Button
    Friend WithEvents btn_back As Button
    Friend WithEvents nud_quantity As NumericUpDown
    Friend WithEvents lbl_total As Label
    Friend WithEvents txt_total As TextBox
End Class
