<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_vieworder_a202233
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
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.lbl_staffid = New System.Windows.Forms.Label()
        Me.lbl_customerid = New System.Windows.Forms.Label()
        Me.txt_date = New System.Windows.Forms.TextBox()
        Me.lbl_date = New System.Windows.Forms.Label()
        Me.lbl_orderid = New System.Windows.Forms.Label()
        Me.txt_staffid = New System.Windows.Forms.TextBox()
        Me.txt_customerid = New System.Windows.Forms.TextBox()
        Me.grd_orderdetails = New System.Windows.Forms.DataGridView()
        Me.txt_total = New System.Windows.Forms.TextBox()
        Me.lbl_total = New System.Windows.Forms.Label()
        Me.cb_orderid = New System.Windows.Forms.ComboBox()
        Me.btn_back = New System.Windows.Forms.Button()
        CType(Me.grd_orderdetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(48, 32)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(121, 23)
        Me.lbl_title.TabIndex = 3
        Me.lbl_title.Text = "View Order"
        '
        'lbl_staffid
        '
        Me.lbl_staffid.AutoSize = True
        Me.lbl_staffid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_staffid.Location = New System.Drawing.Point(412, 166)
        Me.lbl_staffid.Name = "lbl_staffid"
        Me.lbl_staffid.Size = New System.Drawing.Size(80, 20)
        Me.lbl_staffid.TabIndex = 18
        Me.lbl_staffid.Text = "Staff ID:"
        '
        'lbl_customerid
        '
        Me.lbl_customerid.AutoSize = True
        Me.lbl_customerid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_customerid.Location = New System.Drawing.Point(412, 127)
        Me.lbl_customerid.Name = "lbl_customerid"
        Me.lbl_customerid.Size = New System.Drawing.Size(121, 20)
        Me.lbl_customerid.TabIndex = 17
        Me.lbl_customerid.Text = "Customer ID:"
        '
        'txt_date
        '
        Me.txt_date.Location = New System.Drawing.Point(209, 166)
        Me.txt_date.Name = "txt_date"
        Me.txt_date.Size = New System.Drawing.Size(100, 22)
        Me.txt_date.TabIndex = 16
        '
        'lbl_date
        '
        Me.lbl_date.AutoSize = True
        Me.lbl_date.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_date.Location = New System.Drawing.Point(114, 166)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(55, 20)
        Me.lbl_date.TabIndex = 15
        Me.lbl_date.Text = "Date:"
        '
        'lbl_orderid
        '
        Me.lbl_orderid.AutoSize = True
        Me.lbl_orderid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_orderid.Location = New System.Drawing.Point(114, 127)
        Me.lbl_orderid.Name = "lbl_orderid"
        Me.lbl_orderid.Size = New System.Drawing.Size(88, 20)
        Me.lbl_orderid.TabIndex = 13
        Me.lbl_orderid.Text = "Order ID:"
        '
        'txt_staffid
        '
        Me.txt_staffid.Location = New System.Drawing.Point(553, 166)
        Me.txt_staffid.Name = "txt_staffid"
        Me.txt_staffid.Size = New System.Drawing.Size(100, 22)
        Me.txt_staffid.TabIndex = 20
        '
        'txt_customerid
        '
        Me.txt_customerid.Location = New System.Drawing.Point(553, 124)
        Me.txt_customerid.Name = "txt_customerid"
        Me.txt_customerid.Size = New System.Drawing.Size(100, 22)
        Me.txt_customerid.TabIndex = 19
        '
        'grd_orderdetails
        '
        Me.grd_orderdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_orderdetails.Location = New System.Drawing.Point(104, 241)
        Me.grd_orderdetails.Name = "grd_orderdetails"
        Me.grd_orderdetails.RowHeadersWidth = 51
        Me.grd_orderdetails.RowTemplate.Height = 24
        Me.grd_orderdetails.Size = New System.Drawing.Size(596, 128)
        Me.grd_orderdetails.TabIndex = 21
        '
        'txt_total
        '
        Me.txt_total.Location = New System.Drawing.Point(391, 391)
        Me.txt_total.Name = "txt_total"
        Me.txt_total.Size = New System.Drawing.Size(121, 22)
        Me.txt_total.TabIndex = 23
        '
        'lbl_total
        '
        Me.lbl_total.AutoSize = True
        Me.lbl_total.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_total.Location = New System.Drawing.Point(285, 393)
        Me.lbl_total.Name = "lbl_total"
        Me.lbl_total.Size = New System.Drawing.Size(91, 20)
        Me.lbl_total.TabIndex = 22
        Me.lbl_total.Text = "Total: RM"
        '
        'cb_orderid
        '
        Me.cb_orderid.FormattingEnabled = True
        Me.cb_orderid.Location = New System.Drawing.Point(209, 124)
        Me.cb_orderid.Name = "cb_orderid"
        Me.cb_orderid.Size = New System.Drawing.Size(121, 24)
        Me.cb_orderid.TabIndex = 24
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Orange
        Me.btn_back.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(666, 409)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(111, 29)
        Me.btn_back.TabIndex = 25
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'frm_vieworder_a202233
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.cb_orderid)
        Me.Controls.Add(Me.txt_total)
        Me.Controls.Add(Me.lbl_total)
        Me.Controls.Add(Me.grd_orderdetails)
        Me.Controls.Add(Me.txt_staffid)
        Me.Controls.Add(Me.txt_customerid)
        Me.Controls.Add(Me.lbl_staffid)
        Me.Controls.Add(Me.lbl_customerid)
        Me.Controls.Add(Me.txt_date)
        Me.Controls.Add(Me.lbl_date)
        Me.Controls.Add(Me.lbl_orderid)
        Me.Controls.Add(Me.lbl_title)
        Me.Name = "frm_vieworder_a202233"
        Me.Text = "frm_vieworder_a202233"
        CType(Me.grd_orderdetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl_title As Label
    Friend WithEvents lbl_staffid As Label
    Friend WithEvents lbl_customerid As Label
    Friend WithEvents txt_date As TextBox
    Friend WithEvents lbl_date As Label
    Friend WithEvents lbl_orderid As Label
    Friend WithEvents txt_staffid As TextBox
    Friend WithEvents txt_customerid As TextBox
    Friend WithEvents grd_orderdetails As DataGridView
    Friend WithEvents txt_total As TextBox
    Friend WithEvents lbl_total As Label
    Friend WithEvents cb_orderid As ComboBox
    Friend WithEvents btn_back As Button
End Class
