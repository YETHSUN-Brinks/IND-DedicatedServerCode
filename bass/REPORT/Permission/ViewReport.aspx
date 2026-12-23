<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewReport.aspx.vb" Inherits="REPORT_Permission_ViewReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>&nbsp;&nbsp;&nbsp;       
            
    <%--<CR:CrystalReportViewer ID="CRV" runat="server"  AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" SeparatePages="True" EnableDrillDown="False" />--%>            
     <CR:CrystalReportViewer ID="CRV" runat="server" AutoDataBind="true" DisplayGroupTree="False"
          SeparatePages="False"   DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" />
    </div>
    </form>
</body>
</html>
