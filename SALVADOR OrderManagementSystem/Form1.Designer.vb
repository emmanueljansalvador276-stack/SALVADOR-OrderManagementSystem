<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblFinalTotal = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.txtCostumerName = New System.Windows.Forms.TextBox()
        Me.cboBeverage = New System.Windows.Forms.ComboBox()
        Me.nudQuantity = New System.Windows.Forms.NumericUpDown()
        Me.chkDiscount = New System.Windows.Forms.CheckBox()
        Me.btnPlaceOrder = New System.Windows.Forms.Button()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(26, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Costumer Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(26, 96)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Select a Beverage"
        '
        'lblSubtotal
        '
        Me.lblSubtotal.AutoSize = True
        Me.lblSubtotal.Location = New System.Drawing.Point(26, 300)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(46, 13)
        Me.lblSubtotal.TabIndex = 2
        Me.lblSubtotal.Text = "Subtotal"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(26, 151)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(46, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Quantity"
        '
        'lblFinalTotal
        '
        Me.lblFinalTotal.AutoSize = True
        Me.lblFinalTotal.Location = New System.Drawing.Point(26, 326)
        Me.lblFinalTotal.Name = "lblFinalTotal"
        Me.lblFinalTotal.Size = New System.Drawing.Size(56, 13)
        Me.lblFinalTotal.TabIndex = 4
        Me.lblFinalTotal.Text = "Final Total"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Location = New System.Drawing.Point(26, 313)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(49, 13)
        Me.lblDiscount.TabIndex = 5
        Me.lblDiscount.Text = "Discount"
        '
        'txtCostumerName
        '
        Me.txtCostumerName.Location = New System.Drawing.Point(127, 37)
        Me.txtCostumerName.Name = "txtCostumerName"
        Me.txtCostumerName.Size = New System.Drawing.Size(100, 20)
        Me.txtCostumerName.TabIndex = 6
        '
        'cboBeverage
        '
        Me.cboBeverage.FormattingEnabled = True
        Me.cboBeverage.Items.AddRange(New Object() {"Espresso: 120 PHP", "", "", "Latte: 150 PHP", "", "", "Cappuccino: 160 PHP", "", "", "Americano: 130 PHP", "", "", "Mocha: 170 PHP"})
        Me.cboBeverage.Location = New System.Drawing.Point(127, 93)
        Me.cboBeverage.Name = "cboBeverage"
        Me.cboBeverage.Size = New System.Drawing.Size(121, 21)
        Me.cboBeverage.TabIndex = 7
        '
        'nudQuantity
        '
        Me.nudQuantity.Location = New System.Drawing.Point(127, 144)
        Me.nudQuantity.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudQuantity.Name = "nudQuantity"
        Me.nudQuantity.Size = New System.Drawing.Size(120, 20)
        Me.nudQuantity.TabIndex = 8
        Me.nudQuantity.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'chkDiscount
        '
        Me.chkDiscount.AutoSize = True
        Me.chkDiscount.Location = New System.Drawing.Point(29, 197)
        Me.chkDiscount.Name = "chkDiscount"
        Me.chkDiscount.Size = New System.Drawing.Size(133, 17)
        Me.chkDiscount.TabIndex = 9
        Me.chkDiscount.Text = "Apply Loyalty Discount"
        Me.chkDiscount.UseVisualStyleBackColor = True
        '
        'btnPlaceOrder
        '
        Me.btnPlaceOrder.Location = New System.Drawing.Point(129, 220)
        Me.btnPlaceOrder.Name = "btnPlaceOrder"
        Me.btnPlaceOrder.Size = New System.Drawing.Size(98, 60)
        Me.btnPlaceOrder.TabIndex = 10
        Me.btnPlaceOrder.Text = "PlaceOrder"
        Me.btnPlaceOrder.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(286, 350)
        Me.Controls.Add(Me.btnPlaceOrder)
        Me.Controls.Add(Me.chkDiscount)
        Me.Controls.Add(Me.nudQuantity)
        Me.Controls.Add(Me.cboBeverage)
        Me.Controls.Add(Me.txtCostumerName)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.lblFinalTotal)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblSubtotal)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblFinalTotal As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents txtCostumerName As TextBox
    Friend WithEvents cboBeverage As ComboBox
    Friend WithEvents nudQuantity As NumericUpDown
    Friend WithEvents chkDiscount As CheckBox
    Friend WithEvents btnPlaceOrder As Button
End Class
