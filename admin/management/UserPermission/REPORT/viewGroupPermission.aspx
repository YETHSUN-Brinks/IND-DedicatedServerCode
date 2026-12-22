<%@ Page Language="VB" AutoEventWireup="false" CodeFile="viewGroupPermission.aspx.vb" Inherits="management_UserPermission_REPORT_viewGroupPermission" %>


<%@ Register Assembly="CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>&nbsp;&nbsp;&nbsp;                   
        
     <CR:CrystalReportViewer ID="CRV" runat="server" AutoDataBind="true" DisplayGroupTree="False"
          SeparatePages="False"   DisplayToolbar="False" EnableToolTips="False" HyperlinkTarget="False" EnableDrillDown="False" />
    </div>
    </form>
</body>
</html>
