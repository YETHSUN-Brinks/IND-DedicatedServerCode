<%@ Page Language="VB" AutoEventWireup="false" CodeFile="citmodifiedreportdisplay.aspx.vb" Inherits="REPORTS_citmodifiedreportdisplay" %>


<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>CIT Modified Report</title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   <%-- <div>
        <CR:CrystalReportViewer ID="CRVcustdetail" runat="server"  AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" Height="50px" SeparatePages="False" Width="350px" />
    </div>--%>
    
    <table width="100%">
        <tr>
            <td width="100%">
                           
               <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" 
            Height="800px" ProcessingMode="Remote" Font-Names="Verdana" Font-Size="8pt" 
            InteractiveDeviceInfos="(Collection)" WaitMessageFont-Names="Verdana" 
            WaitMessageFont-Size="14pt">
             </rsweb:ReportViewer>              
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
