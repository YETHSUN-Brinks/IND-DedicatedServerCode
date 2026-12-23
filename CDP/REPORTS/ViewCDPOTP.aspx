<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewCDPOTP.aspx.vb" Inherits="REPORTS_ViewCDPOTP" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>    
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Branch Wise Customer Report</title>
</head>
<body>
    <form id="form1" runat="server">
   <%-- <div>
        <CR:CrystalReportViewer ID="CRVcustdetail" runat="server"  AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" Height="50px" SeparatePages="False" Width="350px" />
    </div>--%>
    
    <table width="100%">
        <tr>
            <td width="100%">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="650"
                    ProcessingMode="Remote" ZoomMode="Percent">
                </rsweb:ReportViewer>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>




<%--<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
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
    <div>
        &nbsp;&nbsp;&nbsp;
        <CR:CrystalReportViewer ID="crviewer" runat="server" AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" />
    </div>
    </form>
</body>
</html>--%>

