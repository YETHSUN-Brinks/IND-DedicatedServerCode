<%@ Page Language="VB" AutoEventWireup="false" CodeFile="agencyatmallocation.aspx.vb"
    Inherits="management_agency_agencyatmallocation" %>

<%@ Register Assembly="System.Web.Silverlight" Namespace="System.Web.UI.SilverlightControls"
    TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>AGENCY ATM ALLOCATION DE-ALLOCATION</title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%">
        <tr>
            <td align="center">
                <asp:Silverlight ID="SlHost" runat="server" Width="100%" Height="790px" Style="overflow: auto;"
                    Source="~/ClientBin/AgencyModule/AgencyModule.xap">
                </asp:Silverlight>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
