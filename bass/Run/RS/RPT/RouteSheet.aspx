<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.RouteSheet" CodeFile="RouteSheet.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asptool" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp;RouteSheet&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language="javascript">
        function SelectAll(chkVal, idVal, conName) {

            var conlength = conName.length;
            var frm = document.forms[0];

            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }
    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server">Print Out Route Sheet </asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Run Date <font color="red"><b>*</b></font></span>
            </td>
            <td style="height: 21px" valign="top" width="60%">
                <asp:HiddenField runat="server" ID="hdnYear" />
                <asp:TextBox ID="rundate" AutoPostBack="true" runat="server" CssClass="fr2"></asp:TextBox>
                <asptool:CalendarExtender ID="CalendarExtender1" runat="server" DaysModeTitleFormat="dd/MM/yyyy"
                Format="dd/MM/yyyy" PopupButtonID="rundate" TargetControlID="rundate">
                </asptool:CalendarExtender>
                <%--<asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="rundate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>--%>
            </td>
            <td valign="top" align="left" width="15%">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee" width="60%">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" CssClass="fr2"
                    DataTextField="branchname" DataValueField="branchid">
                </asp:DropDownList>
                <asp:RangeValidator ID="RequiredddlbranchValidator" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" Type="Integer" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Branch"
                    ControlToValidate="ddlbranch"></asp:RangeValidator>
            </td>
            <td valign="top" align="left" width="15%">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Run Type <font color="red"><b>*</b></font></span>
            </td>
            <td style="height: 21px" valign="top" width="60%">
                <asp:RadioButton ID="rdbNormalRun" class="normalTextSmallerBold" AutoPostBack="true" Checked="true" Text="Daily Run" GroupName ="RunType" runat="server" />
                <asp:RadioButton ID="rdbHolidayRun" class="normalTextSmallerBold" AutoPostBack="true" Text="Holiday Run"  GroupName ="RunType" runat="server" />
                <asp:RadioButton ID="rdbFLMRun" class="normalTextSmallerBold" AutoPostBack="true" Text="Flm Run"  GroupName ="RunType" runat="server" />
                <asp:RadioButton ID="rdbMiscellaneous" class="normalTextSmallerBold" AutoPostBack="true" Text="Miscellaneous Run"  GroupName ="RunType" runat="server" />
            </td>
            <td valign="top" align="left" width="15%">
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Run No<font color="red"> <b>*</b></font></span>
            </td>
            <%-- <asp:DropDownList ID="ddlrunno"  runat="server" CssClass="fr2" DataTextField ="runno" DataValueField ="dailyrunid">
           </asp:DropDownList>--%>
            <td valign="top" align="left" width="60%">
                <asp:Panel ID="panelchkbranch" runat="server" Height="100px" ScrollBars="Vertical"
                    BorderColor="Black" BorderStyle="Solid" BorderWidth="1px">
                    <asp:CheckBoxList ID="ddlrunno" runat="server" CssClass="normaltextsmaller" AutoPostBack="false"
                        DataTextField="runno" DataValueField="routeid" RepeatDirection="Horizontal" RepeatColumns="8">
                    </asp:CheckBoxList>
                </asp:Panel>
            </td>
            <td valign="top" align="left" width="15%">
                <asp:CheckBox ID="ChkAllRun" runat="server" Text="SelectAll" CssClass="normaltextsmallerbold"
                    AutoPostBack="true" onclick="javascript:SelectAll(this.checked,this.id,'ddlrunno');">
                </asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Report Type:<font color="red"> <b>*</b></font></span>
            </td>
            <%-- <asp:DropDownList ID="ddlrunno"  runat="server" CssClass="fr2" DataTextField ="runno" DataValueField ="dailyrunid">
           </asp:DropDownList>--%>
            <td valign="top" align="left" width="60%">
                <asp:RadioButton ID="rdbBlank" CssClass="normalTextSmallerBold" GroupName="ReportType"
                    Text="Blank Route Sheet" runat="server" Checked="true" />
                <asp:RadioButton ID="rdbCompleted" CssClass="normalTextSmallerBold" GroupName="ReportType"
                    Text="Completed Route Sheet" runat="server" />
            </td>
            <td valign="top" align="left" width="15%">
            </td>
        </tr>
        <tr>
            <td width="85%" colspan="2">
                <asp:Panel runat="server" ID="pnlBranchUser" Visible="false">
                    <%-- <div id="divBranchUser" style="width: 100%; position: relative;">--%>
                    <table width="100%">
                        <tr>
                            <td width="25%">
                                <span class="normalTextSmallerBold">Report Type<font color="red"> <b>*</b></font></span>
                            </td>
                            <td width="60%" bgcolor="#eeeeee">
                                <asp:RadioButton ID="rdbNew" CssClass="normalTextSmallerBold" GroupName="select"
                                    Text="New Route Sheet Printout" runat="server" Checked="true" />
                                <asp:RadioButton ID="rdbOld" CssClass="normalTextSmallerBold" GroupName="select"
                                    Text="Old Route Sheet Printout" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerbold">
                                    <asp:Label ID="Label1" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td valign="top" width="60%">
                                <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                                    <asp:ListItem>PDF</asp:ListItem>
                                    <asp:ListItem>HTML</asp:ListItem>
                                    <asp:ListItem>Excel</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                    <%-- </div>--%>
                </asp:Panel>
            </td>
            <td valign="top" align="left" width="12%">
            </td>
        </tr>
        <%--<tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                    <asp:ListItem>PDF</asp:ListItem>
                    <asp:ListItem>HTML</asp:ListItem>
                    <asp:ListItem>Excel</asp:ListItem>
                </asp:DropDownList>
        </tr>--%>
        <tr>
            <td colspan="3">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <font color="red"><b>
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"></asp:Label></b></font>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="3">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;
                        </td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../../../default.aspx');">
                        </td>
                        <td valign="top" align="left">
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
            <td valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
