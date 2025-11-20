Imports Microsoft.Web.WebView2.Core

Public Class Form1

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ToolStripStatusLabel1.Text = "Inicializando navegador..."

        Try
            Await WebView22.EnsureCoreWebView2Async()
            ToolStripStatusLabel1.Text = "Listo"
            WebView22.CoreWebView2.Navigate("https://www.google.com")

            AddHandler WebView22.CoreWebView2.NavigationStarting, AddressOf NavegacionIniciando
            AddHandler WebView22.CoreWebView2.NavigationCompleted, AddressOf NavegacionCompleta

        Catch ex As Exception
            MessageBox.Show("Error iniciando navegador: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function NormalizarUrl(url As String) As String
        url = url.Trim()

        If url = "" Then Return ""

        If Not url.Contains(".") AndAlso Not url.StartsWith("http") Then
            url &= ".com"
        End If

        If Not url.StartsWith("http://") AndAlso Not url.StartsWith("https://") Then
            url = "https://" & url
        End If

        Return url
    End Function

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If WebView22.CanGoBack Then
            WebView22.GoBack()
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        If WebView22.CanGoForward Then
            WebView22.GoForward()
        End If
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        WebView22.Reload()
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        WebView22.CoreWebView2.Navigate("https://www.google.com")
    End Sub

    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs) Handles ToolStripButton5.Click
        Dim url As String = NormalizarUrl(ToolStripTextBox1.Text)

        If WebView22.CoreWebView2 IsNot Nothing Then
            WebView22.CoreWebView2.Navigate(url)
        End If
    End Sub

    Private Sub NavegacionIniciando(sender As Object, e As CoreWebView2NavigationStartingEventArgs)
        ToolStripStatusLabel1.Text = "Cargando..."
        ToolStripProgressBar1.Visible = True
    End Sub

    Private Sub NavegacionCompleta(sender As Object, e As CoreWebView2NavigationCompletedEventArgs)
        ToolStripProgressBar1.Visible = False

        If e.IsSuccess Then
            ToolStripStatusLabel1.Text = "Completado"
            ToolStripTextBox1.Text = WebView22.Source.AbsoluteUri
            AgregarAHistorial(WebView22.Source.AbsoluteUri)
        Else
            ToolStripStatusLabel1.Text = "Error al cargar"
            MessageBox.Show("No se pudo cargar la página. Código: " &
                            e.WebErrorStatus.ToString(),
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub AgregarAHistorial(url As String)
        If Not ToolStripComboBox1.Items.Contains(url) Then
            ToolStripComboBox1.Items.Add(url)
        End If
    End Sub

    Private Sub ToolStripComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ToolStripComboBox1.SelectedIndexChanged
        WebView22.CoreWebView2.Navigate(ToolStripComboBox1.SelectedItem.ToString())
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Control Or Keys.L
                ToolStripTextBox1.Focus()
                Return True

            Case Keys.Control Or Keys.R
                WebView22.Reload()
                Return True

            Case Keys.Alt Or Keys.Left
                ToolStripButton1.PerformClick()
                Return True

            Case Keys.Alt Or Keys.Right
                ToolStripButton2.PerformClick()
                Return True
        End Select

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub ToolStripButton7_Click(sender As Object, e As EventArgs) Handles ToolStripButton7.Click
        MessageBox.Show(
        "📘 AYUDA DEL NAVEGADOR" & vbCrLf & vbCrLf &
        "• Escribe una URL y presiona Enter o el botón Ir." & vbCrLf &
        "• Usa los botones Atrás y Adelante para navegar entre páginas." & vbCrLf &
        "• Ctrl + L = selecciona la barra de direcciones." & vbCrLf &
        "• Ctrl + R = recarga la página." & vbCrLf &
        "• Alt + ← = navegación atrás." & vbCrLf &
        "• Alt + → = navegación adelante." & vbCrLf &
        "• Usa el historial para volver a páginas previas." & vbCrLf & vbCrLf &
        "Este navegador fue diseñado siguiendo las 10 heurísticas de Nielsen.",
        "Ayuda",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    )
    End Sub
End Class
