<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="ViewIndent.aspx.vb" Inherits="REPORT_ViewIndent" MaintainScrollPositionOnPostback="true" %>
    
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
            <td width="65%">
            
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="true">
                </asp:DropDownList>
                <asp:RangeValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlbranch"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Billing Customer</span>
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
                <span class="normalTextSmallerBold">Atm Officer <font color="red"><b></b></font>
                </span>
            </td>
            <td width="65%" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlATMO" runat="server" CssClass="fr2" DataValueField="atmoid"
                    DataTextField="atmoname" AutoPostBack="False">
                </asp:DropDownList>
            </td>
            <td bgcolor="#eeeeee">
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Replenishment Date<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%">
                <%-- <asp:Calendar ID="calReplenishmentDt" runat="server" SelectionMode="DayWeekMonth"   ></asp:Calendar>--%>
                <%-- <asp:TextBox ID="txtFromDate" runat="server" CssClass="fr2"></asp:TextBox>
             
                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage=" Please enter proper date Ex. 01/02/2005" ControlToValidate="txtFromDate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>--%>
                  <%--  <bdp:basicdatepicker id="DpReplenishmentDt" dateformat="dd/MM/yyyy" OnSelectionChanged="Selection_Change"
                    autopostback="true" runat="server"></bdp:basicdatepicker>                &nbsp;
                <bdp:isdatevalidator runat="server" id="idv" controltovalidate="DpReplenishmentDt"
                    errormessage="Please select proper date"></bdp:isdatevalidator>--%>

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
        <tr>
            <td valign="top" align="left" width="22%">
                <span class="normalTextSmallerBold">Master Run</span>
            </td>
            <td valign="middle" width="65%" bgcolor="#eeeeee">
                <div runat="server" id="Div1" style="overflow: auto; position: static; height: 80px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="chkMR" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="15" DataValueField="routeid" AutoPostBack="False" DataTextField="routeno">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" width="13%" bgcolor="#eeeeee">
                <asp:CheckBox ID="chkallMR" AutoPostBack="true" runat="server" Text="Select All"
                    CssClass="normalTextSmallerBold" onclick="javascript:SelectAll(this.checked,this.id,'chkMR');">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="22%">
                <br />
                <span class="normalTextSmallerBold">Daily Run</span>
            </td>
            <td valign="middle" width="65%">
                <br />
                <div runat="server" id="Div4" style="overflow: auto; position: static; height: 80px;
                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                    width: 600px; border-bottom: black 1px solid; background-color: transparent;">
                    <asp:CheckBoxList ID="ChkDR" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="15" DataValueField="routeid" DataTextField="routeno" AutoPostBack="false" >
                    </asp:CheckBoxList>
                </div>
                <br />
            </td>
            <td valign="top" width="13%">
                <br />
                <asp:CheckBox ID="ChkAllDR" runat="server" Text="Select All" CssClass="normalTextSmallerBold"
                    onclick="javascript:SelectAll(this.checked,this.id,'ChkDR');"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Report Type<font color="red"><b>*</b></font></span>
            </td>
            <td width="65%" bgcolor="#eeeeee" colspan="2">
                <asp:RadioButtonList ID="rdbltype" RepeatColumns="5" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                    runat="server">
                    <asp:ListItem Value="0" Selected="True">Route Indent</asp:ListItem>
                    <asp:ListItem Value="1">Route Summary</asp:ListItem>
                    <asp:ListItem Value="2">Indent Summary Customerwise</asp:ListItem>
                    <asp:ListItem Value="6">Indent Summary routewise</asp:ListItem>
                    <asp:ListItem Value="4">Register</asp:ListItem>
                    <asp:ListItem Value="5">Indent Vault Register</asp:ListItem>   
                    <asp:ListItem Value="7">Indent Vault Register - AtmO wise</asp:ListItem>                        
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
