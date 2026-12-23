<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="CaseCancel.aspx.cs" Inherits="Run_RS_CaseCancel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
    <script language="javascript" type="text/javascript">
// <![CDATA[

        function btnclose_onclick() {
            window.location = "rslist.aspx";

        }

        

// ]]>
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
 <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
         
        <tr>
            <td valign="top" align="left" width="189" style="width: 189px; height: 22px">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" style="height: 22px">
                <asp:Label ID="lblbranch" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189" style="width: 189px; height: 21px">
                <span class="normalTextSmallerBold">Date<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee" style="height: 21px">
                <asp:Label ID="lbldate" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189" style="width: 189px; height: 23px">
                <span class="normalTextSmallerBold">Run No<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top" style="height: 23px">
                <asp:Label ID="lblrunno" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189" style="width: 189px; height: 22px">
                <span class="normalTextSmallerBold">Atm Id<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top" style="height: 22px" bgcolor="#eeeeee">
                <asp:Label ID="lblatmid" CssClass="normalTextSmallerBold" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <asp:Label ID="lbloprresult" Visible="False" CssClass="normalTextSmallerBold" Text="Operation Result"
                    runat="server"></asp:Label>
                <asp:Label ID="LblSngId" Visible="False" CssClass="normalTextSmallerBold" Text=""
                    runat="server"></asp:Label>
            </td>
            <td valign="top" align="left">
                <asp:DropDownList ID="ddloprresult" Visible="true" CssClass="fr2" runat="server">                 
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189" style="width: 189px">
                <span class="normalTextSmallerBold">Reason for Cancel<font color="red"> <b>*</b></font></span>
            </td>
            <td valign="top">
                <%--<asp:DropDownList ID="ddlStopReason" runat="server" Visible ="false">
                </asp:DropDownList>
                <asp:RangeValidator runat="server" ID="rvStopreason" CssClass="normalTextSmaller" ControlToValidate="ddlStopReason"
                    Display="Dynamic" ErrorMessage="Please Select Stop Reason" MaximumValue="99999" MinimumValue="1"
                    Type="Integer"></asp:RangeValidator>--%>
               <%-- <asp:DropDownList ID="ddlreason" runat="server" DataTextField="rejectedreason" DataValueField="rejectedreasonid"
                    CssClass="fr2">
                </asp:DropDownList>--%>
                &nbsp; <a href="javascript:GetUrl('../../management/atm/ATMREJREASON/editatmRejReason.aspx?flg=3&amp;su=')">
                    <img alt="Add New Reject Reason" src="../../images/new.gif" border="0"></a>
               <%-- <asp:RangeValidator runat="server" ID="rngreason" CssClass="normalTextSmaller" ControlToValidate="ddlreason"
                    Display="Dynamic" ErrorMessage="Please Select Reason" MaximumValue="99999" MinimumValue="1"
                    Type="Integer"></asp:RangeValidator>--%>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="189" style="width: 189px">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" MaxLength="250" CssClass="fr2" Rows='4'
                    Width='320' TextMode="MultiLine"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                <input type="hidden" id="dailyrunid" runat="server">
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
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="10%">
                        <asp:Button ID ="lbsubmit" runat ="server" Text ="Submit" OnClick ="lbSave_Click" />
                           <%-- <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" onclick="lbSave_Click" />--%>
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" visible ="false" accesskey="e" type="button" value="Submit &amp; Exit" name="lbSave"
                                runat="server"/>
                        </td>
                        <td width="50%">
                            <input id="btnclose" type="button" accesskey="c" runat="server" value="Cancel" onclick="return btnclose_onclick()" />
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
            <td colspan="2">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>

</asp:Content>

