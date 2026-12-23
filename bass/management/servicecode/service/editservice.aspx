<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editservice" MasterPageFile="~/MPBASSMain.master"
    CodeFile="editservice.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Services<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Service Types<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                        border="0">&nbsp;Edit Service Offered</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Service <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtservicetype" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="rfvservice" runat="server" Display="Dynamic" ErrorMessage="Please enter Service Type"
                    ControlToValidate="txtservicetype" CssClass="normalTextSmaller"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" Text='Operator' CssClass="normaltextsmallerbold" ID="Label1"></asp:Label>
            </td>
            <td bgcolor="#eeeeee">
                <asp:RadioButton runat="server" Checked="True" ID="rbplus" GroupName="rboperator"
                    Text="(+)" CssClass="normaltextsmallerbold"></asp:RadioButton>
                <asp:RadioButton runat="server" ID="rbminus" GroupName="rboperator" Text="(-)" CssClass="normaltextsmallerbold">
                </asp:RadioButton>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Service Sub Group <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlservicegrp" runat="server" DataTextField="servicesubgroup"
                    DataValueField="servicesubgroupid" CssClass="fr2">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../servicesubgrp/editservicesubgrp.aspx?flg=3&amp;su=')">
                    <img alt="Add New Service Sub Group" src="../../../images/new.gif" border="0"></a>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator15" runat="server" CssClass="normalTextSmallerBold"
                    ControlToValidate="ddlservicegrp" ErrorMessage="Please select Service Sub Group"
                    Display="Dynamic">*</asp:RequiredFieldValidator>
                <asp:RangeValidator ID="rangeddlcallGroup" runat="server" ControlToValidate="ddlservicegrp"
                    CssClass="normalTextSmaller" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Service Sub Group"
                    Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Activity <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlActivity" runat="server" DataTextField="activityname" DataValueField="activityid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../Activity/EditActivity.aspx?flg=1&amp;su=')">
                    <img alt="Add New Activity " src="../../../images/new.gif" border="0"></a>
                <%--<asp:requiredfieldvalidator id="Requiredfieldvalidator1" Runat="server" CssClass="normalTextSmaller" 
									ControlToValidate="ddlActivity" ErrorMessage="Please Select Activity" Display="Dynamic">Please Select Activity</asp:requiredfieldvalidator>--%>
                <asp:RangeValidator ID="RangeddlActivity" runat="server" ControlToValidate="ddlActivity"
                    CssClass="normalTextSmaller" MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please select Activity"
                    Display="Dynamic"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top">
                <asp:TextBox ID="txtremarks" runat="server" MaxLength="400" CssClass="fr2" TextMode="MultiLine"
                    Rows='4' Width='320'></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Amount Input Required</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:RadioButton ID="rdbyes" runat="server" CssClass="normalTextSmallerbold" GroupName="amount"
                    Text="Yes" />
                <asp:RadioButton ID="rdbno" runat="server" CssClass="normalTextSmallerbold"
                    GroupName="amount" Text="No" />
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Is OTC Close Required</span></td>
            <td valign="top" >
                <asp:RadioButton ID="rdbotcyes" runat="server" CssClass="normalTextSmallerbold" GroupName="OTC"
                    Text="Yes" />
                <asp:RadioButton ID="rdbotcno" runat="server" CssClass="normalTextSmallerbold"
                    GroupName="OTC" Text="No" />
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Is CBR Required</span></td>
            <td valign="top" >
                <asp:RadioButton ID="rdoCbrRequiredYes" runat="server" CssClass="normalTextSmallerbold" GroupName="CBR"
                    Text="Yes" />
                <asp:RadioButton ID="rdoCbrRequiredNo" runat="server" CssClass="normalTextSmallerbold"
                    GroupName="CBR" Text="No" />
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold" >
                    <asp:Label ID="lblservetime" runat="server">Service Time</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtservicetime" runat="server" CssClass="fr2" MaxLength="3" text="0" 
                    Width="77px"></asp:TextBox><asp:RegularExpressionValidator ID="vlInteger" runat=server ControlToValidate="txtservicetime" CssClass="normalTextSmaller" Display=Dynamic ErrorMessage="Please enter Integer Only" ValidationExpression="(^([0-9]*\d*\d{1}?\d*)$)"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold" >
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top"  bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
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
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;</td>
                        <td valign="top" align="left" width="8%">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s"></td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                accesskey="e"></td>
                        <td valign="top" align="left" width="10%">
                            <input type="button" value="Cancel" runat="server" accesskey="c" id="btnclose">
                        <td width="42%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td align="center" width="100%" colspan="2">
                <!--#Include virtual="../../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
