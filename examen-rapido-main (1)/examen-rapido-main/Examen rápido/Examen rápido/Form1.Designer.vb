<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.tuno = New System.Windows.Forms.Label()
        Me.acti = New System.Windows.Forms.Button()
        Me.rese = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 11)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(281, 54)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Cronometro"
        '
        'Timer1
        '
        Me.Timer1.Interval = 10
        '
        'tuno
        '
        Me.tuno.AutoSize = True
        Me.tuno.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tuno.Location = New System.Drawing.Point(88, 87)
        Me.tuno.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.tuno.Name = "tuno"
        Me.tuno.Size = New System.Drawing.Size(155, 32)
        Me.tuno.TabIndex = 1
        Me.tuno.Text = "00 : 00 : 00"
        '
        'acti
        '
        Me.acti.Location = New System.Drawing.Point(47, 144)
        Me.acti.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.acti.Name = "acti"
        Me.acti.Size = New System.Drawing.Size(100, 28)
        Me.acti.TabIndex = 2
        Me.acti.Text = "Start"
        Me.acti.UseVisualStyleBackColor = True
        '
        'rese
        '
        Me.rese.Location = New System.Drawing.Point(192, 144)
        Me.rese.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.rese.Name = "rese"
        Me.rese.Size = New System.Drawing.Size(100, 28)
        Me.rese.TabIndex = 3
        Me.rese.Text = "Reset"
        Me.rese.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(344, 554)
        Me.Controls.Add(Me.rese)
        Me.Controls.Add(Me.acti)
        Me.Controls.Add(Me.tuno)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents tuno As Label
    Friend WithEvents acti As Button
    Friend WithEvents rese As Button
End Class
