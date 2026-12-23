<%@ Page Language="VB" AutoEventWireup="false" CodeFile="cdpemailview.aspx.vb" Inherits="REPORTS_cdpemailview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Branch wise summary Reports</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <CR:CrystalReportViewer ID="CRVbrsum" runat="server"  AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" Height="50px" SeparatePages="False" Width="350px" />

    </div>
    </form>
</body>
</html>
