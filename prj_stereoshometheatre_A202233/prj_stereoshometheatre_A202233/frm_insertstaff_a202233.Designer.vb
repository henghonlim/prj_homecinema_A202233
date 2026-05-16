<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_insertstaff_a202233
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
        Dim lbl_title As System.Windows.Forms.Label
        Me.btn_back = New System.Windows.Forms.Button()
        Me.btn_insert = New System.Windows.Forms.Button()
        Me.grd_staff = New System.Windows.Forms.DataGridView()
        Me.lbl_email = New System.Windows.Forms.Label()
        Me.lbl_staffphoneno = New System.Windows.Forms.Label()
        Me.lbl_staffname = New System.Windows.Forms.Label()
        Me.lbl_staffid = New System.Windows.Forms.Label()
        Me.txt_email = New System.Windows.Forms.TextBox()
        Me.txt_phoneno = New System.Windows.Forms.TextBox()
        Me.txt_staffname = New System.Windows.Forms.TextBox()
        Me.txt_staffid = New System.Windows.Forms.TextBox()
        lbl_title = New System.Windows.Forms.Label()
        CType(Me.grd_staff, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Orange
        Me.btn_back.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(667, 397)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(111, 29)
        Me.btn_back.TabIndex = 11
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'btn_insert
        '
        Me.btn_insert.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_insert.Font = New System.Drawing.Font("Arial Rounded MT Bold", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_insert.Location = New System.Drawing.Point(63, 397)
        Me.btn_insert.Name = "btn_insert"
        Me.btn_insert.Size = New System.Drawing.Size(111, 29)
        Me.btn_insert.TabIndex = 24
        Me.btn_insert.Text = "INSERT"
        Me.btn_insert.UseVisualStyleBackColor = False
        '
        'grd_staff
        '
        Me.grd_staff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_staff.Location = New System.Drawing.Point(63, 55)
        Me.grd_staff.Name = "grd_staff"
        Me.grd_staff.RowHeadersWidth = 51
        Me.grd_staff.RowTemplate.Height = 24
        Me.grd_staff.Size = New System.Drawing.Size(393, 322)
        Me.grd_staff.TabIndex = 23
        '
        'lbl_title
        '
        lbl_title.AutoSize = True
        lbl_title.BackColor = System.Drawing.SystemColors.ButtonHighlight
        lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        lbl_title.Location = New System.Drawing.Point(60, 17)
        lbl_title.Name = "lbl_title"
        lbl_title.Size = New System.Drawing.Size(149, 23)
        lbl_title.TabIndex = 22
        lbl_title.Text = "Add New Staff"
        '
        'lbl_email
        '
        Me.lbl_email.AutoSize = True
        Me.lbl_email.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_email.Location = New System.Drawing.Point(629, 259)
        Me.lbl_email.Name = "lbl_email"
        Me.lbl_email.Size = New System.Drawing.Size(52, 22)
        Me.lbl_email.TabIndex = 35
        Me.lbl_email.Text = "Email:"
        '
        'lbl_staffphoneno
        '
        Me.lbl_staffphoneno.AutoSize = True
        Me.lbl_staffphoneno.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_staffphoneno.Location = New System.Drawing.Point(483, 259)
        Me.lbl_staffphoneno.Name = "lbl_staffphoneno"
        Me.lbl_staffphoneno.Size = New System.Drawing.Size(82, 22)
        Me.lbl_staffphoneno.TabIndex = 34
        Me.lbl_staffphoneno.Text = "Phone No:"
        '
        'lbl_staffname
        '
        Me.lbl_staffname.AutoSize = True
        Me.lbl_staffname.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_staffname.Location = New System.Drawing.Point(629, 125)
        Me.lbl_staffname.Name = "lbl_staffname"
        Me.lbl_staffname.Size = New System.Drawing.Size(89, 22)
        Me.lbl_staffname.TabIndex = 33
        Me.lbl_staffname.Text = "Staff Name:"
        '
        'lbl_staffid
        '
        Me.lbl_staffid.AutoSize = True
        Me.lbl_staffid.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_staffid.Location = New System.Drawing.Point(483, 125)
        Me.lbl_staffid.Name = "lbl_staffid"
        Me.lbl_staffid.Size = New System.Drawing.Size(65, 22)
        Me.lbl_staffid.TabIndex = 32
        Me.lbl_staffid.Text = "Staff ID:"
        '
        'txt_email
        '
        Me.txt_email.Location = New System.Drawing.Point(632, 283)
        Me.txt_email.Name = "txt_email"
        Me.txt_email.Size = New System.Drawing.Size(113, 22)
        Me.txt_email.TabIndex = 31
        '
        'txt_phoneno
        '
        Me.txt_phoneno.Location = New System.Drawing.Point(486, 283)
        Me.txt_phoneno.Name = "txt_phoneno"
        Me.txt_phoneno.Size = New System.Drawing.Size(107, 22)
        Me.txt_phoneno.TabIndex = 30
        '
        'txt_staffname
        '
        Me.txt_staffname.Location = New System.Drawing.Point(632, 149)
        Me.txt_staffname.Name = "txt_staffname"
        Me.txt_staffname.Size = New System.Drawing.Size(150, 22)
        Me.txt_staffname.TabIndex = 29
        '
        'txt_staffid
        '
        Me.txt_staffid.Location = New System.Drawing.Point(486, 149)
        Me.txt_staffid.Name = "txt_staffid"
        Me.txt_staffid.Size = New System.Drawing.Size(100, 22)
        Me.txt_staffid.TabIndex = 28
        '
        'frm_insertstaff_a202233
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lbl_email)
        Me.Controls.Add(Me.lbl_staffphoneno)
        Me.Controls.Add(Me.lbl_staffname)
        Me.Controls.Add(Me.lbl_staffid)
        Me.Controls.Add(Me.txt_email)
        Me.Controls.Add(Me.txt_phoneno)
        Me.Controls.Add(Me.txt_staffname)
        Me.Controls.Add(Me.txt_staffid)
        Me.Controls.Add(Me.btn_insert)
        Me.Controls.Add(Me.grd_staff)
        Me.Controls.Add(lbl_title)
        Me.Controls.Add(Me.btn_back)
        Me.Name = "frm_insertstaff_a202233"
        Me.Text = "frm_insertstaff_a202233"
        CType(Me.grd_staff, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_back As Button
    Friend WithEvents btn_insert As Button
    Friend WithEvents grd_staff As DataGridView
    Friend WithEvents lbl_email As Label
    Friend WithEvents lbl_staffphoneno As Label
    Friend WithEvents lbl_staffname As Label
    Friend WithEvents lbl_staffid As Label
    Friend WithEvents txt_email As TextBox
    Friend WithEvents txt_phoneno As TextBox
    Friend WithEvents txt_staffname As TextBox
    Friend WithEvents txt_staffid As TextBox
End Class
