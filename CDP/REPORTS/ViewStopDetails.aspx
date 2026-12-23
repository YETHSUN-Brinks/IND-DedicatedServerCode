<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewStopDetails.aspx.vb" Inherits="REPORTS_ViewStopDetails" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <%--<div>
        <asp:Button ID="btnstopdetail" runat="server" Text="Back To StopDetailReport" />
    </div>--%>
    <div>
        <rsweb:reportviewer runat="server" ID="ReportViewer1" Width="100%" Height="650"
                    ProcessingMode="Remote" ZoomMode="Percent">
        </rsweb:reportviewer>
    </div>
    </form>
</body>
</html>
