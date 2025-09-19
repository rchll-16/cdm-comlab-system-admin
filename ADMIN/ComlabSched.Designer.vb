<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ComlabSched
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
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ComlabSched))
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.clmnReservationId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnStudentNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnLastName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnBack = New Guna.UI2.WinForms.Guna2Button()
        Me.RadDateTimePicker1 = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.cmbTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnDisplaySched = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCancelSched = New Guna.UI2.WinForms.Guna2Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadDateTimePicker1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.TargetControl = Me
        '
        'Guna2DragControl1
        '
        Me.Guna2DragControl1.TargetControl = Me
        '
        'Guna2ControlBox2
        '
        Me.Guna2ControlBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox2.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox
        Me.Guna2ControlBox2.FillColor = System.Drawing.Color.White
        Me.Guna2ControlBox2.HoverState.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.IconColor = System.Drawing.Color.Black
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(800, 2)
        Me.Guna2ControlBox2.Name = "Guna2ControlBox2"
        Me.Guna2ControlBox2.ShadowDecoration.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.Size = New System.Drawing.Size(31, 22)
        Me.Guna2ControlBox2.TabIndex = 33
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.Black
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(831, 2)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(25, 22)
        Me.Guna2ControlBox1.TabIndex = 32
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Green
        Me.Label1.Location = New System.Drawing.Point(40, 102)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(153, 19)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "Choose Date and Time:"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AllowUserToResizeColumns = False
        Me.DataGridView1.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gold
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Gold
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Gold
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.ColumnHeadersHeight = 26
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnReservationId, Me.clmnStudentNo, Me.clmnLastName, Me.clmnFirstName, Me.Column1})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Gold
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Gold
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.GridColor = System.Drawing.Color.White
        Me.DataGridView1.Location = New System.Drawing.Point(239, 102)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(2)
        Me.DataGridView1.Name = "DataGridView1"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Gold
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Gold
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 51
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.ForestGreen
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Gold
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Gold
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.RowTemplate.ReadOnly = True
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(610, 261)
        Me.DataGridView1.TabIndex = 37
        Me.DataGridView1.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Green
        Me.DataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.ThemeStyle.AlternatingRowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Gold
        Me.DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Gold
        Me.DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.ThemeStyle.BackColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.ThemeStyle.GridColor = System.Drawing.Color.White
        Me.DataGridView1.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Raised
        Me.DataGridView1.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Gold
        Me.DataGridView1.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.DataGridView1.ThemeStyle.HeaderStyle.Height = 26
        Me.DataGridView1.ThemeStyle.ReadOnly = False
        Me.DataGridView1.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.ForestGreen
        Me.DataGridView1.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.DataGridView1.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Gold
        Me.DataGridView1.ThemeStyle.RowsStyle.Height = 24
        Me.DataGridView1.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.Gold
        Me.DataGridView1.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.ForestGreen
        '
        'clmnReservationId
        '
        Me.clmnReservationId.HeaderText = "Reservation ID"
        Me.clmnReservationId.Name = "clmnReservationId"
        '
        'clmnStudentNo
        '
        Me.clmnStudentNo.HeaderText = "Student No."
        Me.clmnStudentNo.MinimumWidth = 6
        Me.clmnStudentNo.Name = "clmnStudentNo"
        '
        'clmnLastName
        '
        Me.clmnLastName.HeaderText = "Last Name"
        Me.clmnLastName.MinimumWidth = 6
        Me.clmnLastName.Name = "clmnLastName"
        '
        'clmnFirstName
        '
        Me.clmnFirstName.HeaderText = "First Name"
        Me.clmnFirstName.Name = "clmnFirstName"
        '
        'Column1
        '
        Me.Column1.HeaderText = "PC Slot"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        '
        'btnBack
        '
        Me.btnBack.BorderColor = System.Drawing.Color.Green
        Me.btnBack.BorderRadius = 10
        Me.btnBack.BorderThickness = 2
        Me.btnBack.CheckedState.Parent = Me.btnBack
        Me.btnBack.CustomImages.Parent = Me.btnBack
        Me.btnBack.FillColor = System.Drawing.Color.White
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.Green
        Me.btnBack.HoverState.Parent = Me.btnBack
        Me.btnBack.Location = New System.Drawing.Point(16, 379)
        Me.btnBack.Margin = New System.Windows.Forms.Padding(2)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.ShadowDecoration.Parent = Me.btnBack
        Me.btnBack.Size = New System.Drawing.Size(93, 33)
        Me.btnBack.TabIndex = 38
        Me.btnBack.Text = "Back"
        '
        'RadDateTimePicker1
        '
        Me.RadDateTimePicker1.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.RadDateTimePicker1.CalendarSize = New System.Drawing.Size(290, 320)
        Me.RadDateTimePicker1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadDateTimePicker1.ForeColor = System.Drawing.Color.ForestGreen
        Me.RadDateTimePicker1.Location = New System.Drawing.Point(16, 138)
        Me.RadDateTimePicker1.MinDate = New Date(2024, 5, 24, 0, 0, 0, 0)
        Me.RadDateTimePicker1.Name = "RadDateTimePicker1"
        '
        '
        '
        Me.RadDateTimePicker1.RootElement.ControlBounds = New System.Drawing.Rectangle(0, 0, 164, 20)
        Me.RadDateTimePicker1.RootElement.StretchVertically = True
        Me.RadDateTimePicker1.Size = New System.Drawing.Size(200, 39)
        Me.RadDateTimePicker1.TabIndex = 39
        Me.RadDateTimePicker1.TabStop = False
        Me.RadDateTimePicker1.Text = "Friday, 24 May 2024"
        Me.RadDateTimePicker1.ThemeName = "Fluent"
        Me.RadDateTimePicker1.Value = New Date(2024, 5, 24, 21, 4, 20, 0)
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Font = New System.Drawing.Font("Segoe UI", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeader.ForeColor = System.Drawing.Color.Green
        Me.lblHeader.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblHeader.Location = New System.Drawing.Point(125, 40)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(606, 40)
        Me.lblHeader.TabIndex = 40
        Me.lblHeader.Text = "CDM COMPUTER  LABORATORY SCHEDULE"
        Me.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmbTime
        '
        Me.cmbTime.BackColor = System.Drawing.Color.Transparent
        Me.cmbTime.BorderColor = System.Drawing.Color.Black
        Me.cmbTime.BorderRadius = 5
        Me.cmbTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTime.FillColor = System.Drawing.Color.ForestGreen
        Me.cmbTime.FocusedColor = System.Drawing.Color.Empty
        Me.cmbTime.FocusedState.Parent = Me.cmbTime
        Me.cmbTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbTime.ForeColor = System.Drawing.Color.Gold
        Me.cmbTime.FormattingEnabled = True
        Me.cmbTime.HoverState.Parent = Me.cmbTime
        Me.cmbTime.ItemHeight = 30
        Me.cmbTime.Items.AddRange(New Object() {"Choose Time", "1:00 PM - 2:00 PM", "2:00 PM - 3:00 PM", "3:00 PM - 4:00 PM", "4:00 PM - 5:00 PM"})
        Me.cmbTime.ItemsAppearance.Parent = Me.cmbTime
        Me.cmbTime.Location = New System.Drawing.Point(16, 210)
        Me.cmbTime.Name = "cmbTime"
        Me.cmbTime.ShadowDecoration.Parent = Me.cmbTime
        Me.cmbTime.Size = New System.Drawing.Size(200, 36)
        Me.cmbTime.TabIndex = 41
        '
        'btnDisplaySched
        '
        Me.btnDisplaySched.BorderColor = System.Drawing.Color.Green
        Me.btnDisplaySched.BorderRadius = 10
        Me.btnDisplaySched.BorderThickness = 2
        Me.btnDisplaySched.CheckedState.Parent = Me.btnDisplaySched
        Me.btnDisplaySched.CustomImages.Parent = Me.btnDisplaySched
        Me.btnDisplaySched.FillColor = System.Drawing.Color.ForestGreen
        Me.btnDisplaySched.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDisplaySched.ForeColor = System.Drawing.Color.Gold
        Me.btnDisplaySched.HoverState.Parent = Me.btnDisplaySched
        Me.btnDisplaySched.Location = New System.Drawing.Point(61, 273)
        Me.btnDisplaySched.Margin = New System.Windows.Forms.Padding(2)
        Me.btnDisplaySched.Name = "btnDisplaySched"
        Me.btnDisplaySched.ShadowDecoration.Parent = Me.btnDisplaySched
        Me.btnDisplaySched.Size = New System.Drawing.Size(115, 33)
        Me.btnDisplaySched.TabIndex = 48
        Me.btnDisplaySched.Text = "Display Schedule"
        '
        'btnCancelSched
        '
        Me.btnCancelSched.BorderColor = System.Drawing.Color.Green
        Me.btnCancelSched.BorderRadius = 10
        Me.btnCancelSched.BorderThickness = 2
        Me.btnCancelSched.CheckedState.Parent = Me.btnCancelSched
        Me.btnCancelSched.CustomImages.Parent = Me.btnCancelSched
        Me.btnCancelSched.FillColor = System.Drawing.Color.ForestGreen
        Me.btnCancelSched.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancelSched.ForeColor = System.Drawing.Color.Gold
        Me.btnCancelSched.HoverState.Parent = Me.btnCancelSched
        Me.btnCancelSched.Location = New System.Drawing.Point(734, 379)
        Me.btnCancelSched.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCancelSched.Name = "btnCancelSched"
        Me.btnCancelSched.ShadowDecoration.Parent = Me.btnCancelSched
        Me.btnCancelSched.Size = New System.Drawing.Size(115, 33)
        Me.btnCancelSched.TabIndex = 49
        Me.btnCancelSched.Text = "Cancel Schedule"
        '
        'ComlabSched
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(860, 423)
        Me.Controls.Add(Me.btnCancelSched)
        Me.Controls.Add(Me.btnDisplaySched)
        Me.Controls.Add(Me.cmbTime)
        Me.Controls.Add(Me.lblHeader)
        Me.Controls.Add(Me.RadDateTimePicker1)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Guna2ControlBox2)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "ComlabSched"
        Me.Text = "ComlabSched"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadDateTimePicker1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnBack As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents RadDateTimePicker1 As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents lblHeader As Label
    Friend WithEvents cmbTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnCancelSched As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDisplaySched As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents clmnReservationId As DataGridViewTextBoxColumn
    Friend WithEvents clmnStudentNo As DataGridViewTextBoxColumn
    Friend WithEvents clmnLastName As DataGridViewTextBoxColumn
    Friend WithEvents clmnFirstName As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
End Class
