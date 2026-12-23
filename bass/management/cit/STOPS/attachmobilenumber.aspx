<%@ Page Language="C#" AutoEventWireup="true" Debug="false" CodeFile="attachmobilenumber.aspx.cs"
    Inherits="management_cit_STOPS_attachmobilenumber" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style type="text/css">
        .hidden
        {
            display: none;
        }
        
        .ErrorMessage
        {
            color: Red;
            font-size: 13px;
        }
    </style>
    <script type="text/javascript">

        function IsPnNoEmpty() {

            var isValid = true;

            if (isValid) {
                if (document.getElementById("mobnumber").value == "") {
                    alert("Please Enter Mobile Number");
                    isValid = false;
                }
                else {
                    isValid = Page_ClientValidate("g1");

                }

            }
            return isValid;

        }
        function IsEmailEmpty() {
            var isValid = true;
            if (isValid) {
                if (document.getElementById("txtEmailid").value == "") {
                    alert("Please Enter Email-Id");
                    isValid = false;
                }
                else {
                    isValid = Page_ClientValidate("g2");
                }
            }
            return isValid;

        }
    </script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
        <table class="tan-border" style="border: Solid 2px #8caee1;" cellpadding="0" align="center"
            cellspacing="0" width="100%">
            <tr style="background-color: #8caee1;" align="center">
                <td colspan="14" style="font-weight: bold; border: Solid 1px Black; font-size: larger;">
                    <asp:Label ID="Label31" runat="server" Text="Assign Mobile Number and Email-Id to Stop">  </asp:Label>
                </td>
            </tr>
            <tr>
                <td class="smlheading" colspan="4" align="left" width="25%" valign="top">
                    Branch:
                </td>
                <td class="smlheading" colspan="3" width="25%" align="left" valign="top">
                    Billing Customer:
                </td>
                <td class="smlheading" colspan="3" width="25%" align="center" valign="top">
                    Customer Name:
                </td>
                <td class="smlheading" colspan="3" width="20%" align="left" valign="top">
                    Stop ID:
                </td>
                <td width="5%">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="4" width="25%" valign="top">
                    <asp:DropDownList runat="server" ID="ddlbranch" DataTextField="branchname" AutoPostBack="true"
                        DataValueField="branchid" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td colspan="3" width="25%" valign="top">
                    <asp:DropDownList ID="ddlbillingcust" runat="server" DataTextField="billtocustomer"
                        DataValueField="billtocustomerid" AutoPostBack="true" OnSelectedIndexChanged="ddlbillingcust_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td colspan="3" width="25%" align="center" valign="top">
                    <asp:DropDownList ID="ddlcitcustomer" runat="server" DataTextField="customername"
                        DataValueField="customerid" AutoPostBack="true" OnSelectedIndexChanged="ddlcitcustomer_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td colspan="3" width="20%" valign="top">
                    <asp:DropDownList ID="ddlstopid" runat="server" DataTextField="stopname" DataValueField="stopid"
                        OnSelectedIndexChanged="ddlstopid_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td width="5%" align="left">
                    <asp:Button ID="btnSearch" Style="margin-right: 20px" runat="server" Text="Search"
                        OnClick="btnSearch_Click" />
                </td>
            </tr>
            <%--   <tr><td colspan="14">&nbsp;</td></tr>--%>
            <tr>
                <td colspan="14">
                    <asp:Label ID="Label1" runat="server" Style="font-weight: bold; background-color: #8caee1;"
                        Text="Assign Mobile Number to Stop">  </asp:Label>
                </td>
            </tr>
            <tr>

                <td colspan="4" width="35%" style="border: Solid 1px Black;" align="left">
                    Mobile Number:
                    <asp:TextBox ID="mobnumber" ValidationGroup="g1" MaxLength="10" runat="server"></asp:TextBox>
                    <asp:RegularExpressionValidator runat="server" ID="rexNumber" ValidationGroup="g1"
                        SetFocusOnError="true" ControlToValidate="mobnumber" ValidationExpression="^[0-9]{10}$"
                        Display="Dynamic" ErrorMessage="Please enter a 10 digit number!" CssClass="ErrorMessage" />
                </td>
                <td width="15%" style="border: Solid 1px Black;" align="left">
                    Person Name:
                    <asp:TextBox ID="txtPnPersonname" runat="server"></asp:TextBox>
                </td>
                <td colspan="4" width="15%" style="border: Solid 1px Black;" align="left">
                    <asp:CheckBox ID="chk_IsSMSReq" Style="font-size: x-small; font-weight: bold" Text="Is OTP SMS Required"
                        runat="server" />
                </td>
                <td colspan="4" width="15%" style="border: Solid 1px Black;" align="left">
                    <asp:CheckBox ID="chk_IsPickupSMSReq" Style="font-size: x-small; font-weight: bold"
                        Text="IsPickup SMS Required" runat="server" />
                </td>
                <td width="5%" style="border: Solid 1px Black;" align="left">
                    &nbsp;
                    <asp:Button ID="btnADDpnno" runat="server" Text="Add" OnClientClick="return IsPnNoEmpty();"
                        OnClick="btnADDpnno_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="14">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" Style="background-color: #8caee1; margin-left: 50px; font-weight: bold"
                                    runat="server" Text="Existing mobile number"></asp:Label>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td width="50%">
                                <asp:Label ID="Label4" runat="server" Style="background-color: #8caee1; font-weight: bold"
                                    Text="Assigned mobile number"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <div style="width: 550px; margin-left: 50px; border: 2px solid gray; height: 170px;
                                    max-height: 170px; overflow: scroll">
                                    <asp:HiddenField runat="server" ID="hfmobilenoid" Value="" />
                                    <asp:GridView ID="gridallocated" Width="100%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                        ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
                                        CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                                        AllowPaging="false" runat="server" CssClass="tableBorder">
                                        <HeaderStyle Font-Bold="True" Font-Size="X-Small" Width="80px" BorderColor="gray"
                                            CssClass="grid-header" />
                                        <PagerStyle Font-Size="X-Small" CssClass="smlheading"></PagerStyle>
                                        <RowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <AlternatingRowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <%--  <asp:CheckBox ID="CheckAll" runat="server" />--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkRow" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="customermobiledetailid" HeaderStyle-CssClass="hidden"
                                                ItemStyle-CssClass="hidden" DataField="customermobiledetailid" />
                                            <%--<asp:BoundField HeaderText="Billing Customer"  DataField="billtocustomer" />--%>
                                            <asp:BoundField HeaderText="BillingCustomerid" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"
                                                DataField="billtocustomerid" />
                                            <asp:BoundField HeaderText="Person Name" ItemStyle-Width="35%" HeaderStyle-Width="35%"
                                                DataField="personname" />
                                            <asp:BoundField HeaderText="Mobile Number" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                DataField="mobilenumber" />
                                            <asp:BoundField HeaderText="OTP SMS Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredOTPSMS" />
                                            <asp:BoundField HeaderText="Pickup SMS Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredPickupSMS" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                            <td>
                                <asp:Button ID="btnRight" Style="margin-left: 5px; margin-right: 5px;" runat="server"
                                    Text=">>" OnClick="btnRight_Click" />
                                <br />
                                <asp:Button ID="btnRemoveMobileno" Style="margin-left: 5px; margin-right: 5px; margin-top: 10px;"
                                    runat="server" Text="Remove" ToolTip="Remove from existing mobile no." OnClick="btnRemoveMobileno_Click" />
                            </td>
                            <td valign="top">
                                <div style="width: 550px; margin-right: 30px; border: 2px solid gray; height: 170px;
                                    max-height: 170px; overflow: scroll">
                                    <asp:GridView ID="gridFinal" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                        ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
                                        CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                                        AllowPaging="false" runat="server" OnRowCommand="gridFinal_RowCommand">
                                        <HeaderStyle Font-Bold="True" Font-Size="X-Small" Width="80px" BorderColor="gray"
                                            CssClass="grid-header" />
                                        <PagerStyle Font-Size="X-Small" CssClass="smlheading"></PagerStyle>
                                        <RowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <AlternatingRowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="btnremove" runat="server" AlternateText="Remove" CommandName="Remove"
                                                        OnClientClick="return confirm('Are you sure you want to remove?');" ImageUrl="~/Images/close.gif"
                                                        CommandArgument="<%# Container.DataItemIndex %>" />
                                                    <%-- <asp:Button ID="btnremove" runat="server" Text="Remove" Width="100%"  CommandName="Remove" CommandArgument="<%# Container.DataItemIndex %>" />--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="customermobiledetailid" HeaderStyle-CssClass="hidden"
                                                ItemStyle-CssClass="hidden" DataField="customermobiledetailid" />
                                            <%--  <asp:BoundField HeaderText="Billing Customer"  DataField="billtocustomer" />--%>
                                            <asp:BoundField HeaderText="BillingCustomerid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"
                                                DataField="billtocustomerid" />
                                            <asp:BoundField HeaderText="Person Name" ItemStyle-Width="35%" HeaderStyle-Width="35%"
                                                DataField="personname" />
                                            <asp:BoundField HeaderText="Mobile Number" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                DataField="mobilenumber" />
                                            <asp:BoundField HeaderText="OTP SMS Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredOTPSMS" />
                                            <asp:BoundField HeaderText="Pickup SMS Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredPickupSMS" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%--  <tr >
                  <td valign="top"  colspan="14">&nbsp;</td>
            </tr>
            --%>
            <tr>
                <td colspan="14">
                    <asp:Label ID="Label2" runat="server" Style="font-weight: bold; background-color: #8caee1;"
                        Text="Assign Email-Id to Stop">  </asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4" width="35%" style="border: Solid 1px Black;" align="left">
                    Email-Id:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtEmailid" ValidationGroup="g2" runat="server"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" Display="Dynamic"
                        ValidationGroup="g2" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                        ControlToValidate="txtEmailid" ErrorMessage="Invalid Email Format" CssClass="ErrorMessage"></asp:RegularExpressionValidator>
                </td>
                <td width="30%" style="border: Solid 1px Black;" align="left">
                    Person Name:
                    <asp:TextBox ID="txtemailpersonnm" runat="server"></asp:TextBox>
                </td>
                <td colspan="4" width="15%" style="border: Solid 1px Black;" align="left">
                    <asp:CheckBox ID="chk_IsEmailReq" Style="font-size: x-small; font-weight: bold" Text="Is Required OTP Email"
                        runat="server" />
                </td>
                <td colspan="2" width="8%" style="border: Solid 1px Black;" align="left">
                    <asp:CheckBox ID="chk_IsPickupEmailReq" Style="font-size: x-small; font-weight: bold"
                        Text="Is Required Pickup Email" runat="server" />
                </td>
                <td colspan="2" width="7%" style="border: Solid 1px Black;" align="left">
                    <asp:DropDownList ID="ddlToemailCCemail" runat="server">
                        <asp:ListItem Text="toemail" Selected="True" Value="1"></asp:ListItem>
                        <asp:ListItem Text="ccemail" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="5%" style="border: Solid 1px Black;" align="left">
                    &nbsp;
                    <asp:Button ID="btnADDEmail" runat="server" Text="Add" OnClientClick="return IsEmailEmpty();"
                        OnClick="btnADDEmail_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="14">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="Label5" Style="background-color: #8caee1; margin-left: 50px; font-weight: bold;"
                                    runat="server" Text="Existing Email-Id"></asp:Label>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td width="50%">
                                <asp:Label ID="Label6" runat="server" Style="background-color: #8caee1; font-weight: bold"
                                    Text="Assigned Email-Id"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <div style="width: 550px; margin-left: 50px; border: 2px solid gray; height: 170px;
                                    max-height: 170px; overflow: scroll">
                                    <asp:HiddenField runat="server" ID="hfEmailnoid" Value="" />

                                    <asp:GridView ID="gridEmailallocated" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                        ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
                                        CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                                        AllowPaging="false" runat="server">
                                        <HeaderStyle Font-Bold="True" Font-Size="X-Small" Width="80px" BorderColor="gray"
                                            CssClass="grid-header" />
                                        <PagerStyle Font-Size="X-Small" CssClass="smlheading"></PagerStyle>
                                        <RowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <AlternatingRowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <%--  <asp:CheckBox ID="CheckAll" runat="server" />--%>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="checkRow" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="customeremaildetailid" HeaderStyle-CssClass="hidden"
                                                ItemStyle-CssClass="hidden" DataField="customeremaildetailid" />
                                            <%--  <asp:BoundField HeaderText="Billing Customer"  DataField="billtocustomer" />--%>
                                            <asp:BoundField HeaderText="BillingCustomerid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"
                                                DataField="billtocustomerid" />
                                            <asp:BoundField HeaderText="Person Name" ItemStyle-Width="35%" HeaderStyle-Width="35%"
                                                DataField="personname" />
                                            <asp:BoundField HeaderText="Email-ID" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                DataField="emailid" />
                                            <asp:BoundField HeaderText="OTP Email Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredOTPemail" />
                                            <asp:BoundField HeaderText="Pickup email Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredPickupemail" />
                                            <asp:BoundField HeaderText="EmailSendType" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="EmailSendType" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                            <td>
                                <asp:Button ID="btnRight1" Style="margin-left: 5px; margin-right: 5px;" runat="server"
                                    Text=">>" OnClick="btnRight1_Click" />
                                <br />
                                <asp:Button ID="btnRemoveEmail" Style="margin-left: 5px; margin-right: 5px; margin-top: 10px;"
                                    runat="server" Text="Remove" ToolTip="Remove from existing Email." OnClick="btnRemoveEmail_Click" />
                            </td>
                            <td valign="top">
                                <div style="width: 550px; margin-right: 30px; border: 2px solid gray; height: 170px;
                                    max-height: 170px; overflow: scroll">
                                    <asp:GridView ID="gridEmailFinal" HeaderStyle-BackColor="#eeeeee" EnableViewState="True"
                                        ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
                                        CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                                        AllowPaging="false" runat="server" OnRowCommand="gridEmailFinal_RowCommand">
                                        <HeaderStyle Font-Bold="True" Font-Size="X-Small" Width="80px" BorderColor="gray"
                                            CssClass="grid-header" />
                                        <PagerStyle Font-Size="X-Small" CssClass="smlheading"></PagerStyle>
                                        <RowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <AlternatingRowStyle Font-Size="X-Small" CssClass="grid-alternate-item" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="btnremove" runat="server" OnClientClick="return confirm('Are you sure you want to remove?');"
                                                        AlternateText="Remove" CommandName="Remove" ImageUrl="~/Images/close.gif" CommandArgument="<%# Container.DataItemIndex %>" />
                                                    <%--<asp:Button ID="btnremove" runat="server" Text="Remove" Width="100%" CommandName="Remove" CommandArgument="<%# Container.DataItemIndex %>" />--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="customeremaildetailid" HeaderStyle-CssClass="hidden"
                                                ItemStyle-CssClass="hidden" DataField="customeremaildetailid" />
                                            <%--   <asp:BoundField HeaderText="Billing Customer"  DataField="billtocustomer" />--%>
                                            <asp:BoundField HeaderText="BillingCustomerid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"
                                                DataField="billtocustomerid" />
                                            <asp:BoundField HeaderText="Person Name" ItemStyle-Width="35%" HeaderStyle-Width="35%"
                                                DataField="personname" />
                                            <asp:BoundField HeaderText="Email-ID" ItemStyle-Width="25%" HeaderStyle-Width="25%"
                                                DataField="emailid" />
                                            <asp:BoundField HeaderText="OTP Email Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredOTPemail" />
                                            <asp:BoundField HeaderText="Pickup Email Required" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="isRequiredPickupemail" />
                                            <asp:BoundField HeaderText="EmailSendType" ItemStyle-Width="20%" HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Center" DataField="emailsendtype" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="14">
                    <asp:Button ID="btnSave2" runat="server" Text="Save" OnClick="btnSave2_Click" />
                    &nbsp;&nbsp;
                    <asp:Button ID="Button3" runat="server" Text="Cancel" OnClientClick="javascript:window.close()" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
