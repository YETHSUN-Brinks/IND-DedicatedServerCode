<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewCDPMISSum.aspx.vb" Inherits="ViewCDPMIS" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css"
        rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <%-- <div>
        &nbsp;&nbsp;&nbsp;
        <CR:CrystalReportViewer ID="crviewer" runat="server"  DisplayGroupTree="False" EnableDrillDown="false" Height="50px" Width="350px" 
            DisplayToolbar="False"  EnableToolTips="False" HyperlinkTarget="False" SeparatePages="False" />
    </div>--%>
    <table width="100%" height="600px">
        <tr>
            <td>
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px"
                    ProcessingMode="Remote" ZoomMode="Percent">
                </rsweb:ReportViewer>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
