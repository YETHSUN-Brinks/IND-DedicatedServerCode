<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewRouteSheet.aspx.vb" Inherits="Run_RS_RPT_ViewRouteSheet" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>    

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css"
        rel="stylesheet" type="text/css" />
    <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css"
        rel="stylesheet" type="text/css" />
    <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css"
        rel="stylesheet" type="text/css" />
    <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css"
        rel="stylesheet" type="text/css" />
</head>
<body>

 <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%">
        <tr>
            <td width="100%">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" width="100%" Height="650" ProcessingMode="Remote" ZoomMode="Percent" >
                </rsweb:ReportViewer>
            </td>
        </tr>
    </table>
    </form>
    
    <div style="width:100%;">
        &nbsp;&nbsp;&nbsp;
        <CR:CrystalReportViewer ID="crviewer" runat="server" EnableDatabaseLogonPrompt="false" AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" />
    </div>
   
</body>
</html>
