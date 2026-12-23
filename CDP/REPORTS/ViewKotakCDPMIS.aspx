<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewKotakCDPMIS.aspx.vb" Inherits="REPORTS_ViewKotakCDPMIS" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table class="tan-border" cellspacing="1" cellpadding="1" style = "height:100%" width="100%" border="1" >
        <tr >
            <td >
                <rsweb:ReportViewer ID="MyReportViewer" runat="server" Height="400"
                    Width="100%"  ProcessingMode="Remote"  ZoomMode="Percent" >
                </rsweb:ReportViewer>
            </td>
        </tr>
        <tr>
        </table>
    </div>
    </form>
</body>
</html>
