Public Class SiteMaster
    Inherits MasterPage
    Protected Sub SiteMaster_PreRender(ByVal sender As Object, ByVal e As EventArgs) Handles Me.PreRender
        Page.Title = Page.Title & " | MediaNews"
    End Sub

    Protected Function CurrentCategory(ByVal key As String) As String
        If Request.QueryString("id") IsNot Nothing Then Return "false"
        Dim current As String = If(Request.QueryString("category"), "")
        If key = "" AndAlso Not String.IsNullOrEmpty(Request.QueryString("q")) Then Return "false"
        Return If(String.Equals(current, key, StringComparison.OrdinalIgnoreCase), "page", "false")
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

    End Sub
End Class
