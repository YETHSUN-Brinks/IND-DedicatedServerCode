<%@ Page Language="VB" AutoEventWireup="false" CodeFile="EmployeeDeleteReason.aspx.vb"
    Inherits="management_branch_bemp_EmployeeDeleteReason" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   <%-- <script type="text/javascript">
        window.onunload = refreshParent;
        function refreshParent() {
            window.opener.location.reload();
        }
    </script>--%>
    <script type="text/javascript">
        function Close() {
            window.close();
            return true;
        }
    </script>
   
    <script type="text/javascript">
        function RefreshParent() {
            if (window.opener != null && !window.opener.closed) {
                window.opener.location.reload();
                window.close();
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td style="width: 20%">
                    <asp:Label ID="lblReason" runat="server" Text="Reason"></asp:Label>
                    <span style="color: red; font-size: larger">*</span>
                </td>
                <td style="width: 80%">
                    <asp:TextBox ID="txtReason" TextMode="MultiLine" runat="server" Width="300px" Height="60px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btnDelete" runat="server" Width="120px" Text="Submit" />
                    <%--<asp:Button ID="btnCancel" runat="server" Width="120px" OnClientClick="Close();"
                        Text="Cancel" />--%>
                          <asp:Button ID="btnCancel" runat="server" Width="120px" OnClientClick="Close();"
                        Text="Cancel" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
