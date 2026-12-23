<%@ Page Language="VB" AutoEventWireup="false"  MasterPageFile="~/MPBASSMain.master" CodeFile="ViewIndentUploaded.aspx.vb" Inherits="REPORT_ViewIndentUploaded" %>


<%@ Register TagPrefix="bdp" Namespace="BasicFrame.WebControls" Assembly="BasicFrame.WebControls.BasicDatePicker" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Indent
    </font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">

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
        <script type="text/javascript">


            function convert(str) {
                var date = new Date(str),
                mnth = ("0" + (date.getMonth() + 1)).slice(-2),
                day = ("0" + date.getDate()).slice(-2);
                return [day, mnth, date.getFullYear()].join("/");
            }
            function dateSelectionChanged(sender, args) {
                selectedDate = sender.get_selectedDate();
                sender.set_selectedDate(selectedDate);
                convert(selectedDate)
                __doPostBack('TextBoxReplenishment', convert(selectedDate));
            }
            function lbsubmit_onclick() {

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
                <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span>
            </td>
           <%-- <td width="65%">
            
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlbranch"></asp:RangeValidator>
            </td>--%>
            <td width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div1" style="overflow: auto; position: static; height: 100px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="ddlbranch" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="3" DataValueField="branchid"
                        AutoPostBack="true" DataTextField="branchname">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'ddlbranch');">
                </asp:CheckBox>
            </td>


        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Billing Customer<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div2" style="overflow: auto; position: static; height: 100px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="chkBillToCust" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="3" DataValueField="billtocustomerid"
                        AutoPostBack="true" DataTextField="billtocustomer">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox ID="ChkAllBillToCust" AutoPostBack="true" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'chkBillToCust');">
                </asp:CheckBox>
            </td>
            <%-- <td width="65%">
            
                <asp:DropDownList ID="chkBillToCust" runat="server" CssClass="fr2" DataValueField="billtocustomerid"
                    DataTextField="billtocustomer" AutoPostBack="true">
                <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
              <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Billing Customer"
                    ControlToValidate="chkBillToCust"></asp:RangeValidator>
            </td>--%>

        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Service customer</span>
            </td>
            <td width="65%">
                <div runat="server" id="Div3" style="overflow: auto; position: static; height: 100px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="chkServiceCust" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="3" DataValueField="customerid" DataTextField="Customername">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%">
                <br />
                <asp:CheckBox ID="ChkAllServiceCust" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'chkServiceCust');"></asp:CheckBox>
            </td>
        </tr>
       
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Replenishment Date<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%">
                <asp:TextBox ID="TextBoxReplenishment" runat="server" ReadOnly="true" ClientIDMode="Static"
                    ></asp:TextBox>
                <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="false" style="margin-left:-9px"
                    ImageUrl="~/Images/icon-calendar.gif" Width="30px" ImageAlign="Top" />
                <asp:CalendarExtender ID="TextBoxReplenishment_CalendarExtender" runat="server" Enabled="True"
                    TargetControlID="TextBoxReplenishment" PopupButtonID="ImageButton1" DaysModeTitleFormat="dd/MM/yyyy"
                    Format="dd/MM/yyyy" TodaysDateFormat="dd/MM/yyyy"   OnClientDateSelectionChanged="dateSelectionChanged" >
                </asp:CalendarExtender>

                       <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter replenishment date." ControlToValidate="TextBoxReplenishment"></asp:RequiredFieldValidator>
            </td>
        </tr>       
      
        <tr >
            <%--<td width="22%" valign="top">
                <span class="normalTextSmallerBold">Report Type<font color="red"><b>*</b></font></span>
            </td>--%>
            <td width="65%" bgcolor="#eeeeee" colspan="2">
                <asp:RadioButtonList ID="rdbltype" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold" Visible="false"
                    runat="server">
                    <asp:ListItem Value="0" Selected="True">Indent Uploaded Amount</asp:ListItem>
                   
                </asp:RadioButtonList>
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
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" onclick="return lbsubmit_onclick()">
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
