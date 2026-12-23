<%@ Page Language="VB" AutoEventWireup="false" CodeFile="IndentDetails.aspx.vb" Inherits="Indent_IndentDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type ="text/javascript"  >
        function Close() {
            window.close();
            return true;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label1" runat="server" Visible ="false" Font-Bold="true" Style="margin-left: 10px;
            margin-top: 50px;" Text="Bill To Customer :"></asp:Label>
        <asp:Label ID="lblBilltocustomer" runat="server" Text=""></asp:Label>
        <asp:Label ID="Label2" runat="server" Visible ="false" Font-Bold="true" Text="Customer Name :"></asp:Label>
        <asp:Label ID="lblCustomername" runat="server" Text=""></asp:Label>
        <asp:Label ID="Label3" runat="server" Visible ="false" Font-Bold="true" Text="Customer Atm Number :"></asp:Label>
        <asp:Label ID="lblCustomerAtmnumber" runat="server" Text=""></asp:Label>
        <asp:Label ID="Label4" runat="server" Visible ="false" Font-Bold="true" Text="Branch Name :"></asp:Label>
        <asp:Label ID="lblBrachname" runat="server" Text=""></asp:Label><br />
        <asp:Label ID ="lblMsg" runat="server" Text="" style="margin-left:330px"></asp:Label>
        <asp:GridView ID="gvDetailsIndent" Width="95%" Style="margin-left: 10px; margin-top: 10px; margin-right :10px;"
            runat="server" AutoGenerateColumns="false">
            <Columns>
            <asp:TemplateField>
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
                <ItemStyle Width="2%" />        
            </asp:TemplateField>
                <asp:BoundField DataField="requestedamount" HeaderText="Req Amount" />
                <asp:BoundField DataField="replenishmenttype" HeaderText="Replenishment Type" />
                <asp:BoundField DataField="addedon" HeaderText="Modified On" />
                <asp:BoundField DataField="added_by" HeaderText="Modified by" />
                <asp:BoundField DataField="uploadedby" HeaderText="Uploaded By" />
                <asp:BoundField DataField="remarks" HeaderText="Remarks" />
            </Columns>
        </asp:GridView>
        <br />
        <asp:Button ID="btnCancel" Width="80px" style="margin-left:350px" runat="server" Text="OK" OnClientClick="Close();" />
    </div>
    </form>
</body>
</html>
