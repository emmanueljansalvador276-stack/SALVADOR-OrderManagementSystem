Public Class Form1
    Private txtCustomerName As Object

    Private Sub btnPlaceOrder_Click(sender As Object, e As EventArgs) Handles btnPlaceOrder.Click


        If cboBeverage.SelectedIndex = -1 Then
            MessageBox.Show("Please select a beverage.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Dim subtotal As Decimal
        Dim discountAmount As Decimal
        Dim finalTotal As Decimal
        Dim itemPrice As Decimal


        Select Case cboBeverage.SelectedItem.ToString()
            Case "Espresso: 120 PHP"
                itemPrice = 120
            Case "Latte: 150 PHP"
                itemPrice = 150
            Case "Cappuccino: 160 PHP"
                itemPrice = 160
            Case "Americano: 130 PHP"
                itemPrice = 130
            Case "Mocha: 170 PHP"
                itemPrice = 170
        End Select


        Dim quantity As Integer = CInt(nudQuantity.Value)


        subtotal = itemPrice * quantity


        If chkDiscount.Checked Then
            discountAmount = subtotal * 0.1
        Else
            discountAmount = 0
        End If


        finalTotal = subtotal - discountAmount


        lblSubtotal.Text = String.Format("{0:C}", subtotal) '
        lblDiscount.Text = String.Format("{0:C}", discountAmount)
        lblFinalTotal.Text = String.Format("{0:C}", finalTotal)


        Dim customerName As String = txtCustomerName.Text
        Dim message As String = $"Order for {customerName}. Total: {String.Format("{0:C}", finalTotal)}"
        MessageBox.Show(message, "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

End Class
