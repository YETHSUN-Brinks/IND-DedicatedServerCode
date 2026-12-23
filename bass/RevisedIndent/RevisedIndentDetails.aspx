<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RevisedIndentDetails.aspx.vb"
    Inherits="RevisedIndent_RevisedIndentDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function Close() {
            window.close();
            return true;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label1" runat="server" Visible="false" Font-Bold="true" Style="margin-left: 10px;margin-top: 50px;" Text="Bill To Customer :"></asp:Label>
        <asp:Label ID="lblBilltocustomer" runat="server" Text=""></asp:Label>
        <asp:Label ID="Label2" runat="server" Visible="false" Font-Bold="true" Text="Customer Name :"></asp:Label>
        <asp:Label ID="lblCustomername" runat="server" Text=""></asp:Label>
        <asp:Label ID="Label3" runat="server" Visible="false" Font-Bold="true" Text="Customer Atm Number :"></asp:Label>
        <asp:Label ID="lblCustomerAtmnumber" runat="server" Text=""></asp:Label>
        <asp:Label ID="Label4" runat="server" Visible="false" Font-Bold="true" Text="Branch Name :"></asp:Label>
        <asp:Label ID="lblBrachname" runat="server" Text=""></asp:Label><br />
        <asp:Label ID="lblMsg" runat="server" Text="" Style="margin-left: 330px"></asp:Label>
        <asp:GridView ID="gvDetailsIndent" Width="95%" Style="margin-left: 10px; margin-top: 10px;margin-right: 10px;" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:TemplateField HeaderText="SR.No">
                    <ItemTemplate>
                        <%# Container.DataItemIndex + 1 %>
                    </ItemTemplate>
                    <ItemStyle Width="2%" />
                </asp:TemplateField>
                <asp:BoundField DataField="TotalfirstIndent" HeaderText="Total First Amount" />
                <asp:BoundField DataField="firstDeno50" HeaderText="First 50" />
                <asp:BoundField DataField="firstDeno100" HeaderText="First 100" />
                <asp:BoundField DataField="firstDeno200" HeaderText="First 200" />
                <asp:BoundField DataField="firstDeno500" HeaderText="First 500" />
                <asp:BoundField DataField="firstDeno1000" HeaderText="First 1000" />
                <asp:BoundField DataField="firstDeno2000" HeaderText="First 2000" />
                <asp:BoundField DataField="TotalFinalIndent" HeaderText="Total Final Amount" />
                <asp:BoundField DataField="FinalDeno50" HeaderText="Final 50" />
                <asp:BoundField DataField="FinalDeno100" HeaderText="Final 100" />
                <asp:BoundField DataField="FinalDeno200" HeaderText="Final 200" />
                <asp:BoundField DataField="FinalDeno500" HeaderText="Final 500" />
                <asp:BoundField DataField="FinalDeno1000" HeaderText="Final 1000" />
                <asp:BoundField DataField="FinalDeno2000" HeaderText="Final 2000" />
                <asp:BoundField DataField="addedon" HeaderText="Modified On" />
                <asp:BoundField DataField="addedby" HeaderText="Modified by" />
                <asp:BoundField DataField="replenishmenttype" HeaderText="Replenishment Type" />
                <asp:BoundField DataField="uploadedby" HeaderText="Uploaded By" />
                <%--<asp:BoundField DataField="remarks" HeaderText="Remarks" />--%>
            </Columns>
        </asp:GridView>
        <br />
        <asp:Button ID="btnCancel" Width="80px" Style="margin-left: 350px" runat="server"
            Text="OK" OnClientClick="Close();" />
    </div>
    </form>
</body>
</html>
