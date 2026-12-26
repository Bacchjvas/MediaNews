Public Class SiteMaster
    Inherits MasterPage
    Protected Sub SiteMaster_PreRender(ByVal sender As Object, ByVal e As EventArgs) Handles Me.PreRender
        Page.Title = Page.Title & " | MediaNews"
    End Sub

    Protected Function CurrentCategory(ByVal key As String) As String
        Dim path As String = Request.AppRelativeCurrentExecutionFilePath
        If key = "" Then Return If(String.Equals(path, "~/Default.aspx", StringComparison.OrdinalIgnoreCase), "page", "false")
        If Not String.Equals(path, "~/Category.aspx", StringComparison.OrdinalIgnoreCase) Then Return "false"
        Return If(String.Equals(Request.QueryString("key"), key, StringComparison.OrdinalIgnoreCase), "page", "false")
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CategoriesRepeater.DataSource = NewsRepository.GetCategories()
        CategoriesRepeater.DataBind()
    End Sub
End Class
