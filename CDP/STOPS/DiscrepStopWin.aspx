<%@ Page Language="VB" AutoEventWireup="false" CodeFile="DiscrepStopWin.aspx.vb" Inherits="STOPS_DiscrepStopWin" %>
<%@ Register TagPrefix="DisStop" TagName="STOP" Src="~/UserControls/DiscrepancySTOPDataEntry.ascx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>Stop Discrepancy Add/Edit</title>
</head>
<body topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
    <div>
  
     <table width="100%" cellspacing="0" cellpadding="0" >
     <tr>
        <td valign=top >
            <DisStop:STOP ID="discrepstopid"  runat="server" />
        </td>
     </tr>     
     </table>
    
    </div>
    </form>
</body>
</html>
