<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editDropBoxtakeover"
    CodeFile="editDropBoxtakeover.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<%--<%@ Register TagPrefix="BA" TagName="AtmInRS" Src="~/UserControls/AtmInRouteSheet.ascx" %>--%>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%--<%@ Register TagPrefix="BA" TagName="ATMInRS" Src="~/UserControls/ATMInRoute.ascx" %>--%>
<asp:Content ContentPlaceHolderID="CPH1" ID="Content2" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit HandOver </font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <script language="JavaScript">
        var DHTML = (document.getElementById || document.all || document.layers);
        function getObj(name) {
            if (document.getElementById) {
                this.obj = document.getElementById(name);
                this.style = document.getElementById(name).style;
            }
            else if (document.all) {
                this.obj = document.all[name];
                this.style = document.all[name].style;
            }
            else if (document.layers) {
                this.obj = document.layers[name];
                this.style = document.layers[name];
            }
        }
        var SwitchD = 294;
        function move(amount) {
            if (!DHTML) return;
            var x = new getObj('ctl00_CPH2_divatm');
            SwitchD += amount;
            x.style.top = SwitchD;
        }
        function ApplyRemarkAll(objRef) {

            //var GridView = objRef.parentNode.parentNode.parentNode;
            var GridView = document.getElementById("ctl00_CPH2_dgdetail");
            if (GridView != null) {
                var inputList = GridView.getElementsByTagName("textarea");
                var txtRemarks = document.getElementById("ctl00$CPH2$txtbRemarks");
                if (txtRemarks.value.trim() == '') {
                    alert("Please Enter Remarks")
                    return false;
                }
                else {
                    for (var i = 0; i < inputList.length; i++) {
                        var row = inputList[i].parentNode.parentNode;
                        inputList[i].innerText = txtRemarks.innerText;
                    }
                    return false;
                }

            }
            else
            { return false; }
        }


        function ValidateNConfirm(objRef) {

            var GridView = document.getElementById("ctl00_CPH2_dgdetail");
            var row = (objRef.parentNode.parentNode);
            var txtremarks = row.cells[12].getElementsByTagName("textarea")[0];

            if (txtremarks != null) {
                if (txtremarks.value == "") {
                    alert("Please Enter Remarks")
                    return false;
                }
                else {
                    if (confirm("Do You want to delete this record?") == true)
                        return true;
                    else
                        return false;
                }
            }
            else
            { return false; }
        }

        function CheckKeyRecDateValidation() {
            var takeoverdate = document.getElementById("<%=txttakeoverdate.ClientID %>")
            var keyrecdate = document.getElementById("<%=txtkeyrecdate.ClientID %>")

            if (takeoverdate === null || keyrecdate === null) {
                return CheckHandOverDateValidation();
            }

            takeoverdate = takeoverdate.value;
            keyrecdate = keyrecdate.value;

            //alert(takeoverdate.value);

            if (takeoverdate != "" && keyrecdate != "") {
                if (ConvertToDate(takeoverdate) > ConvertToDate(keyrecdate)) {
                    alert('Key recieve date should be greater then take over date');
                    return CheckHandOverDateValidation();
                }
                else {
                    alert('Key recieve date should ');
                }
                return CheckHandOverDateValidation();
            }
            return CheckHandOverDateValidation();
        }

        function CheckHandOverDateValidation() {
            var takeoverdate = document.getElementById("<%=lbltakeoverdate.ClientID %>")
            var lastrundate = document.getElementById("<%=lbllastrundate.ClientID %>")
            var handoverdate = document.getElementById("<%=txthandoverdate.ClientID %>")

            if (handoverdate === null || lastrundate === null || takeoverdate === null) {
                //alert('undefind objects 2');
                return true;
            }

            takeoverdate = takeoverdate.innerHTML;
            lastrundate = lastrundate.innerHTML;
            handoverdate = handoverdate.value;

            //alert(takeoverdate + "::" + handoverdate + "||" + ConvertToDate(takeoverdate) + "::" + ConvertToDate(handoverdate));

            if (takeoverdate != "" && handoverdate != "") {
                if (ConvertToDate(takeoverdate) > ConvertToDate(handoverdate)) {
                    alert('Hand over date should be greater then take over date');
                    return false;
                }
            }

            if (lastrundate != "") {
                if (ConvertToDate(lastrundate) > ConvertToDate(handoverdate)) {
                    alert('Hand over date should be greater then last run date');
                    return false;
                }
                else if ((ConvertToDate(lastrundate) + 30) < ConvertToDate(handoverdate)) {
                    alert('Hand over date should be under 30 days since the last run date');
                    return false;
                }
            }

            return true;
            
        }

        function ConvertToDate(stringdate) {
            stringdate = String(stringdate);
            if (stringdate != "") {
                var arr = stringdate.split("/");
                var newDateString = arr[2] + "-" + arr[1] + "-" + arr[0];
                var newDate = new Date(newDateString);
                return newDate;
            }
            else
                return "";
        }

        //-->
    </script>
    <asptool:CalendarExtender ID="CalendarExtender1" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
        Format="dd/MM/yyyy" PopupButtonID="txthandoverdate" TargetControlID="txthandoverdate">
    </asptool:CalendarExtender>
    <asptool:CalendarExtender ID="CalendarExtender2" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
        Format="dd/MM/yyyy" PopupButtonID="txtkeyrecdate" TargetControlID="txtkeyrecdate">
    </asptool:CalendarExtender>
    <asptool:CalendarExtender ID="CalendarExtender3" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
        Format="dd/MM/yyyy" PopupButtonID="txttakeoverdate" TargetControlID="txttakeoverdate">
    </asptool:CalendarExtender>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <%--<tr>
            <td>
            </td>
            <td>
                <asp:RadioButton ID="rdotakeoverdate" GroupName="dropbox" Text="Taken over" Checked="true"
                    class="smlheading" runat="server" AutoPostBack="true" />
                <asp:RadioButton ID="rdohandedoverdate" GroupName="dropbox" Text="Handed over" class="smlheading"
                    runat="server" AutoPostBack="true" />
            </td>
        </tr>--%>
        <tr>
            <td valign="top" align="left" width="20%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" DataValueField="branchid"
                    DataTextField="branchname" CssClass="fr2">
                </asp:DropDownList>
                <a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../../images/new.gif" border="0" runat="server"
                        id="imgbranch"></a>
                <asp:RangeValidator ID="rangeddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Branch name" MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlbranch"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblbranch" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlBillingCustomer" runat="server" AutoPostBack="True" DataValueField="billtocustomerid"
                    DataTextField="billtocustomer" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="RangeBillingCustomer" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Billing Customer " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlBillingCustomer"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblbilltoCustomer" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Customer<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbank" runat="server" AutoPostBack="True" DataValueField="customerid"
                    DataTextField="customername" CssClass="fr2">
                </asp:DropDownList>
                <a href="javascript:GetUrl('../../branch/bcust/editbranchcustomer.aspx?flg=3&amp;su=')">
                    <img alt="Add New Customer" src="../../../images/new.gif" border="0" id="imgcustomer"
                        runat="server"></a>
                <asp:RangeValidator ID="Rangeddlbank" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Customer " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlbank" Type="Integer"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblcustname" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">ATM <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmnumber" runat="server" AutoPostBack="true" DataValueField="atmid"
                    DataTextField="atmnumber" Visible="true" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="Rangeddlatmnumber" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Atm" MaximumValue="9999999" MinimumValue="1"
                    ControlToValidate="ddlatmnumber"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblatm" Visible="true" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextBigBold" ID="lblatmno" Visible="false" runat="server"></asp:Label>
                &nbsp; <span class="normalTextSmallerBold"><font color="purple">View ATM info</font>
                </span>&nbsp; <a runat="server" id="acatm" href="javascript:alert('Please select ATM');">
                    <img alt="View Atm Information" src="../../../images/icon_detail.gif" border="0"></a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Take over date <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txttakeoverdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label CssClass="normalTextBigBold" ID="lbltakeoverdate" Visible="false" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextSmallerBold" ForeColor="Red" ID="lbltakeoverdateformat"
                    Text="(dd/mm/yyyy)" runat="server"></asp:Label>
                <%--<span class="normalTextSmallerBold"><font color="red">(dd/mm/yyyy)</font> </span>--%>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter ATM take Over Date" ControlToValidate="txttakeoverdate"
                    CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper ATM take Over date Ex. 01/02/2006"
                    ControlToValidate="txttakeoverdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Key Recieved Date</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtkeyrecdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label CssClass="normalTextBigBold" ID="lblkeyrecdate" Visible="false" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextSmallerBold" ForeColor="Red" ID="lblkeyrecdateformat"
                    Text="(dd/mm/yyyy)" runat="server"></asp:Label>
                <%--<span class="normalTextSmallerBold"><font color="red">(dd/mm/yyyy)</font> </span>--%>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Key recieve date Ex. 01/02/2006"
                    ControlToValidate="txtkeyrecdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Handed over date</span>
                <asp:Label ID="astrikHandover" runat="server" Text="*" ForeColor="Red"></asp:Label>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txthandoverdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:Label CssClass="normalTextBigBold" ID="lblhandoverdate" Visible="false" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextSmallerBold" ForeColor="Red" ID="lblhandoverdateformat"
                    Text="(dd/mm/yyyy)" runat="server"></asp:Label>
                <asp:Label ID="lbllastrundate" runat="server" Text="" CssClass="normalTextSmaller"
                    Style="visibility: hidden"></asp:Label>
                <asp:Label ID="lbllastrundateStatement" runat="server" Text="" CssClass="normalTextSmaller"></asp:Label>
                <%--<span class="normalTextSmallerBold"><font color="red">(dd/mm/yyyy)</font> </span>--%>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter ATM handed Over Date" ControlToValidate="txthandoverdate"
                    CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rgtxthandoverdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper ATM Handed Over date Ex. 01/02/2006"
                    ControlToValidate="txthandoverdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Atm Reason</span>
                <asp:Label ID="astrikAtmReason" runat="server" Text="*" ForeColor="Red"></asp:Label>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmreason" runat="server" DataValueField="rejectedreasonid"
                    DataTextField="rejectedreason" CssClass="fr2">
                </asp:DropDownList>
                <a href="javascript:GetUrl('../areason/editatmReason.aspx?flg=3&amp;su=')">
                    <img alt="Add New AtmReason" src="../../../images/new.gif" id="imgatm" runat="server"
                        border="0"></a>
                <asp:RangeValidator ID="rangeatmreason" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Atm Reason " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlatmreason"></asp:RangeValidator>
                <asp:Label CssClass="normalTextBigBold" ID="lblatmreason" Visible="true" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextBigBold" ID="lblreasonid" Visible="false" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"
                    Width="320" Rows="4"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="right" width="20%">
                        </td>
                        <td>
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                            <%--<input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server"
                                onclick='CheckKeyRecDateValidation();'>
                            <input id="Submit1" accesskey="s" type="button" value="Submit" name="lbsubmit" onclick='CheckKeyRecDateValidation();'>--%>
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server">
                            <input type="submit" id="lbapex" accesskey="p" value="Approve &amp; Exit" runat="server">
                            <input accesskey="r" id="lbreject" type="button" value="Reject" runat="server">
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2" style="height: 20px">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2" style="height: 20px">
                <table width="50%" id="tblApply">
                    <tr>
                        <td class="smlheading">
                            <asp:Label ID="lblRemarks" Text="Remarks :" runat="server" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtbRemarks" Width="250px" TextMode="MultiLine" CssClass="fr2" runat="server"
                                ValidationGroup="RemarksNReason" Visible="false"></asp:TextBox>
                            <%--  <asp:RequiredFieldValidator ID="ReqFldTxtRemark" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please Enter remarks." ControlToValidate="txtbRemarks"></asp:RequiredFieldValidator>--%>
                        </td>
                        <td>
                            <asp:Button ID="btnApply" Height="24px" Width="100px" CausesValidation="true" OnClientClick="return ApplyRemarkAll(this);"
                                runat="server" Text="Apply All" ValidationGroup="RemarksNReason" Visible="false" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
