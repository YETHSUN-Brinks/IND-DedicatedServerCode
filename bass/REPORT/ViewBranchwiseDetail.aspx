<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewBranchwiseDetail.aspx.vb" Inherits="REPORTS_ViewBranchwiseDetail" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>    
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Branch Wise Customer Report</title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   <%-- <div>
        <CR:CrystalReportViewer ID="CRVcustdetail" runat="server"  AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" Height="50px" SeparatePages="False" Width="350px" />
    </div>--%>
    
<%--    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td width="100%" valign="top">--%>
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="1400" Height="680"
                    ProcessingMode="Remote" ZoomMode="Percent">
                </rsweb:ReportViewer>
<%--            </td>
        </tr>
    </table>--%>
    </form>
</body>
</html>
