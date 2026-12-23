<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="BurialAccountMaster.aspx.vb" Inherits="BASS.BurialAccountMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <link href="../Css/Styles.css" type="text/css" rel="stylesheet" />
    <script type="text/javascript">
        function Validation() {
            var Bankname = document.getElementById("<%=txtBankName.ClientID%>").value.trim();
            var Accountnumber = document.getElementById("<%=txtAccountNumber.ClientID%>").value.trim();
            if (Bankname == "") {
                alert("Please enter bank name");
                return false;
            }
            if (Accountnumber == "") {
                alert("Please enter account number");
                return false;
            }
        }   
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table style="margin-right: 650px">
        <tr>
            <td class="smlheading" valign="top" width="10%">
                Bank Name
            </td>
            <td class="smlheading" valign="top" width="10%">
                Account Number
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="txtBank" CssClass="fr2 " Width ="180px" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:TextBox ID="txtAccount" CssClass="fr2 " Width ="180px" runat="server"></asp:TextBox>
            </td>
            <td>
            <asp:Button ID ="btnSearch" runat ="server" Text ="Search" />
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td valign="top">
                <asp:GridView ID="gvBurial" EmptyDataText="No Records Found" runat="server"
                    AutoGenerateColumns="false" CellSpacing="0" HeaderStyle-BackColor="#eeeeee" PagerStyle-Mode="NumericPages"
                    CellPadding="2" Font-Names="verdana" PageSize="25" BorderWidth="1px" BorderColor="Black" AllowSorting ="true" OnSorting ="gvBurial_OnSorting"
                    OnRowCommand="gvBurial_OnRowCommand" AllowPaging="true" OnPageIndexChanging="gvBurial_OnPageIndexChanging">
                    <HeaderStyle Font-Bold="false" ForeColor="Black" CssClass="smlheading" Font-Size="Smaller"
                        Width="80px"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="imgbtnView" runat="server" CommandName="VW" CommandArgument='<%# Bind("burialaccountid") %>'
                                    ImageUrl="~/Images/icon-pencil.gif" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="imgbtnDelete" OnClientClick="return confirm('Are you sure to delete?');"
                                    runat="server" CommandName="DEL" ImageUrl="~/Images/icon-delete.gif" CommandArgument='<%# Bind("burialaccountid") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="bankname" HeaderText="Bank Name" ItemStyle-CssClass="normaltextsmaller " SortExpression ="bankname" />
                        <asp:BoundField DataField="accountnumber" HeaderText="Account Number" ItemStyle-CssClass="normaltextsmaller " SortExpression ="accountnumber" />
                        <asp:BoundField DataField="remarks" HeaderText="Remarks" ItemStyle-CssClass="normaltextsmaller " SortExpression ="remarks" />
                    </Columns>
                </asp:GridView>
            </td>
            <td>
                <table>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <h5>
                                Burial Account Master</h5>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Bank Name
                        </td>
                        <td>
                            <asp:TextBox ID="txtBankName" Width="200px" CssClass="fr2" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="30%">
                            Account Number
                        </td>
                        <td>
                            <asp:TextBox ID="txtAccountNumber" Width="200px" CssClass="fr2" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="10%">
                            Remarks
                        </td>
                        <td>
                            <asp:TextBox ID="txtRemarks" TextMode="MultiLine" CssClass="fr2" Width="300px" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Button ID="btnSubmit" Text="Submit" runat="server" OnClientClick="return Validation();" />
                            <asp:Button ID="btnNew" Text="New Entry" runat="server" />
                            <asp:Button ID="btnCancel" Text="Cancel" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblMsg" Font-Bold="true" ForeColor="Red" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hdnBurialid" runat="server" Value="0" />
</asp:Content>
