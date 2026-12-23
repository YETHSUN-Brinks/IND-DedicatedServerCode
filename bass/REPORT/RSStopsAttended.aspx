<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.adddr" CodeFile="RSStopsAttended.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Stops
        Attended Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }

        function validate() {
            if (CountCB("ckroutno") == 0) {
                alert("Please select atleast one route no")
                return false;
            }
            else {
                return true;
            }

        }		
    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%">
                <asp:DropDownList ID="ddlbilltocst" runat="server" CssClass="fr2" DataValueField="billtocustomerid"
                    DataTextField="billtocustomer">
                </asp:DropDownList>
                <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Billing Customer"
                    ControlToValidate="ddlbilltocst"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Branch</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div1" style="overflow: auto; position: static; height: 140px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 530px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="ckbranch" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="3" DataValueField="branchid" AutoPostBack="true" DataTextField="branchname">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="chkallbillcst" AutoPostBack="true" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'ckbranch');">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Service Customer</span>
            </td>
            <td valign="middle" width="65%">
                <div runat="server" id="Div4" style="overflow: auto; position: static; height: 140px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 530px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="Chkservicecust" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="3" DataValueField="customerid" DataTextField="customername">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%">
                <asp:CheckBox ID="CheckBox2" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'Chkservicecust');"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Report Type</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:RadioButtonList ID="rdbltype" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                    runat="server" >
                    <asp:ListItem Value="0" Selected="True">Branch Wise</asp:ListItem>
                    <asp:ListItem Value="1">Customer Wise</asp:ListItem>
                    <asp:ListItem Value="2">Summary</asp:ListItem>
                </asp:RadioButtonList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">
                    <asp:Label ID="lbltomonth" runat="server" Text="From Month"></asp:Label></span>
            </td>
            <td valign="top">
                <asp:DropDownList runat="server" ID="ddlfrommonth" Width="15%">
                </asp:DropDownList>
                &nbsp;&nbsp;<span class="normalTextSmallerBold">
                    <asp:Label ID="lbltoyear" runat="server" Text="From Year"></asp:Label></span>
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:DropDownList runat="server" ID="ddlfromyear" Width="15%">
                </asp:DropDownList>
            </td>
        </tr>
        
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">
                    <asp:Label ID="Label1" runat="server" Text="To Month"></asp:Label></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList runat="server" ID="ddltomonth" Width="15%">
                </asp:DropDownList>
                &nbsp;&nbsp;<span class="normalTextSmallerBold">
                    <asp:Label ID="Label2" runat="server" Text="To Year"></asp:Label></span>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:DropDownList runat="server" ID="ddltoyear" Width="15%">
                </asp:DropDownList>
            </td>
        </tr>
        
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td colspan="3">
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="20%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;
            </td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
