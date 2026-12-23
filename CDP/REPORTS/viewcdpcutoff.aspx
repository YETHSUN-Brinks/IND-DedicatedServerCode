<%@ Page Language="VB" AutoEventWireup="false" CodeFile="viewcdpcutoff.aspx.vb" Inherits="REPORTS_viewcdpcutoff" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Cut Off Time Report</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <CR:CrystalReportViewer ID="CRVcutoff" runat="server"  AutoDataBind="true" DisplayGroupTree="False"
            DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" Height="50px" SeparatePages="False" Width="350px" />

    </div>
    </form>
</body>
</html>
