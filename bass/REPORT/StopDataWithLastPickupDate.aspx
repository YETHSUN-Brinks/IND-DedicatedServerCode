<%@ page language="VB" autoeventwireup="false" codefile="StopDataWithLastPickupDate.aspx.vb" inherits="REPORT_StopDataWithLastPickupDate" %>

<!DOCTYPE html>
<%@ register assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:scriptmanager id="ScriptManager1" runat="server">
        </asp:scriptmanager>
            <table width="100%">
                <tr>
                    <td width="100%">
                        <rsweb:reportviewer id="ReportViewer1" runat="server" width="1000" height="650"
                            processingmode="Remote" zoommode="Percent">
                </rsweb:reportviewer>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
