<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="BurialbankstatementEnterdata.aspx.vb" Inherits="BurialAccount_BurialbankstatementEnterdata" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <link href="../Css/Styles.css" type="text/css" rel="stylesheet" />
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Burial Account&nbsp;
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Enter Bank Statement&nbsp;
        <script type="text/javascript">
            function Validation() {

                var Brinksbranch = document.getElementById("<%=ddlBrinksbranch.ClientID%>").selectedIndex;
                if (Brinksbranch == 0) {
                    alert("Please select brinks branch");
                    return false;
                }

                var Bankname = document.getElementById("<%=ddlBankname.ClientID%>").selectedIndex;

                if (Bankname == 0) {
                    alert("Please select bank name");
                    return false;
                }
                var Accountno = document.getElementById("<%=ddlAccountNo.ClientID%>").selectedIndex;
                if (Accountno == 0) {
                    alert("Please select account number ");
                    return false;
                }
                ;
                var Bankbranch = document.getElementById("<%=ddlBankbranch.ClientID%>").selectedIndex;

                if (Bankbranch == 0) {
                    alert("Please select bank branch");
                    return false;
                }

                var Amount = document.getElementById("<%=txtAmount.ClientID%>").value.trim();

                if (Amount == "") {
                    alert("Please enter amount");
                    return false;
                }

                var DepositeDate = document.getElementById("<%=txtDepositeDate.ClientID%>").value.trim();
                if (DepositeDate == "") {
                    alert("Please enter deposite date");
                    return false;
                }



            }   
        </script>
        <script type = "text/javascript">
            function Confirm() {
                //var hdnCheck = document.getElementById("<%=hdnCheck.ClientID%>").value.trim();
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                if (confirm("Deposit amount is same on this date. Are you sure to submit this data?")) {
                    confirm_value.value = "Yes";
                } else {
                    confirm_value.value = "No";
                }
                document.forms[0].appendChild(confirm_value);
            }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <ajax:ToolkitScriptManager ID="toolkit1" runat="server">
    </ajax:ToolkitScriptManager>
    <div style="width: 100%">
        <table width="100%" border="0">
            <tr>
                <%--  <h5>
                    Burial Cash - Bank Deposit</h5>--%>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" Text="Burial Cash - Bank Deposit" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" align="left" valign="top" width="25%">
                    Brinks Branch
                </td>
                <td>
                    <asp:DropDownList ID="ddlBrinksbranch" Width="250px" runat="server" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlBrinksbranch_OnSelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" valign="top" width="10%">
                    Bank Name
                </td>
                <td bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlBankname" OnSelectedIndexChanged="ddlBankname_OnSelectedIndexChanged"
                        AutoPostBack="true" Width="250px" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" valign="top" width="10%">
                    Account No
                </td>
                <td>
                    <asp:DropDownList ID="ddlAccountNo" Width="250px" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" valign="top" width="10%">
                    Bank Branch
                </td>
                <td bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlBankbranch" Width="250px" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" valign="top">
                    Deposit Amount
                </td>
                <td>
                    <asp:TextBox ID="txtAmount" CssClass="fr2" Width="200px" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" valign="top">
                    Deposit Date
                </td>
                <td bgcolor="#eeeeee">
                    <asp:TextBox ID="txtDepositeDate" Width="200px" CssClass="fr2 datepicker" runat="server"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper date Ex. dd/mm/yyyy" ControlToValidate="txtDepositeDate"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td class="smlheading" style="font-weight: bold" valign="top">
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
                    <asp:Button ID="btnSubmit"  Text="Submit" runat="server" OnClientClick="return Validation();" />
                    <asp:Button ID ="btnConfirm"  runat ="server" Text="Confirm" Visible ="false"  />
                    <asp:Button ID="btnNew" Text="New Entry" runat="server" />
                    <asp:Button ID="btnCancel" Text="Cancel" runat="server" />
                    
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblMsg" Font-Bold="true" Font-Size ="Smaller"  ForeColor="Blue" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hdnBurialbankstatementId" runat="server" Value="0" />
        <asp:HiddenField ID ="hdnCheck" runat ="server" Value ="0" />
    </div>
</asp:Content>
